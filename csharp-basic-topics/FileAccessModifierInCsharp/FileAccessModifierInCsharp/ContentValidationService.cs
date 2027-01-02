namespace FileAccessModifierInCsharp;

public interface IFileNameRule
{
    bool IsValid(string fileName);
}

public class ContentValidationService
{
    private readonly IFileNameRule _rule = new PdfOnlyRule();

    public bool CanUpload(string fileName) => _rule.IsValid(fileName);
}

file class PdfOnlyRule : IFileNameRule
{
    public bool IsValid(string fileName) =>
        fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
}
