namespace Catalog.Entities
{
    public record Category : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //Navigation Property :
        public ICollection<Product> Products { get; set; }
    }
}
