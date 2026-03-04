
namespace SigortaSon.Domain.Entities
{
    public class Commission:BaseEntity
    {
        public double Rate { get; set; } // Faiz (məs: 15.0)
        public decimal CalculatedAmount { get; set; }
        public bool IsApproved { get; set; } // Admin təsdiqi

        // Relation with Policy
        public Guid InsurancePolicyId { get; set; }
        public InsurancePolicy InsurancePolicy { get; set; }
    }
}
