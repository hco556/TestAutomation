namespace ApiServices.DTOs.Petstore
{
    public class Pet
    {
        public long Id { get; set; }
        public Category? Category { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> PhotoUrls { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
        public string Status { get; set; } = "available";
    }
    public class Category
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class Tag
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    public class Order
    {
        public long Id { get; set; }
        public long PetId { get; set; }
        public int Quantity { get; set; }
        public DateTime ShipDate { get; set; }
        public string Status { get; set; } = "placed";
        public bool Complete { get; set; }
    }
    public class User
    {
        public long Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int UserStatus { get; set; }
    }
    public class ApiResponse
    {
        public int Code { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
    public enum PetStatus
    {
        available,
        pending,
        sold
    }
    public enum OrderStatus
    {
        Placed,
        Approved,
        Delivered
    }
}
