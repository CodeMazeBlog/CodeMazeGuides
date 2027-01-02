using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MvcFileUpload.Tests;

public sealed partial class FileUploadTests : IDisposable
{
    private const int MaxFileSize = 2 * 1024 * 1024;

    // Each test has its own content root, so the application stores the files in a folder that only this test sees.
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("MvcFileUpload");
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public FileUploadTests()
    {
        var contentRoot = _root.CreateSubdirectory("FileUpload").FullName;

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseContentRoot(contentRoot));
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
    }

    [Fact]
    public async Task WhenThePageIsShown_ThenTheFormSendsMultipartDataToTheAction()
    {
        var page = await _client.GetStringAsync("/");

        Assert.Contains("<form method=\"post\" enctype=\"multipart/form-data\" action=\"/FileUpload\">", page);
        Assert.Contains("<input type=\"file\" name=\"files\" multiple />", page);
    }

    [Fact]
    public async Task WhenFilesAreAllowed_ThenTheyAreStoredAndTheAnswerHoldsNoPath()
    {
        var response = await UploadAsync(("photo.JPG", "first"u8.ToArray()), ("report.pdf", "second one"u8.ToArray()));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"count\":2,\"size\":15}", await response.Content.ReadAsStringAsync());
        Assert.Equal(["first", "second one"], StoredFiles().Select(f => File.ReadAllText(f.FullName)).Order());
    }

    [Theory]
    [InlineData("photo.jpg")]
    [InlineData("../../photo.jpg")]
    [InlineData("C:\\inetpub\\wwwroot\\photo.jpg")]
    public async Task WhenTheFileIsStored_ThenItHasARandomNameInTheUploadFolder(string fileName)
    {
        await UploadAsync((fileName, "content"u8.ToArray()));

        var file = Assert.Single(StoredFiles());
        Assert.DoesNotContain("photo", file.Name);
        Assert.Equal(Path.Combine(_root.FullName, "UploadedFiles"), file.DirectoryName);
    }

    [Theory]
    [InlineData("tool.exe")]
    [InlineData("page.html")]
    [InlineData("photo.jpg.exe")]
    [InlineData("photo")]
    public async Task WhenTheExtensionIsNotAllowed_ThenNothingIsStored(string fileName)
    {
        var response = await UploadAsync(("photo.jpg", "content"u8.ToArray()), (fileName, "content"u8.ToArray()));

        await AssertRefusedAsync(response, "Only .jpg, .png and .pdf files are allowed.");
    }

    [Fact]
    public async Task WhenTheFileIsTooLarge_ThenNothingIsStored()
    {
        var response = await UploadAsync(("photo.jpg", new byte[MaxFileSize + 1]));

        await AssertRefusedAsync(response, "A file can't be larger than 2 MB.");
    }

    [Fact]
    public async Task WhenTheFileHasExactlyTheMaximumSize_ThenItIsStored()
    {
        await UploadAsync(("photo.jpg", new byte[MaxFileSize]));

        Assert.Equal(MaxFileSize, Assert.Single(StoredFiles()).Length);
    }

    [Fact]
    public async Task WhenTheAntiforgeryFieldIsMissing_ThenNothingIsStored()
    {
        var response = await _client.PostAsync("/FileUpload", FormWith([("photo.jpg", "content"u8.ToArray())]));

        await AssertRefusedAsync(response, "");
    }

    [Fact]
    public async Task WhenTheFileIsEmpty_ThenItIsNotStored()
    {
        var response = await UploadAsync(("photo.jpg", []));

        Assert.Equal("{\"count\":0,\"size\":0}", await response.Content.ReadAsStringAsync());
        Assert.Empty(StoredFiles());
    }

    [Fact]
    public async Task WhenNoFileIsChosen_ThenTheActionGetsAnEmptyList()
    {
        // a browser sends an empty file input as a part without a name and without content
        var form = FormWith([]);
        var emptyPart = new ByteArrayContent([]);
        emptyPart.Headers.TryAddWithoutValidation("Content-Disposition", "form-data; name=\"files\"; filename=\"\"");
        form.Add(emptyPart);

        var response = await PostWithTokenAsync(form);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"count\":0,\"size\":0}", await response.Content.ReadAsStringAsync());
    }

    private Task<HttpResponseMessage> UploadAsync(params (string Name, byte[] Content)[] files) =>
        PostWithTokenAsync(FormWith(files));

    private async Task<HttpResponseMessage> PostWithTokenAsync(MultipartFormDataContent form)
    {
        var page = await _client.GetStringAsync("/");
        form.Add(new StringContent(TokenField().Match(page).Groups[1].Value), "__RequestVerificationToken");

        return await _client.PostAsync("/FileUpload", form);
    }

    private static MultipartFormDataContent FormWith((string Name, byte[] Content)[] files)
    {
        var form = new MultipartFormDataContent();

        foreach (var (name, content) in files)
        {
            form.Add(new ByteArrayContent(content), "files", name);
        }

        return form;
    }

    private async Task AssertRefusedAsync(HttpResponseMessage response, string message)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(message, await response.Content.ReadAsStringAsync());
        Assert.Empty(StoredFiles());
    }

    private FileInfo[] StoredFiles() => _root.GetFiles("*", SearchOption.AllDirectories);

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        _root.Delete(recursive: true);
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenField();
}
