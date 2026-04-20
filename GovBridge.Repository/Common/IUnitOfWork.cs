using Repository.Repositories;

namespace Repository.Common;

public interface IUnitOfWork
{
    IUserRepository UserRepository { get; }

    // 🔥 Patron, müraciətləri idarə etmək üçün bu şərtdir:
    IOperationRepository OperationRepository { get; }

    IApplicationRepository ApplicationRepository { get; }
    IDocumentTypeRepository DocumentTypeRepository { get; }
    IAppFileRepository AppFileRepository { get; }
    IServiceRepository ServiceRepository { get; }
    ISentEmailRepository SentEmailRepository { get; }

    Task SaveChangesAsync();
}