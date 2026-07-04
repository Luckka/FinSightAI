using FinancialKnowledge.Application.Ingestion.Abstractions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace FinancialKnowledge.Infrastructure.TextExtraction;

public sealed class PlainTextExtractor : ITextExtractor
{
    public async Task<string> ExtractAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(fileName);

        if (contentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return ExtractPdf(content);
        }

        if (contentType.Equals("application/vnd.openxmlformats-officedocument.wordprocessingml.document", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".docx", StringComparison.OrdinalIgnoreCase))
        {
            return ExtractDocx(content);
        }

        if (contentType.Equals("text/plain", StringComparison.OrdinalIgnoreCase) ||
            contentType.Equals("text/csv", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".txt", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
        {
            using var reader = new StreamReader(content, leaveOpen: true);
            return await reader.ReadToEndAsync(cancellationToken);
        }

        using var fallbackReader = new StreamReader(content, leaveOpen: true);
        return await fallbackReader.ReadToEndAsync(cancellationToken);
    }

    private static string ExtractPdf(Stream content)
    {
        using var document = PdfDocument.Open(content);
        return string.Join(
            Environment.NewLine,
            document.GetPages().Select(page => $"[Page {page.Number}] {page.Text}"));
    }

    private static string ExtractDocx(Stream content)
    {
        using var document = WordprocessingDocument.Open(content, false);
        var paragraphs = document.MainDocumentPart?.Document.Body?
            .Descendants<Paragraph>()
            .Select(paragraph => paragraph.InnerText)
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToArray() ?? [];

        return string.Join(Environment.NewLine, paragraphs);
    }
}
