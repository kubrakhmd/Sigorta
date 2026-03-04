

namespace SigortaSon.Domain.Entities
{
    public class AuditLog: BaseEntity
    {
        public string UserId { get; set; } // Əməliyyatı edən Admin
        public string Operation { get; set; } // Create, Update, Delete
        public string OldValues { get; set; } // JSON formatda
        public string NewValues { get; set; } // JSON formatda
        public string IpAddress { get; set; }
    }
}
