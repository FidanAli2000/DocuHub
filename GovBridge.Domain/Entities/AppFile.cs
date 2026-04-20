using Domain.BaseEntities;

namespace GovBridge.Domain.Entities;

public class AppFile : BaseEntity
{
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string Extension { get; set; }
}