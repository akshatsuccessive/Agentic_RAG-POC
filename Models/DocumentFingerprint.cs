namespace AgenticRAGPOC2.Models;

// Document metadata fingerprint: path, size, and last-write time for change detection
class DocumentFingerprint : IEquatable<DocumentFingerprint>
{
    public string RelativePath { get; set; } = "";
    public long FileSizeBytes { get; set; }
    public long LastWriteTimeUtcTicks { get; set; }

    // Creates fingerprint with relative path, file size, and modification time for change detection
    public static DocumentFingerprint Create(string filePath, string projectRoot)
    {
        var fileInfo = new FileInfo(filePath);
        return new DocumentFingerprint
        {
            RelativePath = Path.GetRelativePath(projectRoot, filePath),
            FileSizeBytes = fileInfo.Length,
            LastWriteTimeUtcTicks = fileInfo.LastWriteTimeUtc.Ticks
        };
    }

    // Compares fingerprints by path, size, and timestamp
    public bool Equals(DocumentFingerprint? other) =>
        other is not null
        && RelativePath == other.RelativePath
        && FileSizeBytes == other.FileSizeBytes
        && LastWriteTimeUtcTicks == other.LastWriteTimeUtcTicks;

    public override bool Equals(object? obj) => Equals(obj as DocumentFingerprint);

    public override int GetHashCode() => HashCode.Combine(RelativePath, FileSizeBytes, LastWriteTimeUtcTicks);
}
