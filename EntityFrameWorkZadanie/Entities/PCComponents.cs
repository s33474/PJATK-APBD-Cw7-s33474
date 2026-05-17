using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityFrameWorkZadanie.Entities;

public class PCComponents {
    
    [ForeignKey(nameof(PCs))]
    public int PCId { get; set; }
    public PCs PCs { get; set; }
    
    [ForeignKey(nameof(Components))]
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; }
    public Components Components { get; set; }
    public int Amount { get; set; }
}