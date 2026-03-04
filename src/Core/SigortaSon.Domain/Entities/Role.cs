using Microsoft.AspNetCore.Identity;


namespace SigortaSon.Domain.Entities
{
    public class Role:IdentityRole<string>
    {
        public string? Description { get; set; }
    }
}
