namespace FlavorAnalytics.Domain.Entities;

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public decimal ConversionFactorToBase { get; set; }
    public int UnitTypeId { get; set; }
    public UnitType? Type { get; set; }
}