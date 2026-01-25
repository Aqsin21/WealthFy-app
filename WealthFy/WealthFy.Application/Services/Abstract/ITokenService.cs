using WealthFy.Domain.Entities;
namespace WealthFy.Application.Services.Abstract
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
