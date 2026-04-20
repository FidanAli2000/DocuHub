using GovBridge.Application.CQRS.Applications.Query.Response;
using Common.GlobalExceptionsResponses.Generics; // Pagination burada olmalıdır
using MediatR;

namespace GovBridge.Application.CQRS.Applications.Query.Request;

// 🎯 Diqqət: ResponseModel içində Pagination qaytarmalıyıq ki, Controller-dəki Ok(response) düzgün işləsin
public class GetAllApplicationQueryRequest : IRequest<ResponseModel<Pagination<GetAllApplicationQueryResponse>>>
{
    public int Limit { get; set; } = 15; // Bir səhifədə neçə məlumat olsun
    public int Page { get; set; } = 1;   // Hansı səhifədəyik
}