using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using JobTracker.Api.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;


namespace JobTracker.Tests;

public class TestServer : WebApplicationFactory<Program>
{
    private readonly string database = $"JobTrackerTests_{Guid.NewGuid():N}";

    private string Connection => $@"Server=(localdb)\MSSQLLocalDB;Database={database};Integrated Security=True;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:JobTracker", Connection);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        var options = new DbContextOptionsBuilder<JobContext>().UseSqlServer(Connection).Options;
        await using var db = new JobContext(options);
        await db.Database.EnsureDeletedAsync();
    }
}

public class JobApiTests(TestServer server) : IClassFixture<TestServer>
{
    private const string Path = "/api/job-applications";
    private readonly HttpClient client = server.CreateClient();

    [Fact]
    public async Task Application_can_be_created_listed_updated_and_deleted()
    {
        var job = new { company = "Acme", position = "Developer", appliedOn = "2026-01-10", status = "Applied" };
        var created = await client.PostAsJsonAsync(Path, job);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var url = created.Headers.Location!;
        var list = await client.GetFromJsonAsync<JsonElement[]>(Path);
        Assert.Equal("Acme", Assert.Single(list!).GetProperty("company").GetString());

        var updated = await client.PutAsJsonAsync(url, job with { status = "Offered" });
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
        var result = await client.GetFromJsonAsync<JsonElement>(url);
        Assert.Equal("Offered", result.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.PutAsJsonAsync(url, job)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(url)).StatusCode);
    }

    [Theory]
    [InlineData(" ", "Applied")]
    [InlineData("Acme", "Unknown")]
    public async Task Invalid_input_returns_bad_request(string company, string status)
    {
        var response = await client.PostAsJsonAsync(Path,
            new { company, position = "Developer", appliedOn = "2026-01-10", status });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Swagger_documents_the_collection()
    {
        Assert.Contains(Path, await client.GetStringAsync("/swagger/v1/swagger.json"));
        Assert.Contains("Swagger", await client.GetStringAsync("/swagger/index.html"));
    }
}

