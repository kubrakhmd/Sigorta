
namespace SigortaSon.Domain.Entities
{
    public class InsurancePolicy:BaseEntity
    {
    public string PolicyNumber { get; set; }
    public decimal PremiumAmount { get; set; } // Sığorta haqqı
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // (İşçi)
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; }

    // Commission
    public Commission Commission { get; set; }
}
}
