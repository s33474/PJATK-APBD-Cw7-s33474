namespace EntityFrameWorkZadanie.DTO;

public class ComponentDetailDTO {
    public string code { get; set; }
    public string name { get; set; }
    public string description { get; set; }
    public ComponentDetailManufacturerDTO manufacturer { get; set; }
    public componentTypeDTO type { get; set; }
}