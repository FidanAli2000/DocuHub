public class LoginUserCommandResponse
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public int UserType { get; set; } // <--- BU ŞƏRTDİR! ✅
    public string Name { get; set; }
}