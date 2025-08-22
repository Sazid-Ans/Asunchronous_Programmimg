namespace Asunchronous_Programmimg.Models
{
    public class Loan
    {
        public string LoanId { get; set; }
        public decimal PrincipalAmount { get; set; }
        public double InterestRate { get; set; }
        public int TenureMonths { get; set; }
        public bool LoanStatus { get; set; } // Approved or Rejected
        public string LoanType { get; set; } // "PERSONAL", "HOME", "AUTO"
        public Account Account { get; set; }
    }

    public class LoanEligibilityResponse
    {
        public bool Eligible { get; set; }
        public decimal MaxEligibleAmount { get; set; }
        public string Remarks { get; set; }
    }
}
