namespace Common.GlobalExceptionsResponses.Generics;

public class ResponseModel<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public bool IsSuccess { get; set; }

    // 1. Boş konstruktor (Deserialization üçün vacibdir)
    public ResponseModel()
    {
    }

    // 2. Uğurlu hal üçün konstruktor (Müəllimin yazdığı - Toxunmadıq)
    public ResponseModel(T data)
    {
        Data = data;
        IsSuccess = true;
    }

    // 3. 🛡️ Xəta halı üçün YENİ konstruktor (Mənim əlavəm)
    // Bu konstruktor sayəsində sistem "throw" etmədən xətanı qaytara biləcək
    public ResponseModel(string message, bool isSuccess)
    {
        Message = message;
        IsSuccess = isSuccess;
    }

    // 4. ✨ Köməkçi Statik Metodlar (Handler-də işini asanlaşdıracaq)
    public static ResponseModel<T> Success(T data) => new(data);
    public static ResponseModel<T> Failure(string message) => new(message, false);
}