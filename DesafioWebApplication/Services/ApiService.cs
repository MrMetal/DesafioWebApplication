using DesafioWebApplication.Models;

namespace DesafioWebApplication.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task SendBooksAsync(List<Book> books)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(books);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        Console.WriteLine("➡ Enviando dados para API externa...");
        var response = await _httpClient.PostAsync("https://httpbin.org/post", content);

        Console.WriteLine($"✔ Status da requisição: {response.StatusCode}");

        var responseString = await response.Content.ReadAsStringAsync();

        // Mostra resumo do que foi enviado
        using var doc = System.Text.Json.JsonDocument.Parse(responseString);
        if (doc.RootElement.TryGetProperty("json", out var sentData))
        {
            Console.WriteLine("📦 Resumo do que foi enviado:");
            Console.WriteLine(sentData);
        }
    }
}