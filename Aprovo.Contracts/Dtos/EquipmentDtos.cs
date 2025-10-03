namespace Aprovo.Contracts.Dtos;

public class EquipmentSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class EquipmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class EquipmentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class EquipmentUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class EquipmentPagedResult
{
    public List<EquipmentDto> Items { get; set; } = new();
    public int Total { get; set; }
}
