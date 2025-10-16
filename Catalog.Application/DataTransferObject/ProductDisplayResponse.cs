namespace Catalog.Application.DataTransferObject
{
    //public class ProductDisplayResponse
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string? Description { get; set; }
    //    public decimal Price { get; set; }
    //    public Double? Raiting { get; set; }        
    //}

    public record ProductDisplayResponse(
        int Id,
        string name,
        string? Description,
        decimal Price,
        double? Raiting);
}
