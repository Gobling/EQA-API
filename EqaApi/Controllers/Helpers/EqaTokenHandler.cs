using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace EqaApi.Controllers.Helpers
{
    public class EqaTokenHandler : DelegatingHandler
    {
        private readonly TokenProvider _tokenProvider;

        public EqaTokenHandler()
            : base(new HttpClientHandler())
        {
            _tokenProvider = TokenProvider.Instance;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = await _tokenProvider.GetTokenAsync();
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }

}