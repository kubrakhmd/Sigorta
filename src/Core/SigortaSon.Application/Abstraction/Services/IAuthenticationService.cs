
using SigortaSon.Application.DTOs.AppUsers;
using SigortaSon.Application.DTOs.Tokens;
using Vendo.Application.DTOs.AppUsers;

namespace SigortaSon.Application.Abstractions.Services
{
    public interface IAuthenticationService
    {
        Task RegisterAsync(RegisterDto userDto);
        Task<TokenHandleDto> LoginAsync(LoginDto userDto);
        Task<TokenHandleDto> LoginByRefreshToken(string refresh);
    }
}
