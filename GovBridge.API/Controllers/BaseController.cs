using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace GovBridge.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseController : ControllerBase
{
    private ISender? _sender;

    // Bax bu sətri 9-cu sətirdən sonra əlavə edirik:
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetService<ISender>()!;
}