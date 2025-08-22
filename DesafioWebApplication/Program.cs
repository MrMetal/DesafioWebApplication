using DesafioWebApplication.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddSingleton<ScraperService>();
builder.Services.AddSingleton<ExportService>();
builder.Services.AddSingleton<ApiService>();

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();
builder.Configuration.AddCommandLine(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/scrape", async (string? categories, 
    decimal? minPrice, 
    decimal? maxPrice, 
    int? minRating, 
    ScraperService scraper, 
    ExportService export, 
    ApiService api, 
    IConfiguration config) =>
{
// Carrega defaults do appsettings.json ou env/args
    var options = config.GetSection("ScraperOptions").Get<ScraperOptions>() ?? new ScraperOptions();

    var categoryList = !string.IsNullOrWhiteSpace(categories)
        ? categories.Split(',').Select(c => c.Trim()).ToList()
        : options.Categories?.Split(',').Select(c => c.Trim()).ToList() ?? new List<string>();

    var minP = minPrice ?? options.MinPrice;
    var maxP = maxPrice ?? options.MaxPrice;
    var minR = minRating ?? options.MinRating;

    try
    {
        var books = await scraper.ScrapeAsync(categoryList, minP, maxP, minR);

        await export.ExportJsonAsync(books, "books.json");
        await export.ExportXmlAsync(books, "books.xml");

        await api.SendBooksAsync(books);

        return Results.Ok(new
        {
            TotalBooks = books.Count,
            Message = "Scraping concluído e dados enviados."
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();

public class ScraperOptions
{
    public string? Categories { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinRating { get; set; }
}
