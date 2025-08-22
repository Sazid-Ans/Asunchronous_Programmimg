namespace Asunchronous_Programmimg.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string Recipient { get; set; } // Email or Phone
        public string Message { get; set; }
        public string Channel { get; set; } // "Email", "SMS"
        public int AccountId { get; set; } // Foreign key to Account
        public Account Account { get; set; } // Associated account for context
    }

    public class NotificationResponse
    {
        public bool Sent { get; set; }
        public string Channel { get; set; }
        public string ResponseMessage { get; set; }
    }
}
