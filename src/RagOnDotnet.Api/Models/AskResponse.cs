namespace RagOnDotnet.Api.Models;

public class AskResponse
{
    public string Answer { get; set; } = string.Empty;
    public List<SearchResult> Sources { get; set; } = new();
    public TimeSpan ProcessingTime { get; set; }
}

public class SearchResult
{
    public int DocumentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Category { get; set; }
    public double Similarity { get; set; }
}
