namespace ProductManagmentSystem.Models
{
    public class Customer : User
    {
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public decimal Balance { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
