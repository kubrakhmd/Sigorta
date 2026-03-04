

namespace SigortaSon.Domain.Entities
{
   public class SystemParametr:BaseNameableEntity
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
    }
}
