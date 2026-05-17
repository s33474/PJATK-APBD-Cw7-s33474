namespace EntityFrameWorkZadanie.DTO;

public class CreatePCDTO {
    
    public string name { get; set; }
    public float weight { get; set; }
    public int warranty { get; set; }
    public DateTime createdAt { get; set; }
    public int stock {get; set;}
}