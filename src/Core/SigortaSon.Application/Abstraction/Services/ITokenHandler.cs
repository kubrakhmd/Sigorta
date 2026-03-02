using SigortaSon.Application.DTOs.Tokens;
using SigortaSon.Domain.Entities;
using System.Security.Claims;
namespace SigortaSon.Application.Abstraction.Services
{
    public interface ITokenHandler
    {
        TokenHandleDto CreateToken(AppUser user, IEnumerable<Claim> claims, int minutes);
        string CreateRefreshToken();
    }
}
