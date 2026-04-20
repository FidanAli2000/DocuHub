using Microsoft.AspNetCore.Http;
using System.Collections.Concurrent;

namespace A.StoreApp.Infrastructure.Middlewares
{
    public class RateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly int _requestLimit = 10; // Məsələn: 10 saniyədə maksimum 10 sorğu
        private readonly TimeSpan _timeWindow = TimeSpan.FromSeconds(10);
        private readonly ConcurrentDictionary<string, List<DateTime>> _requestTimes = new();

        public RateLimitMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // İstifadəçinin IP ünvanını alırıq
            var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var now = DateTime.UtcNow;

            var requestLog = _requestTimes.GetOrAdd(clientId, new List<DateTime>());

            lock (requestLog)
            {
                // Vaxtı keçmiş (köhnə) sorğuları siyahıdan silirik
                requestLog.RemoveAll(timestamp => timestamp <= now - _timeWindow);

                if (requestLog.Count >= _requestLimit)
                {
                    // Limiti aşdısa, "Dayan!" deyirik
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers["Retry-After"] = _timeWindow.TotalSeconds.ToString();
                    return;
                }

                requestLog.Add(now);
            }

            await _next(context);
        }
    }
}