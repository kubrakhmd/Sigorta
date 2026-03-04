

namespace SigortaSon.Domain.Entities
{
    public class NotificationRule:BaseNameableEntity
    {
        public string MessageTemplate { get; set; }
        public bool IsActive { get; set; }
    }
}
