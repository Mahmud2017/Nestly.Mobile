using Nestly.Mobile.Utils;
using System.Net.Http.Headers;

namespace Nestly.Mobile.Services
{
    public class JwtAuthHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await TokenStore.GetAsync();
            if (!string.IsNullOrWhiteSpace(token) && !TokenStore.IsExpired(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
