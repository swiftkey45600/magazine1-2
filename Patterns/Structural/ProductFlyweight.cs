namespace ECommerce.Patterns.Structural
{
    public class ProductFlyweight
    {
        public string Brand { get; }
        public string Description { get; }
        public string Image { get; }

        public ProductFlyweight(string brand, string description, string image)
        {
            Brand = brand;
            Description = description;
            Image = image;
        }
    }
}
