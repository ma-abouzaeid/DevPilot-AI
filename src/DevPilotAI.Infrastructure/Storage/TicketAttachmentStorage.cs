using DevPilotAI.Application.Common.Interfaces;
using Microsoft.Extensions.Hosting;

namespace DevPilotAI.Infrastructure.Storage;

public class TicketAttachmentStorage : ITicketAttachmentStorage
{
    private readonly IHostEnvironment _env;

    public TicketAttachmentStorage(IHostEnvironment env)
    {
        _env = env;
    }

    private string Root => Path.Combine(_env.ContentRootPath, "App_Data", "ticket-attachments");

    public async Task<string> SaveAsync(
        byte[] bytes,
        string? contentType,
        CancellationToken cancellationToken = default,
        string? originalFileName = null)
    {
        Directory.CreateDirectory(Root);
        var mime = (contentType ?? "application/octet-stream").Trim().ToLowerInvariant();
        var ext = ResolveExtension(mime, originalFileName);
        var name = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}{ext}";
        await File.WriteAllBytesAsync(Path.Combine(Root, name), bytes, cancellationToken);
        return $"/ticket-attachments/{name}";
    }

    public string? ResolveAbsolutePath(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl)) return null;
        var fileName = Path.GetFileName(relativeUrl.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Contains("..", StringComparison.Ordinal) ||
            fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            return null;
        }

        var full = Path.GetFullPath(Path.Combine(Root, fileName));
        var rootFull = Path.GetFullPath(Root) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(full, Path.GetFullPath(Root), StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return File.Exists(full) ? full : null;
    }

    public string InferFileName(string? relativeUrl, string? contentType = null, string? preferredName = null)
    {
        if (!string.IsNullOrWhiteSpace(preferredName))
        {
            var safe = Path.GetFileName(preferredName.Trim());
            if (!string.IsNullOrWhiteSpace(safe)) return safe;
        }

        var fromUrl = Path.GetFileName((relativeUrl ?? string.Empty).Replace('\\', '/'));
        if (!string.IsNullOrWhiteSpace(fromUrl)) return fromUrl;

        return "attachment" + ResolveExtension(contentType ?? "application/octet-stream", null);
    }

    private static string ResolveExtension(string mime, string? originalFileName)
    {
        var fromName = string.IsNullOrWhiteSpace(originalFileName) ? null : Path.GetExtension(originalFileName);
        if (!string.IsNullOrWhiteSpace(fromName) && fromName.Length <= 12)
            return fromName.StartsWith('.') ? fromName.ToLowerInvariant() : "." + fromName.ToLowerInvariant();

        if (mime.Contains("png", StringComparison.Ordinal)) return ".png";
        if (mime.Contains("webp", StringComparison.Ordinal)) return ".webp";
        if (mime.Contains("gif", StringComparison.Ordinal)) return ".gif";
        if (mime.Contains("jpeg", StringComparison.Ordinal) || mime.Contains("jpg", StringComparison.Ordinal)) return ".jpg";
        if (mime.Contains("pdf", StringComparison.Ordinal)) return ".pdf";
        if (mime.Contains("msword", StringComparison.Ordinal)) return ".doc";
        if (mime.Contains("officedocument.wordprocessingml", StringComparison.Ordinal)) return ".docx";
        if (mime.Contains("officedocument.spreadsheetml", StringComparison.Ordinal)) return ".xlsx";
        if (mime.Contains("text/plain", StringComparison.Ordinal)) return ".txt";
        if (mime.Contains("zip", StringComparison.Ordinal)) return ".zip";
        return ".bin";
    }
}
