namespace LinqToObjects.objects;

public class Customer
{
    public int CustomerID { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public DateTime RegistrationDate { get; set; }
    public bool IsPremium { get; set; }

    public override string ToString()
    {
        return $"Id: {CustomerID}, Name: {Name}, Email: {Email}";
    }
}