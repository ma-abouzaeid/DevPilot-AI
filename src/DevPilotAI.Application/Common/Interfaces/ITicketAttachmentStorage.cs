namespace DevPilotAI.Application.Common.Interfaces;

public interface ITicketAttachmentStorage
{
    /// <summary>Saves any ticket file (images now; pdf/docs later). Returns public relative URL path.</summary>
    Task<string> SaveAsync(
        byte[] bytes,
        string? contentType,
        CancellationToken cancellationToken = default,
        string? originalFileName = null);

    /// <summary>Resolves a stored /ticket-attachments/... path to an absolute file on disk.</summary>
    string? ResolveAbsolutePath(string? relativeUrl);

    string InferFileName(string? relativeUrl, string? contentType = null, string? preferredName = null);
}
