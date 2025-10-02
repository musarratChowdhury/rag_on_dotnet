namespace RagOnDotnet.Api.Models;

public class AskRequest
{
    public string Question { get; set; } = string.Empty;
    public int MaxResults { get; set; } = 5;
    public double SimilarityThreshold { get; set; } = 0.7;
}
