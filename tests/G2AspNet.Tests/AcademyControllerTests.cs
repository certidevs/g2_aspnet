using G2AspNet.Controllers;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace G2AspNet.Tests;

public sealed class AcademyControllerTests
{
    [Fact]
    public async Task Index_FiltersAcademiesByAutonomousCommunityAcrossCities()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new ApplicationDbContext(options);
        await context.Database.EnsureCreatedAsync();
        await context.Academies.AddRangeAsync(
            CreateAcademy("Future Coders", "Málaga", AutonomousCommunityType.Andalucia),
            CreateAcademy("Innovation Academy", "Granada", AutonomousCommunityType.Andalucia),
            CreateAcademy("Digital Skills Hub", "Sevilla", AutonomousCommunityType.Andalucia),
            CreateAcademy("Adecco School", "Madrid", AutonomousCommunityType.ComunidadDeMadrid));
        await context.SaveChangesAsync();

        var controller = new AcademyController(context, CreateImageStorage());
        var result = await controller.Index(null, null, AutonomousCommunityType.Andalucia);

        var view = Assert.IsType<ViewResult>(result);
        var academies = Assert.IsType<List<Academy>>(view.Model);
        Assert.Contains(academies, academy => academy.City == "Málaga");
        Assert.Contains(academies, academy => academy.City == "Granada");
        Assert.DoesNotContain(academies, academy => academy.City == "Madrid");

        var cities = Assert.IsType<List<string>>(view.ViewData["Cities"]);
        Assert.Equal(["Granada", "Málaga", "Sevilla"], cities);
    }

    private static Academy CreateAcademy(
        string name,
        string city,
        AutonomousCommunityType community) =>
        new()
        {
            Name = name,
            City = city,
            Address = "Calle de prueba, 1",
            AutonomousCommunity = community
        };

    private static ImageStorage CreateImageStorage() =>
        new(
            new TestWebHostEnvironment(),
            Options.Create(new ImageStorageOptions()),
            NullLogger<ImageStorage>.Instance);

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "G2AspNet.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
