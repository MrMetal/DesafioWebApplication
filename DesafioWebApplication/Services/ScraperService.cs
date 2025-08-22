using DesafioWebApplication.Models;
using HtmlAgilityPack;
using System.Globalization;

namespace DesafioWebApplication.Services;

public class ScraperService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://books.toscrape.com/";

    public ScraperService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Book>> ScrapeAsync(List<string> categories, decimal? minPrice = null, decimal? maxPrice = null, int? minRating = null)
    {
        var books = new List<Book>();

        foreach (var category in categories)
        {
            var categoryUrl = await GetCategoryUrl(category);
            if (categoryUrl == null)
            {
                Console.WriteLine($"Categoria '{category}' não encontrada.");
                continue;
            }

            Console.WriteLine($"Categoria '{category}' encontrada: {categoryUrl}");
            var pageUrl = categoryUrl;

            while (!string.IsNullOrEmpty(pageUrl))
            {
                Console.WriteLine($"Processando página: {pageUrl}");
                string html;

                try
                {
                    html = await _httpClient.GetStringAsync(pageUrl);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao baixar página '{pageUrl}': {ex.Message}");
                    break;
                }

                var doc = new HtmlDocument();
                doc.LoadHtml(html);

                var nodes = doc.DocumentNode.SelectNodes("//article[@class='product_pod']");
                if (nodes == null || nodes.Count == 0)
                {
                    Console.WriteLine("Nenhum livro encontrado nesta página.");
                    break;
                }

                foreach (var node in nodes)
                {
                    var title = node.SelectSingleNode(".//h3/a")?.GetAttributeValue("title", "").Trim() ?? "";

                    var priceText = node.SelectSingleNode(".//p[@class='price_color']")?.InnerText.Replace("£", "").Trim() ?? "0";
                    decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price);

                    int rating = 0;
                    var ratingNode = node.SelectSingleNode(".//p[contains(@class,'star-rating')]");
                    if (ratingNode != null)
                    {
                        rating = ratingNode.GetAttributeValue("class", "")
                                           .Split(' ')
                                           .Last()
                                           .Trim() switch
                        {
                            "One" => 1,
                            "Two" => 2,
                            "Three" => 3,
                            "Four" => 4,
                            "Five" => 5,
                            _ => 0
                        };
                    }

                    // filtros opcionais
                    if (price < minPrice) continue;
                    if (price > maxPrice) continue;
                    if (rating < minRating) continue;

                    var href = node.SelectSingleNode(".//h3/a").GetAttributeValue("href", "").Trim();
                    var fullUrl = new Uri(new Uri(pageUrl), href).ToString();

                    books.Add(new Book
                    {
                        Title = title,
                        Price = price,
                        Rating = rating,
                        Category = category,
                        Url = fullUrl
                    });
                }

                //Próxima página
                var nextNode = doc.DocumentNode.SelectSingleNode("//li[@class='next']/a");
                pageUrl = nextNode != null
                    ? new Uri(new Uri(pageUrl), nextNode.GetAttributeValue("href", "").Trim()).ToString()
                    : null;
            }
        }

        Console.WriteLine($"Scraping finalizado. Total de livros encontrados (após filtros): {books.Count}");
        return books;
    }

    private async Task<string?> GetCategoryUrl(string categoryName)
    {
        string html;
        try
        {
            html = await _httpClient.GetStringAsync(BaseUrl);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao acessar site base: {ex.Message}");
            return null;
        }

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var linkNode = doc.DocumentNode
            .SelectNodes("//ul[@class='nav nav-list']//a")
            ?.FirstOrDefault(a => a.InnerText.Trim().Equals(categoryName, StringComparison.OrdinalIgnoreCase));

        if (linkNode == null) return null;

        var href = linkNode.GetAttributeValue("href", "").Trim();
        return new Uri(new Uri(BaseUrl), href).ToString();
    }
}