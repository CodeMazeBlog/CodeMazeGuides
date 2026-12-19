using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using System.Text;

namespace ITextBasics
{
    public static class PdfTextReader
    {
        public static string ReadAllText(string pdfFileName)
        {
            using var reader = new PdfReader(pdfFileName);
            using var pdfDocument = new PdfDocument(reader);

            var text = new StringBuilder();
            for (int page = 1; page <= pdfDocument.GetNumberOfPages(); page++)
            {
                text.AppendLine(PdfTextExtractor.GetTextFromPage(pdfDocument.GetPage(page)));
            }

            return text.ToString();
        }
    }
}
