using System.ComponentModel.DataAnnotations;

namespace RagOnDotnet.Api.Models;

public class DocumentEmbedding
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int DocumentId { get; set; }
    
    [Required]
    public float[] Embedding { get; set; } = Array.Empty<float>();
    
    [MaxLength(50)]
    public string Model { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public virtual Document Document { get; set; } = null!;
}
