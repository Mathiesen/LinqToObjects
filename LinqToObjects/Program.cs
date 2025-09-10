namespace LinqToObjects;

class Program
{
    static void Main(string[] args)
    {
        var customers = DataGenerator.GetCustomers();
        var products = DataGenerator.GetProducts();
        var orders = DataGenerator.GetOrders();
    }
}