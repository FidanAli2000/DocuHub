using System.Net;
using Microsoft.AspNetCore.Http;

namespace A.StoreApp.Infrastructure.Middlewares
{
    public class CorsMiddleware
    {
        private readonly RequestDelegate _next;

        public CorsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // 1. Hansı saytlardan gələn sorğulara icazə verilsin? (* hər kəsə deməkdir)
            context.Response.Headers.Add("Access-Control-Allow-Origin", "*");

            // 2. Hansı başlıqlara (Headers) icazə verilsin? (Authorization mütləqdir!)
            context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type, X-CSRF-Token, X-Requested-With, Accept, Accept-Version, Accept-Encoding, Content-Length, Content-MD5, Date, X-Api-Version, X-File-Name, Authorization");

            // 3. Hansı metodlara icazə verilsin?
            context.Response.Headers.Add("Access-Control-Allow-Methods", "POST, GET, PUT, PATCH, DELETE, OPTIONS");

            // 4. Brauzerin göndərdiyi ilkin "yoxlama" (OPTIONS) sorğusunu dərhal cavablandırırıq
            if (context.Request.Method == "OPTIONS")
            {
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                await context.Response.WriteAsync(string.Empty);
                return;
            }

            await _next(context);
        }
    }
}