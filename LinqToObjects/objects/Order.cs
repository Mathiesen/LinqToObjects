namespace LinqToObjects.objects;

public class Order
{
    public int OrderID { get; set; }
    public int CustomerID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public Status Status { get; set; }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
