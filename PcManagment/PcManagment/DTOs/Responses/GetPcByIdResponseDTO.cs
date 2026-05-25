namespace PcManagment.DTOs.Responses;

public class GetPcByIdResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    
    public List<PcComponentDTO> Components { get; set; } = new();
}

public class PcComponentDTO
{
    public int Amount { get; set; }
    public ComponentDetailDTO Component { get; set; } = null!;
}

public class ComponentDetailDTO
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ManufacturerDTO Manufacturer { get; set; } = null!;
    public ComponentTypeDTO Type { get; set; } = null!;
}

public class ManufacturerDTO
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateTime FoundationDate { get; set; }
}

public class ComponentTypeDTO
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string Name { get; set; } = null!;
}