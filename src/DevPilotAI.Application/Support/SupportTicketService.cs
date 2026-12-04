using DevPilotAI.Application.Common;
using DevPilotAI.Application.Common.Exceptions;
using DevPilotAI.Application.Common.Interfaces;
using DevPilotAI.Application.Support.DTOs;
using System.IO;
using DevPilotAI.Domain.Entities;
using DevPilotAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DevPilotAI.Application.Support;

public class SupportTicketService : ISupportTicketService
{
    private readonly IApplicationDbContext _db;
    private readonly ISupportTicketRealtime _realtime;
    private readonly ITicketAttachmentStorage _attachments;

    public SupportTicketService(
        IApplicationDbContext db,
        ISupportTicketRealtime realtime,
        ITicketAttachmentStorage attachments)
    {
        _db = db;
        _realtime = realtime;
        _attachments = attachments;
    }

    public async Task<SupportTicketDetailsDto> CreateAsync(
        int userId,
        CreateSupportTicketDto dto,
        CancellationToken cancellationToken = default)
    {
        var title = (dto.Title ?? string.Empty).Trim();
        var description = (dto.Description ?? string.Empty).Trim();
        if (title.Length < 3 || description.Length < 10)
        {
            throw AppError.InvalidRequest("Title and description are required.", "INVALID_REQUEST");
        }

        var ticket = new SupportTicket
        {
            TicketCode = await GenerateTicketCodeAsync(cancellationToken),
            CreatedByUserId = userId,
            Title = title.Length > 200 ? title[..200] : title,
            Description = description.Length > 4000 ? description[..4000] : description,
            Status = SupportTicketStatus.Open,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.SupportTickets.Add(ticket);
        await _db.SaveChangesAsync(cancellationToken);

        var creatorName = await _db.Users.AsNoTracking()
            .Where(u => u.UserId == userId)
            .Select(u => u.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "Developer";

        try
        {
            await NotifyAllAdminsAsync(
                ticket.SupportTicketId,
                "TICKET_OPENED",
                "New support ticket",
                $"{creatorName} opened {ticket.TicketCode}: {ticket.Title}",
                cancellationToken);
        }
        catch
        {
            // Ticket already saved; ignore notify/SignalR errors.
        }

        return await MapDetailsAsync(ticket.SupportTicketId, userId, isAdmin: false, cancellationToken);
    }

    public async Task<IReadOnlyList<SupportTicketListItemDto>> ListMineAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await _db.SupportTickets.AsNoTracking()
            .Where(t => t.CreatedByUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new SupportTicketListItemDto(
                t.SupportTicketId,
                t.TicketCode,
                t.Title,
                t.Status.ToString(),
                t.CreatedByUser.Name,
                t.AssignedAdminUser != null ? t.AssignedAdminUser.Name : null,
                t.CreatedAt,
                t.AcceptedAt,
                t.ResolvedAt,
                t.Messages.Count
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SupportTicketListItemDto>> ListForAdminAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var query = _db.SupportTickets.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) &&
            !string.Equals(status.Trim(), "all", StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<SupportTicketStatus>(status.Trim(), ignoreCase: true, out var parsed))
        {
            query = query.Where(t => t.Status == parsed);
        }

        // Project without CreatedByUser navigation: soft-delete filter on Users would
        // INNER JOIN away tickets whose creators were deleted.
        var rows = await query
            .OrderByDescending(t => t.Status == SupportTicketStatus.Open)
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.SupportTicketId,
                t.TicketCode,
                t.Title,
                Status = t.Status.ToString(),
                t.CreatedByUserId,
                t.AssignedAdminUserId,
                t.CreatedAt,
                t.AcceptedAt,
                t.ResolvedAt,
                MessageCount = t.Messages.Count
            })
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return Array.Empty<SupportTicketListItemDto>();
        }

        var userIds = rows
            .Select(r => r.CreatedByUserId)
            .Concat(rows.Where(r => r.AssignedAdminUserId.HasValue).Select(r => r.AssignedAdminUserId!.Value))
            .Distinct()
            .ToList();

        var names = await _db.Users.AsNoTracking()
            .IgnoreQueryFilters()
            .Where(u => userIds.Contains(u.UserId))
            .Select(u => new { u.UserId, u.Name, u.IsDeleted })
            .ToDictionaryAsync(u => u.UserId, cancellationToken);

