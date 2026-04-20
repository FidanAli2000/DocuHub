namespace Common.Exceptions;

public class BadRequestException : Exception
{
    // Mesajsız işləyə bilməsi üçün (Default mesajla)
    public BadRequestException() : base("Xətalı sorğu göndərildi.")
    {
    }

    // Mesajla işləyə bilməsi üçün
    public BadRequestException(string message) : base(message)
    {
    }
}