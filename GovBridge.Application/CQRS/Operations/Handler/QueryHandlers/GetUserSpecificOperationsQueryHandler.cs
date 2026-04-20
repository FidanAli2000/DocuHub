using Common.GlobalExceptionsResponses.Generics;
using GovBridge.Application.CQRS.Operations.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Repository.Common;
using System.Security.Claims;

namespace GovBridge.Application.CQRS.Operations.Handler.QueryHandlers;

/// <summary>
/// 🛡️ Vətəndaşın şəxsi müraciət reyestrini identifikasiya əsaslı idarə edən Handler.
/// </summary>
public class GetUserSpecificOperationsQueryHandler : IRequestHandler<GetUserSpecificOperationsQueryRequest, ResponseModel<List<GetUserSpecificOperationsQueryResponse>>>
{
    private readonly IUnitOfWork _uow;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetUserSpecificOperationsQueryHandler(IUnitOfWork uow, IHttpContextAccessor httpContextAccessor)
    {
        _uow = uow;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ResponseModel<List<GetUserSpecificOperationsQueryResponse>>> Handle(GetUserSpecificOperationsQueryRequest request, CancellationToken ct)
    {
        // 🆔 Təhlükəsizlik: Token-dən UserId çəkilir
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return ResponseModel<List<GetUserSpecificOperationsQueryResponse>>.Failure("Sistem tərəfindən identifikasiya rədd edildi. Yenidən giriş edin.");
        }

        // 🔍 Advanced Filtering: Sorğunu Queryable olaraq hazırlayırıq
        var query = _uow.OperationRepository.GetAll().AsQueryable();

        var operations = await query
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new GetUserSpecificOperationsQueryResponse
            {
                Id = x.Id,
                Title = x.Title,
                Status = x.Status,
                CreatedAt = x.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                ReferenceNumber = $"GB-{x.CreatedAt.Year}-{(1000 + x.Id)}",
                Description = $"{x.Title} xidməti üzrə dövlət reyestrinə daxil edilmiş rəsmi müraciət.",
                IsUrgent = x.Status == "TƏCİLİ"
            })
            .ToListAsync(ct);

        // ✅ Professional Response qaytarırıq
        return ResponseModel<List<GetUserSpecificOperationsQueryResponse>>.Success(operations);
    }
}
