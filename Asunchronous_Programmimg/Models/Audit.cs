namespace Asunchronous_Programmimg.Models
{
    public class TransactionLog
    {
        public string TransactionId { get; set; }
        public string EntityType { get; set; } // "Payment", "Loan", etc
        public int? EntityId { get; set; }     // ID of the entity
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
        public string PerformedBy { get; set; }
    }

    public class AuditReportDto
    {
        public string ReportId { get; set; }
        public DateTime GeneratedOn { get; set; }
        public List<TransactionLog> Logs { get; set; }
    }
}
