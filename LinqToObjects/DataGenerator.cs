using LinqToObjects.objects;

namespace LinqToObjects;

public static class DataGenerator
{
    public static List<Customer> GetCustomers()
    {
        return new List<Customer>
        {
            new Customer { CustomerID = 1, Name = "Alice Johnson", Email = "alice@email.com", 
                City = "New York", Country = "USA", RegistrationDate = new DateTime(2022, 1, 15), IsPremium = true },
            new Customer { CustomerID = 2, Name = "Bob Smith", Email = "bob@email.com", 
                City = "London", Country = "UK", RegistrationDate = new DateTime(2021, 8, 20), IsPremium = false },
            new Customer { CustomerID = 3, Name = "Carol Davis", Email = "carol@email.com", 
                City = "Toronto", Country = "Canada", RegistrationDate = new DateTime(2023, 3, 10), IsPremium = true },
            new Customer { CustomerID = 4, Name = "David Wilson", Email = "david@email.com", 
                City = "Sydney", Country = "Australia", RegistrationDate = new DateTime(2022, 11, 5), IsPremium = false },
            new Customer { CustomerID = 5, Name = "Emma Brown", Email = "emma@email.com", 
                City = "Berlin", Country = "Germany", RegistrationDate = new DateTime(2021, 6, 30), IsPremium = true },
            new Customer { CustomerID = 6, Name = "Frank Miller", Email = "frank@email.com", 
                City = "Paris", Country = "France", RegistrationDate = new DateTime(2023, 9, 12), IsPremium = false }
        };
    }
    
    public static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product { ProductID = 101, Name = "Laptop Pro", Price = 1299.99m, Category = "Electronics", 
                StockQuantity = 25, Rating = 4.5, LaunchDate = new DateTime(2023, 1, 1) },
            new Product { ProductID = 102, Name = "Wireless Mouse", Price = 29.99m, Category = "Electronics", 
                StockQuantity = 150, Rating = 4.2, LaunchDate = new DateTime(2022, 6, 15) },
            new Product { ProductID = 103, Name = "Coffee Maker", Price = 89.99m, Category = "Appliances", 
                StockQuantity = 45, Rating = 4.0, LaunchDate = new DateTime(2022, 3, 20) },
            new Product { ProductID = 104, Name = "Running Shoes", Price = 129.99m, Category = "Sports", 
                StockQuantity = 80, Rating = 4.7, LaunchDate = new DateTime(2023, 4, 10) },
            new Product { ProductID = 105, Name = "Smartphone", Price = 799.99m, Category = "Electronics", 
                StockQuantity = 35, Rating = 4.3, LaunchDate = new DateTime(2023, 8, 1) },
            new Product { ProductID = 106, Name = "Yoga Mat", Price = 39.99m, Category = "Sports", 
                StockQuantity = 100, Rating = 4.1, LaunchDate = new DateTime(2021, 12, 5) },
            new Product { ProductID = 107, Name = "Blender", Price = 79.99m, Category = "Appliances", 
                StockQuantity = 60, Rating = 3.9, LaunchDate = new DateTime(2022, 9, 18) }
        };
    }
    
        public static List<Order> GetOrders()
    {
        return new List<Order>
        {
            new Order 
            { 
                OrderID = 1001, CustomerID = 1, OrderDate = new DateTime(2024, 1, 15), 
                TotalAmount = 1329.98m, Status = Status.Delivered,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 101, Quantity = 1, UnitPrice = 1299.99m },
                    new OrderItem { ProductID = 102, Quantity = 1, UnitPrice = 29.99m }
                }
            },
            new Order 
            { 
                OrderID = 1002, CustomerID = 2, OrderDate = new DateTime(2024, 1, 20), 
                TotalAmount = 209.98m, Status = Status.Shipped,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 104, Quantity = 1, UnitPrice = 129.99m },
                    new OrderItem { ProductID = 107, Quantity = 1, UnitPrice = 79.99m }
                }
            },
            new Order 
            { 
                OrderID = 1003, CustomerID = 3, OrderDate = new DateTime(2024, 2, 5), 
                TotalAmount = 889.98m, Status = Status.Delivered,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 105, Quantity = 1, UnitPrice = 799.99m },
                    new OrderItem { ProductID = 103, Quantity = 1, UnitPrice = 89.99m }
                }
            },
            new Order 
            { 
                OrderID = 1004, CustomerID = 4, OrderDate = new DateTime(2024, 2, 12), 
                TotalAmount = 39.99m, Status = Status.Pending,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 106, Quantity = 1, UnitPrice = 39.99m }
                }
            },
            new Order 
            { 
                OrderID = 1005, CustomerID = 1, OrderDate = new DateTime(2024, 2, 18), 
                TotalAmount = 159.98m, Status = Status.Delivered,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 104, Quantity = 1, UnitPrice = 129.99m },
                    new OrderItem { ProductID = 102, Quantity = 1, UnitPrice = 29.99m }
                }
            },
            new Order 
            { 
                OrderID = 1006, CustomerID = 5, OrderDate = new DateTime(2024, 3, 1), 
                TotalAmount = 119.98m, Status = Status.Cancelled,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductID = 106, Quantity = 2, UnitPrice = 39.99m },
                    new OrderItem { ProductID = 106, Quantity = 1, UnitPrice = 39.99m }
                }
            }
        };
    }
}