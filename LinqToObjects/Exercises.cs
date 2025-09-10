using LinqToObjects.objects;

namespace LinqToObjects;

public class Exercises
{
    // Basic filtering and selection
    // Find all premium customers and return their names and cities.
    public static List<(string Name, string City)> GetPremiumCustomers(
        List<Customer> customers)
    {
        return null;
    }
    
    // Where with Complex Conditions
    // Find all electronics products that cost more than $100
    // and have a rating above 4.0.
    public static List<Product> GetHighValueElectronics(
        List<Product> products)
    {
        return null;
    }
    
    // Ordering and Take
    // Get the top 3 most expensive products, ordered by price (highest first).
    public static List<Product> GetTopExpensiveProducts(
        List<Product> products)
    {
        return null;
    }
    
    // Aggregation Functions
    // Calculate the total value of all delivered orders.
    public static decimal GetTotalDeliveredOrderValue(
        List<Order> orders)
    {
        return 0;
    }
    // Grouping
    // Group products by category and return the count
    // and average price for each category.
    public static Dictionary<string, (int Count, decimal AvgPrice)> GetProductStatsByCategory(
        List<Product> products)
    {
        return null;
    }
    
    // Join Operations
    // Create a report showing customer names
    // with their total number of orders and total amount spent.
    public static List<(string CustomerName, int OrderCount, decimal TotalSpent)> 
        GetCustomerOrderSummary(List<Customer> customers, List<Order> orders)
    {
        return null;
    }
    
    // Working with Nested Collections
    // Find all unique product IDs that have been ordered at least once.
    public static List<int> GetOrderedProductIds(
        List<Order> orders)
    {
        return null;
    }
    
    // Complex Query with Multiple Operations
    // Find customers from Europe (UK, Germany, France) who have placed orders worth more than $200 total,
    // and return their details along with their order statistics.
    public static List<(Customer Customer, int OrderCount, decimal TotalSpent)> 
        GetHighSpendingEuropeanCustomers(
            List<Customer> customers, 
            List<Order> orders)
    {
        return null;
    }
    
    // Any, All, Contains
    // Find products that are either out of stock (quantity = 0) or have never been ordered.
    public static List<Product> GetUnpopularProducts(
        List<Product> products, 
        List<Order> orders)
    {
        return null;
    }
    
    // Advanced Grouping and Projection
    // Create a monthly sales report showing total orders and revenue for each month in 2024.
    public static List<(int Month, string MonthName, int OrderCount, decimal Revenue)> 
        GetMonthlySalesReport(List<Order> orders)
    {
        return null;
    }
}