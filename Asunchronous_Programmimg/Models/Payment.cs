namespace Asunchronous_Programmimg.Models
{
    
        public class Payment
        {
            public string PaymentId { get; set; }
            public int AccountId { get; set; }
            public Account Account { get; set; }
            public decimal Amount { get; set; }
            public string PaymentMethod { get; set; } // "UPI", "CARD"
            public DateTime Timestamp { get; set; }
        }

        public class PaymentResponse
        {
            public bool Success { get; set; }
            public string GatewayReferenceId { get; set; }
            public string StatusMessage { get; set; }
        }
}
