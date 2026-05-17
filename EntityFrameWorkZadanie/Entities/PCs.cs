using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWorkZadanie.Entities;

public class PCs
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; }
    [Column(TypeName = "float(5)")]
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    
    public ICollection<PCComponents> PCComponents { get; set; } = new List<PCComponents>();
}