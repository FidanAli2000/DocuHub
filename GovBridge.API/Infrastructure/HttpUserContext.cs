using GovBridge.Application.Security;
using System.Security.Claims;

namespace A.StoreApp.Infrastructure;

public class HttpUserContext : IUserContext
{
    private readonly int? _userId;

    public HttpUserContext(IHttpContextAccessor httpContextAccessor)
    {
        // Token içindəki NameIdentifier (User Id) claim-ni tapırıq
        var id = httpContextAccessor.HttpContext?.User?.Claims?
            .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

        bool isOkay = int.TryParse(id, out var parsedInt);
        _userId = isOkay ? parsedInt : null;
    }

    public int? UserId => _userId;

    public int MustGetUserId()
    {
        if (_userId is null)
        {
            // Əgər vətəndaş login olmayıbsa, xəta atırıq
            throw new Exception("İstifadəçi daxil olmayıb!");
        }

        return _userId.Value;
    }
}