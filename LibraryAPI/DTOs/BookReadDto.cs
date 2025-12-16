using System.Text.Json.Serialization;

namespace LibraryApi.Dtos;

public class BookReadDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("author")]
    public AuthorReadDto Author { get; set; } = null!;
}