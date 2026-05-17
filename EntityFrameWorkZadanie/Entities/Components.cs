using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWorkZadanie.Entities;

public class Components
{
    [Key]
    [Column(TypeName = "char(10)")]
    public string Code { get; set; }
    [MaxLength(300)]
    public string Name { get; set; }
    
    public string Description { get; set; }
    
    public int ComponentManuFacturersId { get; set; }
    public ComponentManufacturers ComponentManuFacturers { get; set; }
    
    public int ComponentTypesId { get; set; }
    public ComponentTypes ComponentTypes { get; set; }
    
    public ICollection<PCComponents> PCComponents { get; set; } = new List<PCComponents>();
}