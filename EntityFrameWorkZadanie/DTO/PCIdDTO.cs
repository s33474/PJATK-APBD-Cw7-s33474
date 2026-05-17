namespace EntityFrameWorkZadanie.DTO;

public class PCIdDTO {
    
    public int Id { get; set; }
    public string Name { get; set; }
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    
    public IEnumerable<PCComponentDto> Components { get; set; }
}