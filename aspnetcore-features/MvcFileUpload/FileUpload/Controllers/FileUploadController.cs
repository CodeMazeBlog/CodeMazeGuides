using Microsoft.AspNetCore.Mvc;

namespace FileUpload.Controllers;

public class FileUploadController : Controller
{
    private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

    private static readonly string[] AllowedExtensions = [".jpg", ".png", ".pdf"];

    private readonly string _uploadFolder;

    public FileUploadController(IWebHostEnvironment environment)
    {
        // a folder next to the project, so outside of the application and its wwwroot folder
        _uploadFolder = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "..", "UploadedFiles"));
    }

    [HttpPost("FileUpload")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(List<IFormFile> files)
    {
        foreach (var formFile in files)
        {
            var extension = Path.GetExtension(formFile.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest("Only .jpg, .png and .pdf files are allowed.");
            }

            if (formFile.Length > MaxFileSize)
            {
                return BadRequest("A file can't be larger than 2 MB.");
            }
        }

        Directory.CreateDirectory(_uploadFolder);

        long size = files.Sum(f => f.Length);
        var count = 0;

        foreach (var formFile in files)
        {
            if (formFile.Length > 0)
            {
                // our own random name, never the FileName that the browser sends
                var filePath = Path.Combine(_uploadFolder, Path.GetRandomFileName());

                using (var stream = new FileStream(filePath, FileMode.CreateNew))
                {
                    await formFile.CopyToAsync(stream);
                }

                count++;
            }
        }

        return Ok(new { count, size });
    }
}
