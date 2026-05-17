using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWorkZadanie.Entities;

public class ComponentManufacturers {
    
    [Key]
    public int Id { get; set; }
    [MaxLength(30)]
    public string Abbreviation { get; set; }
    [MaxLength(300)]
    public string FullName { get; set; }
    
    [Column(TypeName = "date")]
    public DateTime date { get; set; }
    
    public ICollection<Components> Components { get; set; } = new List<Components>();
}