        string NameOf(int userId)
        {
            if (!names.TryGetValue(userId, out var user))
            {
                return "Unknown";
            }

            return user.IsDeleted ? user.Name + " (deleted)" : user.Name;
        }

        return rows.Select(r => new SupportTicketListItemDto(
            r.SupportTicketId,
            r.TicketCode,
            r.Title,
            r.Status,
            NameOf(r.CreatedByUserId),
            r.AssignedAdminUserId is int adminId ? NameOf(adminId) : null,
            r.CreatedAt,
            r.AcceptedAt,
            r.ResolvedAt,
            r.MessageCount
        )).ToList();
    }

    public async Task<SupportTicketDetailsDto> GetAsync(
        int ticketId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await EnsureCanViewAsync(ticketId, userId, isAdmin, cancellationToken);
        return await MapDetailsAsync(ticketId, userId, isAdmin, cancellationToken);
    }

    public async Task<SupportTicketDetailsDto> AcceptAsync(
        int ticketId,
        int adminUserId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _db.SupportTickets
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        if (ticket.Status == SupportTicketStatus.Resolved)
        {
            throw AppError.Conflict("Resolved tickets cannot be accepted.", "TICKET_RESOLVED");
        }

        if (ticket.Status == SupportTicketStatus.Assigned && ticket.AssignedAdminUserId != adminUserId)
        {
            throw AppError.Conflict("This ticket is already assigned to another admin.", "TICKET_ASSIGNED");
        }

        if (ticket.Status == SupportTicketStatus.Open)
        {
            ticket.Status = SupportTicketStatus.Assigned;
            ticket.AssignedAdminUserId = adminUserId;
            ticket.AcceptedAt = DateTime.UtcNow;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            await NotifyAllAdminsAsync(
                ticket.SupportTicketId,
                "TICKET_ACCEPTED",
                "Ticket accepted",
                $"{ticket.TicketCode} was accepted by an admin.",
                cancellationToken,
                excludeAdminUserId: adminUserId);
        }

        var details = await MapDetailsAsync(ticketId, adminUserId, isAdmin: true, cancellationToken);
        await _realtime.TicketUpdatedAsync(details, cancellationToken);
        return details;
    }

    public async Task<SupportTicketDetailsDto> ResolveAsync(
        int ticketId,
        int adminUserId,
        ResolveSupportTicketDto dto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _db.SupportTickets
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        if (ticket.Status == SupportTicketStatus.Resolved)
        {
            throw AppError.Conflict("Ticket is already resolved.", "TICKET_RESOLVED");
        }

        // Still open? assign to this admin (avoid Accept/Resolve race).
        if (ticket.Status == SupportTicketStatus.Open)
        {
            ticket.Status = SupportTicketStatus.Assigned;
            ticket.AssignedAdminUserId = adminUserId;
            ticket.AcceptedAt ??= DateTime.UtcNow;
        }

        if (ticket.AssignedAdminUserId != adminUserId)
        {
            throw AppError.Forbidden("Only the assigned admin can resolve this ticket.");
        }

        var resolution = (dto.ResolutionSummary ?? string.Empty).Trim();
        if (resolution.Length < 2)
        {
            throw AppError.InvalidRequest("Write a short resolution note before closing the ticket.", "INVALID_REQUEST");
        }

        ticket.Status = SupportTicketStatus.Resolved;
        ticket.ResolutionSummary = resolution.Length > 4000 ? resolution[..4000] : resolution;
        ticket.ResolvedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);

        var details = await MapDetailsAsync(ticketId, adminUserId, isAdmin: true, cancellationToken);

        try
        {
            await NotifyAdminAsync(
                ticket.CreatedByUserId,
                ticketId,
                "TICKET_RESOLVED",
                "Ticket resolved",
                $"{ticket.TicketCode} was marked resolved.",
                cancellationToken);

            await _realtime.UserNotificationAsync(
                ticket.CreatedByUserId,
                new AdminNotificationDto(
                    0,
                    ticketId,
                    "TICKET_RESOLVED",
                    "Ticket resolved",
                    $"{ticket.TicketCode} was marked resolved.",
                    false,
                    DateTime.UtcNow),
                cancellationToken);

            await _realtime.TicketResolvedAsync(ticketId, details, cancellationToken);
        }
        catch
        {
            // Already resolved; ignore notify/SignalR errors.
        }

        return details;
    }

    public async Task<IReadOnlyList<SupportTicketMessageDto>> ListMessagesAsync(
        int ticketId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await EnsureCanViewMessagesAsync(ticketId, userId, isAdmin, cancellationToken);

        var rows = await _db.SupportTicketMessages.AsNoTracking()
            .Where(m => m.SupportTicketId == ticketId)
            .OrderBy(m => m.CreatedAt)
            .Select(m => new
            {
                m.SupportTicketMessageId,
                m.SupportTicketId,
                m.SenderUserId,
                SenderName = m.SenderUser.Name,
                m.IsFromAdmin,
                m.Body,
                m.CreatedAt,
                m.AttachmentUrl,
                m.AttachmentContentType
            })
            .ToListAsync(cancellationToken);

        return rows.Select(m => new SupportTicketMessageDto(
            m.SupportTicketMessageId,
            m.SupportTicketId,
            m.SenderUserId,
            m.SenderName,
            m.IsFromAdmin,
            m.Body,
            m.CreatedAt,
            m.AttachmentUrl,
            m.AttachmentContentType,
            string.IsNullOrWhiteSpace(m.AttachmentUrl)
                ? null
                : _attachments.InferFileName(m.AttachmentUrl, m.AttachmentContentType)
        )).ToList();
    }

    public async Task<SupportTicketMessageDto> SendMessageAsync(
        int ticketId,
        int userId,
        bool isAdmin,
        string body,
        CancellationToken cancellationToken = default,
        bool asAdmin = false)
    {
        await EnsureCanAccessChatAsync(ticketId, userId, isAdmin, cancellationToken);

        var text = (body ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            throw AppError.InvalidRequest("Message cannot be empty.", "INVALID_REQUEST");
        }

        if (text.Length > 4000) text = text[..4000];

        var ticket = await _db.SupportTickets
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        if (ticket.Status == SupportTicketStatus.Resolved)
        {
            throw AppError.Conflict("Cannot chat on a resolved ticket.", "TICKET_RESOLVED");
        }

        // JWT role claim can be stale after an Admin grant; always also check UserRoles.
        var actorIsAdmin = isAdmin || await _db.UserRoles.AsNoTracking()
            .AnyAsync(ur => ur.UserId == userId && ur.Role.Name == AppRoles.Admin, cancellationToken);

        // AsAdmin flag: same login can act as user or admin in tests.
        var fromAdmin = actorIsAdmin && asAdmin;
        if (!fromAdmin && actorIsAdmin && userId != ticket.CreatedByUserId)
        {
            fromAdmin = true;
        }

        var message = new SupportTicketMessage
        {
            SupportTicketId = ticketId,
            SenderUserId = userId,
            IsFromAdmin = fromAdmin,
            Body = text,
            CreatedAt = DateTime.UtcNow
        };
        _db.SupportTicketMessages.Add(message);
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        var senderName = await _db.Users.AsNoTracking()
            .Where(u => u.UserId == userId)
            .Select(u => u.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? "User";

        var dto = new SupportTicketMessageDto(
            message.SupportTicketMessageId,
            ticketId,
            userId,
            senderName,
            message.IsFromAdmin,
            message.Body,
            message.CreatedAt,
            message.AttachmentUrl,
            message.AttachmentContentType,
            string.IsNullOrWhiteSpace(message.AttachmentUrl)
                ? null
                : _attachments.InferFileName(message.AttachmentUrl, message.AttachmentContentType));

        await _realtime.MessageReceivedAsync(ticketId, dto, cancellationToken);

        // Persist + push. Open-chat clients auto mark-read; do not skip creation here.
        if (!message.IsFromAdmin && userId == ticket.CreatedByUserId && ticket.AssignedAdminUserId.HasValue)
        {
            await NotifyAdminAsync(
                ticket.AssignedAdminUserId.Value,
                ticketId,
                "TICKET_MESSAGE",
                "New ticket message",
                $"{senderName} replied on {ticket.TicketCode}",
                cancellationToken);
        }

        if (message.IsFromAdmin && ticket.CreatedByUserId != userId)
        {
            await NotifyAdminAsync(
                ticket.CreatedByUserId,
                ticketId,
                "TICKET_ADMIN_REPLY",
                "Support replied",
                $"Admin replied on {ticket.TicketCode}",
                cancellationToken);
        }

        return dto;
    }

    public async Task EnsureCanAccessChatAsync(
        int ticketId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _db.SupportTickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        if (ticket.Status != SupportTicketStatus.Assigned)
        {
            throw AppError.Forbidden("Chat is available only after an admin accepts the ticket.");
        }

        var isOwner = ticket.CreatedByUserId == userId;
        var isAssignee = ticket.AssignedAdminUserId == userId;
        if (isOwner || isAssignee)
        {
            return;
        }

        // Other admins cannot join the chat room.
        throw AppError.Forbidden("Only the ticket owner and assigned admin can use this chat.");
    }

    private async Task EnsureCanViewMessagesAsync(
        int ticketId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var ticket = await _db.SupportTickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        // Admins need Open-ticket attachments (e.g. Telegram payment proof) before Accept.
        if (isAdmin)
        {
            return;
        }

        var isOwner = ticket.CreatedByUserId == userId;
        var isAssignee = ticket.AssignedAdminUserId == userId;

        if (ticket.Status == SupportTicketStatus.Assigned || ticket.Status == SupportTicketStatus.Resolved)
        {
            if (isOwner || isAssignee)
            {
                return;
            }
        }

        // Ticket owner can see their own attachments even while waiting for Accept.
        if (isOwner && ticket.Status == SupportTicketStatus.Open)
        {
            return;
        }

        throw AppError.Forbidden("You cannot view this conversation.");
    }

    public async Task<(byte[] Bytes, string ContentType, string FileName)?> GetMessageAttachmentAsync(
        int ticketId,
        long messageId,
        int userId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await EnsureCanViewMessagesAsync(ticketId, userId, isAdmin, cancellationToken);

        var message = await _db.SupportTicketMessages.AsNoTracking()
            .FirstOrDefaultAsync(m =>
                m.SupportTicketMessageId == messageId &&
                m.SupportTicketId == ticketId,
                cancellationToken);

        if (message == null || string.IsNullOrWhiteSpace(message.AttachmentUrl))
        {
            return null;
        }

        var absolute = _attachments.ResolveAbsolutePath(message.AttachmentUrl);
        if (absolute == null)
        {
            return null;
        }

        var bytes = await File.ReadAllBytesAsync(absolute, cancellationToken);
        var fileName = _attachments.InferFileName(message.AttachmentUrl, message.AttachmentContentType);
        var contentType = SniffAttachmentContentType(bytes, message.AttachmentContentType, fileName);
        return (bytes, contentType, fileName);
    }

    private static string SniffAttachmentContentType(byte[] bytes, string? declared, string fileName)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return "image/jpeg";
        if (bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
            return "image/png";
        if (bytes.Length >= 6 && bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
            return "image/gif";
        if (bytes.Length >= 12 && bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
            bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50)
            return "image/webp";
        if (bytes.Length >= 4 && bytes[0] == 0x25 && bytes[1] == 0x50 && bytes[2] == 0x44 && bytes[3] == 0x46)
            return "application/pdf";

        if (!string.IsNullOrWhiteSpace(declared) &&
            !string.Equals(declared, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
        {
            return declared!;
        }

        var lower = fileName.ToLowerInvariant();
        if (lower.EndsWith(".jpg") || lower.EndsWith(".jpeg")) return "image/jpeg";
        if (lower.EndsWith(".png")) return "image/png";
        if (lower.EndsWith(".gif")) return "image/gif";
        if (lower.EndsWith(".webp")) return "image/webp";
        if (lower.EndsWith(".pdf")) return "application/pdf";
        return string.IsNullOrWhiteSpace(declared) ? "application/octet-stream" : declared!;
    }

    public async Task<IReadOnlyList<AdminNotificationDto>> ListAdminNotificationsAsync(
        int adminUserId,
        int take = 30,
        CancellationToken cancellationToken = default,
        bool backfillOpenTickets = true)
    {
        if (take < 1 || take > 100) take = 30;
        if (backfillOpenTickets)
            await BackfillOpenTicketNotificationsAsync(adminUserId, cancellationToken);

        return await _db.AdminNotifications.AsNoTracking()
            .Where(n => n.AdminUserId == adminUserId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .Select(n => new AdminNotificationDto(
                n.AdminNotificationId,
                n.SupportTicketId,
                n.Type,
                n.Title,
                n.Body,
                n.IsRead,
                n.CreatedAt
            ))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountUnreadAdminNotificationsAsync(int adminUserId, CancellationToken cancellationToken = default)
    {
        // Backfill runs in ListAdminNotificationsAsync (same request loads both).
        return _db.AdminNotifications.CountAsync(
            n => n.AdminUserId == adminUserId && !n.IsRead,
            cancellationToken);
    }

    public async Task MarkAdminNotificationsReadAsync(
        int adminUserId,
        long? notificationId = null,
        int? supportTicketId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _db.AdminNotifications.Where(n => n.AdminUserId == adminUserId && !n.IsRead);
        if (notificationId.HasValue)
        {
            query = query.Where(n => n.AdminNotificationId == notificationId.Value);
        }
        else if (supportTicketId.HasValue)
        {
            query = query.Where(n => n.SupportTicketId == supportTicketId.Value);
        }

        var items = await query.ToListAsync(cancellationToken);
        foreach (var item in items)
        {
            item.IsRead = true;
        }

        if (items.Count > 0)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task EnsureCanViewAsync(int ticketId, int userId, bool isAdmin, CancellationToken cancellationToken)
    {
        var ticket = await _db.SupportTickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.SupportTicketId == ticketId, cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        if (ticket.CreatedByUserId == userId || isAdmin)
        {
            return;
        }

        throw AppError.Forbidden();
    }

    private async Task<SupportTicketDetailsDto> MapDetailsAsync(
        int ticketId,
        int viewerUserId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var t = await _db.SupportTickets.AsNoTracking()
            .Where(x => x.SupportTicketId == ticketId)
            .Select(x => new
            {
                x.SupportTicketId,
                x.TicketCode,
                x.Title,
                x.Description,
                Status = x.Status.ToString(),
                x.CreatedByUserId,
                CreatedByName = x.CreatedByUser.Name,
                x.AssignedAdminUserId,
                AssignedAdminName = x.AssignedAdminUser != null ? x.AssignedAdminUser.Name : null,
                x.ResolutionSummary,
                x.CreatedAt,
                x.AcceptedAt,
                x.ResolvedAt,
                StatusEnum = x.Status
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppError.NotFound("Support ticket was not found.");

        var isOwner = t.CreatedByUserId == viewerUserId;
        var isAssignee = t.AssignedAdminUserId == viewerUserId;
        var canChat = t.StatusEnum == SupportTicketStatus.Assigned && (isOwner || isAssignee);
        var canAccept = isAdmin && t.StatusEnum == SupportTicketStatus.Open;
        var canResolve = isAdmin && (
            (isAssignee && t.StatusEnum == SupportTicketStatus.Assigned) ||
            t.StatusEnum == SupportTicketStatus.Open);

        return new SupportTicketDetailsDto(
            t.SupportTicketId,
            t.TicketCode,
            t.Title,
            t.Description,
            t.Status,
            t.CreatedByUserId,
            t.CreatedByName,
            t.AssignedAdminUserId,
            t.AssignedAdminName,
            t.ResolutionSummary,
            t.CreatedAt,
            t.AcceptedAt,
            t.ResolvedAt,
            canChat,
            canAccept,
            canResolve
        );
    }

    private async Task<List<int>> GetAdminUserIdsAsync(CancellationToken cancellationToken)
    {
        // Ignore soft-delete filters so role lookup stays reliable.
        return await _db.UserRoles.AsNoTracking()
            .IgnoreQueryFilters()
            .Where(ur => ur.Role.Name == AppRoles.Admin)
            .Select(ur => ur.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    private async Task NotifyAllAdminsAsync(
        int ticketId,
        string type,
        string title,
        string body,
        CancellationToken cancellationToken,
        int? excludeAdminUserId = null)
    {
        var adminIds = await GetAdminUserIdsAsync(cancellationToken);
        foreach (var adminId in adminIds)
        {
            if (excludeAdminUserId.HasValue && adminId == excludeAdminUserId.Value) continue;
            await NotifyAdminAsync(adminId, ticketId, type, title, body, cancellationToken);
        }
    }

    private async Task NotifyAdminAsync(
        int adminUserId,
        int ticketId,
        string type,
        string title,
        string body,
        CancellationToken cancellationToken)
    {
        // Chat replies: always create a fresh unread row so the bell count moves.
        // Other types (opened/accepted): keep dedupe of unread duplicates.
        var isChatReply = type is "TICKET_MESSAGE" or "TICKET_ADMIN_REPLY";
        if (!isChatReply)
        {
            var alreadyExists = await _db.AdminNotifications.AsNoTracking()
                .AnyAsync(n =>
                    n.AdminUserId == adminUserId &&
                    n.SupportTicketId == ticketId &&
                    n.Type == type &&
                    !n.IsRead,
                    cancellationToken);
            if (alreadyExists)
            {
                await PushNotificationAsync(
                    adminUserId,
                    new AdminNotificationDto(0, ticketId, type, title, body, false, DateTime.UtcNow),
                    cancellationToken);
                return;
            }
        }

        var notification = new AdminNotification
        {
            AdminUserId = adminUserId,
            SupportTicketId = ticketId,
            Type = type,
            Title = title.Length > 200 ? title[..200] : title,
            Body = body.Length > 1000 ? body[..1000] : body,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        _db.AdminNotifications.Add(notification);
        await _db.SaveChangesAsync(cancellationToken);

        await PushNotificationAsync(
            adminUserId,
            new AdminNotificationDto(
                notification.AdminNotificationId,
                ticketId,
                notification.Type,
                notification.Title,
                notification.Body,
                false,
                notification.CreatedAt),
            cancellationToken);
    }

    private async Task PushNotificationAsync(
        int userId,
        AdminNotificationDto dto,
        CancellationToken cancellationToken)
    {
        // Push separately so a failure on the admin group never blocks regular users.
        try { await _realtime.UserNotificationAsync(userId, dto, cancellationToken); }
        catch { /* optional */ }

        try { await _realtime.AdminNotificationAsync(userId, dto, cancellationToken); }
        catch { /* optional */ }
    }

    // Backfill TICKET_OPENED for open tickets created before notify worked.
    private async Task BackfillOpenTicketNotificationsAsync(int adminUserId, CancellationToken cancellationToken)
    {
        try
        {
            var openTickets = await _db.SupportTickets.AsNoTracking()
                .Where(t => t.Status == SupportTicketStatus.Open)
                .Select(t => new { t.SupportTicketId, t.TicketCode, t.Title, CreatorName = t.CreatedByUser.Name })
                .ToListAsync(cancellationToken);

            if (openTickets.Count == 0) return;

            var existingTicketIds = await _db.AdminNotifications.AsNoTracking()
                .Where(n =>
                    n.AdminUserId == adminUserId &&
                    n.Type == "TICKET_OPENED" &&
                    n.SupportTicketId != null)
                .Select(n => n.SupportTicketId!.Value)
                .ToListAsync(cancellationToken);
            var existing = existingTicketIds.ToHashSet();

            foreach (var ticket in openTickets)
            {
                if (existing.Contains(ticket.SupportTicketId)) continue;
                await NotifyAdminAsync(
                    adminUserId,
                    ticket.SupportTicketId,
                    "TICKET_OPENED",
                    "New support ticket",
                    $"{ticket.CreatorName} opened {ticket.TicketCode}: {ticket.Title}",
                    cancellationToken);
            }
        }
        catch
        {
            // Backfill failed; UI still loads.
        }
    }

    private async Task<string> GenerateTicketCodeAsync(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 8; i++)
        {
            var code = "ST-" + DateTime.UtcNow.ToString("yyMMdd") + "-" + Random.Shared.Next(1000, 9999);
            var exists = await _db.SupportTickets.AnyAsync(t => t.TicketCode == code, cancellationToken);
            if (!exists) return code;
        }

        return "ST-" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
    }
}
