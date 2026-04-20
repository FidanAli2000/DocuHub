namespace Domain.Entities;

public class ApplicationDetail
{
    public int Id { get; set; }
    public int ServiceId { get; set; } // Müəllimdə ProductId idi
    public int Quantity { get; set; }  // Say (məsələn, neçə nüsxə sənəd)
    public int ApplicationId { get; set; } // Müəllimdə InvoiceId idi

    // Əlaqələr (Mütləq deyil, amma olsa yaxşıdır)
    public virtual Application Application { get; set; }
    public virtual Service Service { get; set; }
}