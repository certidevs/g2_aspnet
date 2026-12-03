using G2AspNet.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace G2AspNet.Tests;

public sealed class ImageStorageTests
{
    [Fact]
    public void Save_AcademyPortrait_WritesToAcademyFolder()
    {
        var root = Path.Combine(Path.GetTempPath(), $"g2-aspnet-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);

        try
        {
            var environment = new TestWebHostEnvironment
            {
                WebRootPath = root,
                ContentRootPath = root
            };
            var storage = new ImageStorage(
                environment,
                Options.Create(new ImageStorageOptions()),
                NullLogger<ImageStorage>.Instance);
            using var stream = new MemoryStream([137, 80, 78, 71, 13, 10, 26, 10, 1, 2, 3, 4]);
            var file = new FormFile(stream, 0, stream.Length, "Portrait", "portrait.png");

            var result = storage.Save(file, ImageFolder.Academies);

            Assert.True(result.Succeeded, result.Error);
            var fileName = Assert.IsType<string>(result.FileName);
            Assert.True(File.Exists(Path.Combine(root, "uploads", "academies", fileName)));
            Assert.False(Directory.Exists(Path.Combine(root, "uploads", "avatars")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
