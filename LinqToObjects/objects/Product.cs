namespace LinqToObjects.objects;

public class Product
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public int StockQuantity { get; set; }
    public double Rating { get; set; }
    public DateTime LaunchDate { get; set; }

    public override string ToString()
    {
        return $"Id: {ProductID}, Name: {Name}, Price: {Price}";
    }
}