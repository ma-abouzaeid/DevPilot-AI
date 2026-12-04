using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DevPilotAI.Application.Common.Interfaces;
using DevPilotAI.Application.Plans;
using DevPilotAI.Application.Support;
using DevPilotAI.Application.Support.DTOs;
using DevPilotAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DevPilotAI.Application.Telegram;

public class TelegramBotService : ITelegramBotService
{
    private readonly IApplicationDbContext _db;
    private readonly ITelegramBotClient _bot;
    private readonly IEmailService _email;
    private readonly IPlanUsageService _plans;
    private readonly IAIGateway _aiGateway;
    private readonly ISupportTicketService _tickets;
    private readonly ITicketAttachmentStorage _attachments;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TelegramBotService> _logger;

    public TelegramBotService(
        IApplicationDbContext db,
        ITelegramBotClient bot,
        IEmailService email,
        IPlanUsageService plans,
        IAIGateway aiGateway,
        ISupportTicketService tickets,
        ITicketAttachmentStorage attachments,
        IConfiguration configuration,
        ILogger<TelegramBotService> logger)
    {
        _db = db;
        _bot = bot;
        _email = email;
        _plans = plans;
        _aiGateway = aiGateway;
        _tickets = tickets;
        _attachments = attachments;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task HandleUpdateAsync(JsonElement update, CancellationToken cancellationToken = default)
    {
        if (!_bot.IsConfigured)
        {
            _logger.LogWarning("Telegram update ignored because BotToken is not configured.");
            return;
        }

        try
        {
            if (update.TryGetProperty("callback_query", out var cb))
            {
                await HandleCallbackAsync(cb, cancellationToken);
                return;
            }

            if (!update.TryGetProperty("message", out var message)) return;

            var chatId = message.GetProperty("chat").GetProperty("id").GetInt64();
            var text = message.TryGetProperty("text", out var t) ? (t.GetString() ?? string.Empty).Trim() : string.Empty;
            string? photoFileId = null;
            string? documentFileId = null;
            string? documentFileName = null;
            string? documentMime = null;
            if (message.TryGetProperty("photo", out var photos) && photos.ValueKind == JsonValueKind.Array && photos.GetArrayLength() > 0)
            {
                photoFileId = photos[photos.GetArrayLength() - 1].GetProperty("file_id").GetString();
            }
            if (message.TryGetProperty("document", out var document) && document.ValueKind == JsonValueKind.Object)
            {
                documentFileId = document.TryGetProperty("file_id", out var df) ? df.GetString() : null;
                documentFileName = document.TryGetProperty("file_name", out var dn) ? dn.GetString() : null;
                documentMime = document.TryGetProperty("mime_type", out var dm) ? dm.GetString() : null;
            }

            var convo = await GetOrCreateConversationAsync(chatId, cancellationToken);

            if (string.Equals(text, TelegramBotCommands.Start, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(text, TelegramBotCommands.Cancel, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(text, "/cancel", StringComparison.OrdinalIgnoreCase))
            {
                await SetStateAsync(convo, TelegramBotStates.Idle, null, cancellationToken);
                await SendMenuAsync(chatId, "Choose an option:", cancellationToken);
                return;
            }

            if (convo.State == TelegramBotStates.Idle || string.IsNullOrWhiteSpace(convo.State))
            {
                await HandleIdleCommandAsync(chatId, convo, text, cancellationToken);
                return;
            }

            if (convo.State == TelegramBotStates.PaymentAwaitProof)
            {
                if (!string.IsNullOrWhiteSpace(photoFileId))
                {
                    await HandlePaymentProofAsync(chatId, convo, photoFileId!, cancellationToken);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(documentFileId))
                {
                    await HandlePaymentProofAsync(
                        chatId,
                        convo,
                        documentFileId!,
                        cancellationToken,
                        originalFileName: documentFileName,
                        contentTypeHint: documentMime);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                    convo.State == TelegramBotStates.PaymentAwaitProof
                        ? "Please send a photo or file of the payment proof, or tap Cancel."
                        : "Please send a text message, or tap Cancel."), cancellationToken);
                return;
            }

            switch (convo.State)
            {
                case TelegramBotStates.RestoreAwaitEmail:
                    await HandleRestoreEmailAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.RestoreAwaitOtp:
                    await HandleRestoreOtpAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.EmailChangeAwaitAccountEmail:
                    await HandleEmailChangeAccountEmailAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.EmailChangeAwaitOldOtp:
                    await HandleEmailChangeOldOtpAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.EmailChangeAwaitNewEmail:
                    await HandleEmailChangeNewEmailAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.EmailChangeAwaitNewOtp:
                    await HandleEmailChangeNewOtpAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.HelpAwaitQuestion:
                    await HandleKnowledgeOrHelpAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.SupportAwaitTicketConfirm:
                    await HandleSupportTicketConfirmAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.PaymentAwaitCode:
                    await HandlePaymentCodeAsync(chatId, convo, text, cancellationToken);
                    break;
                case TelegramBotStates.FeedbackAwaitText:
                    await HandleFeedbackTextAsync(chatId, convo, text, cancellationToken);
                    break;
                default:
                    await SetStateAsync(convo, TelegramBotStates.Idle, null, cancellationToken);
                    await SendMenuAsync(chatId, "Session reset. Choose an option:", cancellationToken);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Telegram update handling failed");
        }
    }

    private async Task HandleIdleCommandAsync(long chatId, TelegramConversation convo, string text, CancellationToken ct)
    {
        if (text == TelegramBotCommands.Restore || text.Equals("/restore", StringComparison.OrdinalIgnoreCase))
        {
            await SetStateAsync(convo, TelegramBotStates.RestoreAwaitEmail, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Send the email of the deactivated account.\nTap Cancel anytime to stop."), ct);
            return;
        }

        if (text == TelegramBotCommands.ChangeEmail ||
            text.Equals("/email", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("غير الايميل", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("تغيير الايميل", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("change email", StringComparison.OrdinalIgnoreCase))
        {
            await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitAccountEmail, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Send your current account email so we can verify it's you."), ct);
            return;
        }

        if (text == TelegramBotCommands.Payment || text.Equals("/payment", StringComparison.OrdinalIgnoreCase))
        {
            await SetStateAsync(convo, TelegramBotStates.PaymentAwaitCode, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Send your payment code from Account → Payments (starts with DP-)."), ct);
            return;
        }

        if (text == TelegramBotCommands.Feedback || text.Equals("/feedback", StringComparison.OrdinalIgnoreCase))
        {
            await SetStateAsync(convo, TelegramBotStates.FeedbackAwaitText, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Send your suggestion or feedback in one message."), ct);
            return;
        }

        if (text == TelegramBotCommands.Help || text.Equals("/help", StringComparison.OrdinalIgnoreCase))
        {
            await SetStateAsync(convo, TelegramBotStates.HelpAwaitQuestion, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Ask me anything about DevPilot (login, plans, credits, GitHub, debug page, tickets…).\nI'll search the system with AI and can start the allowed actions from the menu."), ct);
            return;
        }

        // Free-text → AI-backed site help (still can route into restore/email/payment/…)
        await HandleKnowledgeOrHelpAsync(chatId, convo, text, ct);
    }

    private async Task HandleKnowledgeOrHelpAsync(long chatId, TelegramConversation convo, string text, CancellationToken ct)
    {
        var term = text.Trim();
        if (term.Length < 2)
        {
            await SendMenuAsync(chatId, "Please send a clearer question, or pick a menu option.", ct);
            return;
        }

        // Soft intent shortcuts before spending AI credits.
        if (LooksLikeRestoreIntent(term))
        {
            await SetStateAsync(convo, TelegramBotStates.RestoreAwaitEmail, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "OK — Restore account. Send the email of the deactivated account."), ct);
            return;
        }

        if (LooksLikeEmailChangeIntent(term))
        {
            await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitAccountEmail, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "OK — Change email. Send your current account email so we can verify it's you."), ct);
            return;
        }

        if (LooksLikePaymentIntent(term))
        {
            await SetStateAsync(convo, TelegramBotStates.PaymentAwaitCode, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "OK — Payment issue. Send your payment code from Account → Payments (starts with DP-)."), ct);
            return;
        }

        if (LooksLikeFeedbackIntent(term))
        {
            await SetStateAsync(convo, TelegramBotStates.FeedbackAwaitText, null, ct);
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "OK — Feedback. Send your suggestion in one message."), ct);
            return;
        }

        var site = FrontendBaseUrl();
        var linkedUserId = convo.LinkedUserId;
        var context = await BuildSupportContextAsync(term, site, ct);

        string reply;
        string action = "none";
        var needTicket = true;

        try
        {
            // Telegram support AI is free (no credit charge) and routed NVIDIA → OpenRouter
            // via TaskType=TelegramSupport so Debug (Gemini) / Groq stay freer.
            var systemPrompt = BuildTelegramAiSystemPrompt(site, context.CatalogBlock, context.ArticlesBlock);
            var userPrompt =
                $"User question:\n{term}\n\n" +
                $"LinkedUserId: {(linkedUserId?.ToString() ?? "none")}\n" +
                "Respond with JSON only.";

            var ai = await _aiGateway.ExecuteAsync(new AIGatewayRequest(
                SystemPrompt: systemPrompt,
                UserPrompt: userPrompt,
                TaskType: "TelegramSupport",
                UserId: linkedUserId,
                Purpose: $"Telegram chat {chatId}: {Truncate(term, 80)}",
                MaxTokens: 1024,
                Temperature: 0.3
            ), ct);

            if (ai.IsSuccess && !string.IsNullOrWhiteSpace(ai.Content))
            {
                (reply, action, needTicket) = ParseTelegramAiPayload(ai.Content, site);
            }
            else
            {
                _logger.LogWarning("Telegram AI failed: {Error}", ai.ErrorMessage);
                reply = await BuildFallbackHelpAsync(term, site, context.ArticlesBlock, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Telegram AI help failed");
            reply = await BuildFallbackHelpAsync(term, site, context.ArticlesBlock, ct);
        }

        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, EscapeForTelegramHtml(reply)), ct);

        if (await TryStartSuggestedActionAsync(chatId, convo, action, ct))
            return;

        if (needTicket)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "Want me to open a support ticket with an admin? Reply Yes or No."), ct);
            await SetStateAsync(convo, TelegramBotStates.SupportAwaitTicketConfirm,
                JsonSerializer.Serialize(new { problem = term }), ct);
        }
        else
        {
            await SendMenuAsync(chatId, "Anything else?", ct);
        }
    }

    private async Task<(string CatalogBlock, string ArticlesBlock)> BuildSupportContextAsync(
        string term,
        string site,
        CancellationToken ct)
    {
        var plans = await _db.Plans.AsNoTracking()
            .Where(p => p.IsPublic && p.Status == "Active")
            .OrderBy(p => p.Price ?? 0)
            .Select(p => new { p.Code, p.Name, p.CreditsPerPeriod, p.Price, p.Currency })
            .ToListAsync(ct);

        var planLines = plans.Select(p =>
            $"- {p.Code} ({p.Name}): {p.CreditsPerPeriod} credits/month, price={(p.Price ?? 0):0.##} {p.Currency ?? "USD"}");

        var tokens = term
            .Split([' ', '\t', '\n', ',', '.', '?', '!', '/', '\\', '-', '_', ':', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => t.Length >= 3)
            .Select(t => t.ToLowerInvariant())
            .Distinct()
            .Take(6)
            .ToList();

        var recentArticles = await _db.KnowledgeArticles.AsNoTracking()
            .Where(a => a.IsPublished && !a.IsDeleted)
            .OrderByDescending(a => a.CreatedAt)
            .Take(40)
            .Select(a => new { a.ArticleCode, a.Title, a.Summary })
            .ToListAsync(ct);

        List<(string Code, string Title, string? Summary)> articles;
        if (tokens.Count == 0)
        {
            articles = recentArticles.Take(5)
                .Select(a => (Code: a.ArticleCode, Title: a.Title, Summary: (string?)a.Summary))
                .ToList();
        }
        else
        {
            articles = recentArticles
                .Where(a =>
                {
                    var hay = $"{a.Title} {a.Summary}".ToLowerInvariant();
                    return tokens.Any(t => hay.Contains(t));
                })
                .Take(5)
                .Select(a => (Code: a.ArticleCode, Title: a.Title, Summary: (string?)a.Summary))
                .ToList();

            if (articles.Count == 0)
            {
                articles = recentArticles.Take(5)
                    .Select(a => (Code: a.ArticleCode, Title: a.Title, Summary: (string?)a.Summary))
                    .ToList();
            }
        }

        var articleLines = articles.Select(a =>
            $"- {a.Title} | code={a.Code} | url={site}/article-details.html?code={Uri.EscapeDataString(a.Code)} | summary={Truncate(a.Summary ?? "", 160)}");

        var catalog = new StringBuilder();
        catalog.AppendLine("Site pages:");
        catalog.AppendLine($"- Home: {site}/");
        catalog.AppendLine($"- Register: {site}/register.html");
        catalog.AppendLine($"- Login: {site}/login.html");
        catalog.AppendLine($"- Forgot password: {site}/forgot-password.html");
        catalog.AppendLine($"- Debug / AI debugger: {site}/submit-problem.html");
        catalog.AppendLine($"- Articles: {site}/articles.html");
        catalog.AppendLine($"- Plans & credits: {site}/plans.html");
        catalog.AppendLine($"- GitHub tools: {site}/github.html");
        catalog.AppendLine($"- Support tickets: {site}/support.html");
        catalog.AppendLine($"- Settings: {site}/settings.html");
        catalog.AppendLine($"- Community: {site}/community.html");
        catalog.AppendLine("Plans:");
        foreach (var line in planLines) catalog.AppendLine(line);
        catalog.AppendLine("Bot actions you may suggest (user must confirm via bot flow): restore, change_email, payment, feedback, open_ticket.");
        catalog.AppendLine("Never invent payments, never reveal OTPs/secrets, never claim you changed email/plan unless the bot action flow completed.");

        var articlesBlock = articles.Count == 0
            ? "No matching knowledge articles."
            : "Knowledge articles:\n" + string.Join("\n", articleLines);

        return (catalog.ToString(), articlesBlock);
    }

    private static string BuildTelegramAiSystemPrompt(string site, string catalog, string articles)
    {
        return $$"""
            You are DevPilot Smart Support on Telegram.
            Answer using ONLY the product facts below. Prefer Arabic if the user wrote Arabic, otherwise English.
            Keep replies short (max ~1200 chars), practical, with concrete links from the catalog when useful.
            You can guide users through allowed bot actions: Restore account, Change email, Payment issue, Suggestion/feedback, open admin ticket.
            Do NOT write raw HTML tags. Plain text + URLs only.

            Return JSON only:
            {
              "reply": "message to the user",
              "action": "none|restore|change_email|payment|feedback|open_ticket",
              "need_ticket": true
            }
            Use action other than none only when the user clearly wants that workflow now.
            Set need_ticket true when the issue may still need a human admin.

            PRODUCT CATALOG:
            {{catalog}}

            {{articles}}

            Frontend base: {{site}}
            """;
    }

    private static (string Reply, string Action, bool NeedTicket) ParseTelegramAiPayload(string content, string site)
    {
        var raw = content.Trim();
        // Strip markdown fences if the model wraps JSON.
        if (raw.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNl = raw.IndexOf('\n');
            if (firstNl > 0) raw = raw[(firstNl + 1)..];
            var endFence = raw.LastIndexOf("```", StringComparison.Ordinal);
            if (endFence >= 0) raw = raw[..endFence];
            raw = raw.Trim();
        }

        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            var reply = root.TryGetProperty("reply", out var r) ? (r.GetString() ?? string.Empty).Trim() : string.Empty;
            var action = root.TryGetProperty("action", out var a) ? (a.GetString() ?? "none").Trim().ToLowerInvariant() : "none";
            var needTicket = !root.TryGetProperty("need_ticket", out var n) || n.ValueKind != JsonValueKind.False;
            if (string.IsNullOrWhiteSpace(reply))
                reply = $"I can help on the site. Debug page: {site}/submit-problem.html";
            return (reply, action, needTicket);
        }
        catch
        {
            return (raw.Length > 3500 ? raw[..3500] : raw, "none", true);
        }
    }

    private async Task<string> BuildFallbackHelpAsync(string term, string site, string articlesBlock, CancellationToken ct)
    {
        _ = ct;
        if (!string.IsNullOrWhiteSpace(articlesBlock) && !articlesBlock.StartsWith("No matching", StringComparison.OrdinalIgnoreCase))
        {
            return "Here is what I found in the knowledge base:\n" + articlesBlock +
                   $"\n\nFull AI debugger: {site}/submit-problem.html";
        }

        var lower = term.ToLowerInvariant();
        if (lower.Contains("login") || lower.Contains("password") || lower.Contains("تسجيل"))
            return $"Try Forgot Password: {site}/forgot-password.html\nOr use Restore account if the account was deactivated.";
        if (lower.Contains("credit") || lower.Contains("plan") || lower.Contains("pro") || lower.Contains("اشتراك"))
            return $"Check Plans & Credits: {site}/plans.html\nFor payment issues use the Payment issue button.";
        if (lower.Contains("github"))
            return $"Reconnect GitHub from: {site}/github.html";
        if (lower.Contains("debug") || lower.Contains("flutter") || lower.Contains("article") || lower.Contains("مقال"))
            return $"Browse articles: {site}/articles.html\nAI debugger: {site}/submit-problem.html";

        return $"I couldn't finish an AI answer right now. Use the site tools:\n👉 Debugger: {site}/submit-problem.html\n👉 Articles: {site}/articles.html\n👉 Plans: {site}/plans.html";
    }

    private async Task<bool> TryStartSuggestedActionAsync(
        long chatId,
        TelegramConversation convo,
        string action,
        CancellationToken ct)
    {
        switch ((action ?? "none").Trim().ToLowerInvariant())
        {
            case "restore":
                await SetStateAsync(convo, TelegramBotStates.RestoreAwaitEmail, null, ct);
                await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                    "Starting Restore account — send the deactivated account email."), ct);
                return true;
            case "change_email":
                await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitAccountEmail, null, ct);
                await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                    "Starting Change email — send your current account email."), ct);
                return true;
            case "payment":
                await SetStateAsync(convo, TelegramBotStates.PaymentAwaitCode, null, ct);
                await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                    "Starting Payment issue — send your DP- payment code."), ct);
                return true;
            case "feedback":
                await SetStateAsync(convo, TelegramBotStates.FeedbackAwaitText, null, ct);
                await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                    "Starting Feedback — send your suggestion in one message."), ct);
                return true;
            case "open_ticket":
                return false; // handled by need_ticket confirm flow
            default:
                return false;
        }
    }

    private static bool LooksLikeRestoreIntent(string text) =>
        ContainsAny(text, "restore", "استرجع", "استعادة", "حساب معطل", "deactivated");

    private static bool LooksLikeEmailChangeIntent(string text) =>
        ContainsAny(text, "change email", "غير الايميل", "تغيير الايميل", "تغيير البريد", "change my email");

    private static bool LooksLikePaymentIntent(string text) =>
        ContainsAny(text, "payment", "دفع", "paymob", "فاتورة", "اشتراك مش متفعل", "pro مش");

    private static bool LooksLikeFeedbackIntent(string text) =>
        ContainsAny(text, "suggestion", "feedback", "اقتراح", "مقترح", "فيedback");

    private static bool ContainsAny(string text, params string[] needles)
    {
        foreach (var n in needles)
        {
            if (text.Contains(n, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private static string EscapeForTelegramHtml(string text)
    {
        // We ask the model for plain text; escape so accidental < > don't break Telegram HTML parse_mode.
        return text
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal);
    }

    private static string Truncate(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var trimmed = value.Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max];
    }

    private static string InferMimeFromTelegramPath(string? filePath, string? originalFileName)
    {
        var name = (originalFileName ?? filePath ?? string.Empty).ToLowerInvariant();
        if (name.EndsWith(".png")) return "image/png";
        if (name.EndsWith(".webp")) return "image/webp";
        if (name.EndsWith(".gif")) return "image/gif";
        if (name.EndsWith(".pdf")) return "application/pdf";
        if (name.EndsWith(".jpg") || name.EndsWith(".jpeg") || name.Contains("/photos/") || name.Contains("photo"))
            return "image/jpeg";
        return "application/octet-stream";
    }

    #region Restore

    private async Task HandleRestoreEmailAsync(long chatId, TelegramConversation convo, string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToLowerInvariant();
        if (!normalized.Contains('@'))
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "That doesn't look like an email. Try again."), ct);
            return;
        }

        var user = await _db.Users.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);

        if (user == null || !user.IsDeleted)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "No deactivated account found for that email. Check the address or Cancel."), ct);
            return;
        }

        var otp = await CreateAndSendOtpAsync(user, user.Email, "TelegramRestore", ct);
        await SetStateAsync(convo, TelegramBotStates.RestoreAwaitOtp,
            JsonSerializer.Serialize(new { userId = user.UserId, email = user.Email }), ct);
        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
            $"I sent an OTP to {user.Email}. Reply with the code."), ct);
        _ = otp;
    }

    private async Task HandleRestoreOtpAsync(long chatId, TelegramConversation convo, string code, CancellationToken ct)
    {
        var payload = ParsePayload(convo.PayloadJson);
        if (!payload.TryGetProperty("userId", out var uidEl))
        {
            await ResetIdleAsync(chatId, convo, "Session expired. Start again.", ct);
            return;
        }

        var userId = uidEl.GetInt32();
        var ok = await VerifyOtpAsync(userId, code, "TelegramRestore", ct);
        if (!ok)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Invalid or expired OTP. Try again or Cancel."), ct);
            return;
        }

        var user = await _db.Users.IgnoreQueryFilters().FirstAsync(u => u.UserId == userId, ct);
        user.IsDeleted = false;
        user.DeletedAt = null;
        await _db.SaveChangesAsync(ct);

        await SetStateAsync(convo, TelegramBotStates.Idle, null, ct);
        await SendMenuAsync(chatId, "✅ Account restored successfully. You can log in on the website now.", ct);
    }

    #endregion

    #region Email change

    private async Task HandleEmailChangeAccountEmailAsync(long chatId, TelegramConversation convo, string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalized && !u.IsDeleted, ct);
        if (user == null)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "No active account found for that email."), ct);
            return;
        }

        await CreateAndSendOtpAsync(user, user.Email, "TelegramEmailChangeOld", ct);
        await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitOldOtp,
            JsonSerializer.Serialize(new { userId = user.UserId, oldEmail = user.Email }), ct);
        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
            $"OTP sent to {user.Email}. Reply with the code to prove ownership."), ct);
    }

    private async Task HandleEmailChangeOldOtpAsync(long chatId, TelegramConversation convo, string code, CancellationToken ct)
    {
        var payload = ParsePayload(convo.PayloadJson);
        var userId = payload.GetProperty("userId").GetInt32();
        if (!await VerifyOtpAsync(userId, code, "TelegramEmailChangeOld", ct))
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Invalid or expired OTP. Try again."), ct);
            return;
        }

        await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitNewEmail, convo.PayloadJson, ct);
        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Verified. Send your new email address."), ct);
    }

    private async Task HandleEmailChangeNewEmailAsync(long chatId, TelegramConversation convo, string newEmail, CancellationToken ct)
    {
        var normalized = newEmail.Trim().ToLowerInvariant();
        if (!normalized.Contains('@'))
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Invalid email. Try again."), ct);
            return;
        }

        var taken = await _db.Users.IgnoreQueryFilters().AnyAsync(u => u.Email.ToLower() == normalized, ct);
        if (taken)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "That email is already in use."), ct);
            return;
        }

        var payload = ParsePayload(convo.PayloadJson);
        var userId = payload.GetProperty("userId").GetInt32();
        var user = await _db.Users.FirstAsync(u => u.UserId == userId, ct);

        await CreateAndSendOtpAsync(user, normalized, "TelegramEmailChangeNew", ct, pendingEmail: normalized);

        var next = JsonSerializer.Serialize(new
        {
            userId,
            oldEmail = payload.GetProperty("oldEmail").GetString(),
            newEmail = normalized
        });
        await SetStateAsync(convo, TelegramBotStates.EmailChangeAwaitNewOtp, next, ct);
        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
            $"OTP sent to {normalized}. Reply with the code."), ct);
    }

    private async Task HandleEmailChangeNewOtpAsync(long chatId, TelegramConversation convo, string code, CancellationToken ct)
    {
        var payload = ParsePayload(convo.PayloadJson);
        var userId = payload.GetProperty("userId").GetInt32();
        var newEmail = payload.GetProperty("newEmail").GetString()!;
        if (!await VerifyOtpAsync(userId, code, "TelegramEmailChangeNew", ct, pendingEmail: newEmail))
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Invalid or expired OTP. Try again."), ct);
            return;
        }

        var user = await _db.Users.FirstAsync(u => u.UserId == userId, ct);
        user.Email = newEmail;
        user.EmailVerifiedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await SetStateAsync(convo, TelegramBotStates.Idle, null, ct);
        await SendMenuAsync(chatId, $"✅ Email updated and verified to {newEmail}.", ct);
    }

    #endregion

    #region Support ticket

    private async Task HandleSupportTicketConfirmAsync(long chatId, TelegramConversation convo, string text, CancellationToken ct)
    {
        var yes = text.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                  text.Equals("y", StringComparison.OrdinalIgnoreCase) ||
                  text.Equals("اه", StringComparison.OrdinalIgnoreCase) ||
                  text.Equals("أيوه", StringComparison.OrdinalIgnoreCase) ||
                  text.Equals("ايوه", StringComparison.OrdinalIgnoreCase);

        var no = text.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                 text.Equals("n", StringComparison.OrdinalIgnoreCase) ||
                 text.Equals("لا", StringComparison.OrdinalIgnoreCase);

        if (no)
        {
            await ResetIdleAsync(chatId, convo, "OK — no ticket opened.", ct);
            return;
        }

        if (!yes && !text.StartsWith("email:", StringComparison.OrdinalIgnoreCase))
        {
            await HandleKnowledgeOrHelpAsync(chatId, convo, text, ct);
            return;
        }

        var payload = ParsePayload(convo.PayloadJson);
        var problem = payload.TryGetProperty("problem", out var p) ? p.GetString() : "Site issue reported via Telegram";
        var userId = await ResolveUserForChatAsync(chatId, convo, text, ct);
        if (userId == null)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
                "To open a ticket, send your registered email like:\nemail: you@example.com"), ct);
            return;
        }

        var ticket = await _tickets.CreateAsync(userId.Value, new CreateSupportTicketDto
        {
            Title = "Telegram support request",
            Description = problem ?? "Site issue reported via Telegram"
        }, ct);

        await ResetIdleAsync(chatId, convo,
            $"✅ Ticket {ticket.TicketCode} opened. An admin will reply on the website soon.\nOpen: {FrontendBaseUrl()}/support.html", ct);
    }

    #endregion

    #region Payment

    private async Task HandlePaymentCodeAsync(long chatId, TelegramConversation convo, string code, CancellationToken ct)
    {
        var merchantId = code.Trim();
        var order = await _db.PaymentOrders
            .Include(o => o.Plan)
            .FirstOrDefaultAsync(o => o.MerchantOrderId == merchantId, ct);

        if (order == null)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Payment code not found. Check Account → Payments."), ct);
            return;
        }

        var paid = string.Equals(order.Status, "Paid", StringComparison.OrdinalIgnoreCase) || order.PaidAt.HasValue;
        if (paid)
        {
            var usage = await _plans.GetMyUsageAsync(order.UserId, ct);
            if (string.Equals(usage.PlanCode, order.Plan.Code, StringComparison.OrdinalIgnoreCase))
            {
                await ResetIdleAsync(chatId, convo, $"Payment {merchantId} is Paid and {order.Plan.Code} is already active.", ct);
                return;
            }

            await _plans.ActivatePlanAsync(order.UserId, order.Plan.Code, ct, assignmentSource: "Paymob");
            await ResetIdleAsync(chatId, convo, $"✅ Payment verified. {order.Plan.Code} plan activated.", ct);
            return;
        }

        // Not paid yet; ask for screenshot
        await SetStateAsync(convo, TelegramBotStates.PaymentAwaitProof,
            JsonSerializer.Serialize(new { merchantOrderId = merchantId, userId = order.UserId }), ct);
        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId,
            "This payment is not marked Paid in our system. Please send a screenshot/photo of the payment proof."), ct);
    }

    private async Task HandlePaymentProofAsync(
        long chatId,
        TelegramConversation convo,
        string fileId,
        CancellationToken ct,
        string? originalFileName = null,
        string? contentTypeHint = null)
    {
        var payload = ParsePayload(convo.PayloadJson);
        var merchantId = payload.GetProperty("merchantOrderId").GetString()!;
        var userId = payload.GetProperty("userId").GetInt32();

        var file = await _bot.DownloadFileAsync(fileId, ct);
        if (file == null || file.Bytes.Length == 0)
        {
            await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, "Could not download the proof file. Try again."), ct);
            return;
        }

        var contentType = contentTypeHint
            ?? file.MimeType
            ?? InferMimeFromTelegramPath(file.FilePath, originalFileName);
        var relPath = await _attachments.SaveAsync(file.Bytes, contentType, ct, originalFileName);
        var ticket = await _tickets.CreateAsync(userId, new CreateSupportTicketDto
        {
            Title = $"Payment proof: {merchantId}",
            Description = $"User submitted payment proof for {merchantId} via Telegram. Status in DB was not Paid. Please review and activate if valid."
        }, ct);

        // Attach proof as a ticket message owned by the user (images now; any file type later).
        var msg = new SupportTicketMessage
        {
            SupportTicketId = ticket.SupportTicketId,
            SenderUserId = userId,
            IsFromAdmin = false,
            Body = $"Payment proof attached for {merchantId}",
            AttachmentUrl = relPath,
            AttachmentContentType = contentType,
            CreatedAt = DateTime.UtcNow
        };
        _db.SupportTicketMessages.Add(msg);
        await _db.SaveChangesAsync(ct);

        await ResetIdleAsync(chatId, convo,
            $"✅ Proof received. Ticket {ticket.TicketCode} sent to admins. They will activate your plan if payment is valid.\nTrack it on: {FrontendBaseUrl()}/support.html", ct);
    }

    #endregion

    #region Feedback

    private async Task HandleFeedbackTextAsync(long chatId, TelegramConversation convo, string text, CancellationToken ct)
    {
        var userId = convo.LinkedUserId ?? await TryFindUserByRecentEmailAsync(ct);
        _db.UserFeedbacks.Add(new UserFeedback
        {
            UserId = userId,
            TelegramChatId = chatId,
            Source = "Telegram",
            Category = "Suggestion",
            Message = text.Length > 4000 ? text[..4000] : text,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        await ResetIdleAsync(chatId, convo,
            "🙏 Thanks! Your feedback was saved for the team.\n(Note: feedback is stored in Feedback records, not AI Usage.)", ct);
    }

    #endregion

    private async Task HandleCallbackAsync(JsonElement cb, CancellationToken ct)
    {
        var id = cb.TryGetProperty("id", out var cid) ? cid.GetString() : null;
        if (!string.IsNullOrWhiteSpace(id))
        {
            await _bot.AnswerCallbackAsync(id, cancellationToken: ct);
        }
    }

    private async Task<string> CreateAndSendOtpAsync(
        User user,
        string recipientEmail,
        string method,
        CancellationToken ct,
        string? pendingEmail = null)
    {
        var rawOtp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        var verification = new EmailVerification
        {
            UserId = user.UserId,
            CodeHash = HashString(rawOtp),
            Method = method,
            PendingEmail = pendingEmail,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            Attempts = 0,
            CreatedAt = DateTime.UtcNow
        };
        _db.EmailVerifications.Add(verification);
        await _db.SaveChangesAsync(ct);
        await _email.SendVerificationEmailAsync(recipientEmail, user.Name, rawOtp, ct);
        return rawOtp;
    }

    private async Task<bool> VerifyOtpAsync(
        int userId,
        string code,
        string method,
        CancellationToken ct,
        string? pendingEmail = null)
    {
        var codeHash = HashString(code.Trim());
        var query = _db.EmailVerifications
            .Where(v => v.UserId == userId && v.Method == method && v.VerifiedAt == null);
        if (!string.IsNullOrWhiteSpace(pendingEmail))
        {
            query = query.Where(v => v.PendingEmail == pendingEmail);
        }

        var verification = await query.OrderByDescending(v => v.CreatedAt).FirstOrDefaultAsync(ct);
        if (verification == null) return false;
        if (verification.ExpiresAt <= DateTime.UtcNow) return false;
        if (verification.Attempts >= 5) return false;

        verification.Attempts += 1;
        if (!string.Equals(verification.CodeHash, codeHash, StringComparison.OrdinalIgnoreCase))
        {
            await _db.SaveChangesAsync(ct);
            return false;
        }

        verification.VerifiedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<TelegramConversation> GetOrCreateConversationAsync(long chatId, CancellationToken ct)
    {
        var convo = await _db.TelegramConversations.FirstOrDefaultAsync(c => c.ChatId == chatId, ct);
        if (convo != null) return convo;

        convo = new TelegramConversation
        {
            ChatId = chatId,
            State = TelegramBotStates.Idle,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.TelegramConversations.Add(convo);
        await _db.SaveChangesAsync(ct);
        return convo;
    }

    private async Task SetStateAsync(TelegramConversation convo, string state, string? payload, CancellationToken ct)
    {
        convo.State = state;
        convo.PayloadJson = payload;
        convo.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private async Task ResetIdleAsync(long chatId, TelegramConversation convo, string message, CancellationToken ct)
    {
        await SetStateAsync(convo, TelegramBotStates.Idle, null, ct);
        await SendMenuAsync(chatId, message, ct);
    }

    private async Task SendMenuAsync(long chatId, string preface, CancellationToken ct)
    {
        var markup = JsonSerializer.Serialize(new
        {
            keyboard = new[]
            {
                new[] { new { text = TelegramBotCommands.Restore }, new { text = TelegramBotCommands.ChangeEmail } },
                new[] { new { text = TelegramBotCommands.Help }, new { text = TelegramBotCommands.Payment } },
                new[] { new { text = TelegramBotCommands.Feedback }, new { text = TelegramBotCommands.Cancel } }
            },
            resize_keyboard = true
        });

        await _bot.SendMessageAsync(new TelegramOutgoingMessage(chatId, preface, markup), ct);
    }

    private async Task<int?> ResolveUserForChatAsync(long chatId, TelegramConversation convo, string? text, CancellationToken ct)
    {
        if (convo.LinkedUserId.HasValue) return convo.LinkedUserId;

        if (!string.IsNullOrWhiteSpace(text) &&
            text.StartsWith("email:", StringComparison.OrdinalIgnoreCase))
        {
            var email = text["email:".Length..].Trim().ToLowerInvariant();
            var user = await _db.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email && !u.IsDeleted, ct);
            if (user != null)
            {
                convo.LinkedUserId = user.UserId;
                convo.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync(ct);
                return user.UserId;
            }
        }

        return null;
    }

    private Task<int?> TryFindUserByRecentEmailAsync(CancellationToken ct) => Task.FromResult<int?>(null);

    private string FrontendBaseUrl() =>
        (_configuration["Frontend:BaseUrl"] ?? "https://devpilot-ai-three.vercel.app").TrimEnd('/');

    private static JsonElement ParsePayload(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return JsonDocument.Parse("{}").RootElement.Clone();
        return JsonDocument.Parse(json).RootElement.Clone();
    }

    private static string HashString(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
