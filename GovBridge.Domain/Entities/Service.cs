using Domain.BaseEntities;

namespace Domain.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; } // Xidmət rüsumu
    public int DocumentTypeId { get; set; } // Hansı sənəd növünə aiddir
}