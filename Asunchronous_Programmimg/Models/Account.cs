namespace Asunchronous_Programmimg.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; } // "SAVINGS", "CURRENT"
        public string status { get; set; } // "ACTIVE", "INACTIVE"
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public List<Loan> Loans { get; set; }
    }
}
