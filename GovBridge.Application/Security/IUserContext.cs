namespace GovBridge.Application.Security;

public interface IUserContext
{
    // İstifadəçinin ID-si (əgər daxil olmayıbsa null ola bilər)
    int? UserId { get; }

    // İstifadəçinin ID-sini məcburi şəkildə almaq üçün (əgər yoxdursa xəta atacaq)
    int MustGetUserId();
}