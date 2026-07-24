namespace MiniBank_Portal.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int BranchId { get; set; }
    }
}
