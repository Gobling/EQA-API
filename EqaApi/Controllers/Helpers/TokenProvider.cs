using EqaApi.Models.Eqa;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace EqaApi.Controllers
{
    public class TokenProvider
    {

        private static readonly Lazy<TokenProvider> lazy =
        new Lazy<TokenProvider>(() => new TokenProvider());
        public static TokenProvider Instance => lazy.Value;

        private readonly HttpClient _httpClient;

        private TokenResponse _tokenResponse = null;

        private string _clientId = "F722472A-3E2C-415A-8A16-745FEBBE0382";

        private string _apiKey = "sMnFaIe4oXqR/nfnxjqdq5eTrvPkte071P54tmfcTXc=";

        private TokenProvider()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://online-assessment-api-dev.eqa-solutions.co.uk/")
            };

        }


        public async Task<string> GetTokenAsync()
        {
            if (_tokenResponse != null && DateTimeOffset.FromUnixTimeSeconds(_tokenResponse.GetPayload().exp) > DateTimeOffset.UtcNow)
            {
                return _tokenResponse.JwtToken;
            }
            else
            {
                var response = await _httpClient.GetAsync($"api/auth/token?clientId={_clientId}&apiKey={_apiKey}");
                response.EnsureSuccessStatusCode();
                _tokenResponse = await response.Content.ReadAsAsync<TokenResponse>();
                return _tokenResponse.JwtToken;
            }

        }
    }
}