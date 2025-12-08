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
    public class AssessorsController : ApiController
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseAddress = "https://online-assessment-api-dev.eqa-solutions.co.uk";
        private readonly TokenProvider _tokenProvider;

        public AssessorsController()
        {
            _httpClient = new HttpClient() { BaseAddress = new Uri(_baseAddress) };
            _tokenProvider = TokenProvider.Instance;
        }

        public async Task<IEnumerable<string>> Get()
        {
            var token = await _tokenProvider.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            HttpResponseMessage response = await _httpClient.GetAsync("/api/assessors");
            response.EnsureSuccessStatusCode();

            var Assessors = await response.Content.ReadAsAsync<IEnumerable<Assessor>>();

            return Assessors.Select(assessor => assessor.Id);


        }
    }
}