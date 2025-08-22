namespace Asunchronous_Programmimg.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string KycStatus { get; set; } // "Pending", "Verified", "Rejected"
        public List<Account> Accounts { get; set; }
    }
}
