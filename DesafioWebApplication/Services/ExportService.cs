using DesafioWebApplication.Models;
using System.Text.Json;
using System.Xml.Serialization;

namespace DesafioWebApplication.Services;

public class ExportService
{
    public async Task ExportJsonAsync(List<Book> books, string fileName)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(books, options);
        await File.WriteAllTextAsync(fileName, json);
        Console.WriteLine($"✔ Arquivo JSON exportado: {fileName}");
    }

    public async Task ExportXmlAsync(List<Book> books, string fileName)
    {
        var serializer = new XmlSerializer(typeof(List<Book>));
        await using var stream = File.Create(fileName);
        serializer.Serialize(stream, books);
        Console.WriteLine($"✔ Arquivo XML exportado: {fileName}");
    }
}