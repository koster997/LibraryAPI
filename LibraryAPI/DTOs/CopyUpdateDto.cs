using System.Text.Json.Serialization;

namespace LibraryApi.Dtos;

public class CopyUpdateDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("bookId")]
    public int BookId { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; } = null!;
}