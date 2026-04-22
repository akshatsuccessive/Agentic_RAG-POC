using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace AgenticRAGPOC2.Services;

class PdfTextExtractor
{
    // Extracts and normalizes text from all pages of a PDF file
    public string ExtractText(string pdfPath)
    {
        var builder = new StringBuilder();

        using var document = PdfDocument.Open(pdfPath);
        foreach (var page in document.GetPages())
        {
            builder.AppendLine(page.Text);
        }

        var text = builder.ToString();
        return Regex.Replace(text, @"\s+", " ").Trim();
    }
}
