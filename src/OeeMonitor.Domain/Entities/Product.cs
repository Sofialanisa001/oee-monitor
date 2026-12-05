namespace OeeMonitor.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; } = true;

}