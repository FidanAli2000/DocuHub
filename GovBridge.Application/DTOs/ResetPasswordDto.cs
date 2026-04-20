public class ResetPasswordDto
{
    public string Email { get; set; } // <-- Bu çatışmır, mütləq əlavə et!
    public string OtpCode { get; set; }
    public string NewPassword { get; set; }
}