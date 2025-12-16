using System.Text.Json.Serialization;

namespace LibraryApi.Dtos;

public class CopyCreateDto
{
    [JsonPropertyName("bookId")]
    public int BookId { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; } = null!;
}