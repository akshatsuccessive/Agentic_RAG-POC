namespace AgenticRAGPOC2;

static class PdfDocumentLoader
{
    // Retrieves and sorts PDF files from documents directory
    public static bool TryGetOrderedPdfFiles(string documentsDirectory, out List<string> pdfFiles)
    {
        pdfFiles = [];

        if (!Directory.Exists(documentsDirectory))
        {
            Console.WriteLine($"Documents folder not found: {documentsDirectory}");
            return false;
        }

        pdfFiles = Directory
            .GetFiles(documentsDirectory, "*.pdf", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (pdfFiles.Count == 0)
        {
            Console.WriteLine("No PDF files found in the Documents folder.");
            return false;
        }

        return true;
    }
}
