using System.Text.Json.Serialization;

namespace LibraryApi.Dtos;

public class CopyReadDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("book")]
    public BookReadDto Book { get; set; } = null!;

    [JsonPropertyName("location")]
    public string Location { get; set; } = null!;
}