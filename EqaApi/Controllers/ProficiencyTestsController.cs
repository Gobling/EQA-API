using EqaApi.Models.Eqa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace EqaApi.Controllers
{
    public class ProficiencyTestsController : ApiController
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseAddress = "https://online-assessment-api-dev.eqa-solutions.co.uk";
        private readonly TokenProvider _tokenProvider;

        public ProficiencyTestsController()
        {
            _httpClient = new HttpClient() { BaseAddress = new Uri(_baseAddress) };
            _tokenProvider = TokenProvider.Instance;
        }

        public async Task<IEnumerable<string>> Get()
        {
            var token = await _tokenProvider.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var AssessmentRunController = new AssesmentRunsController();
            var profficiencyTestIds = await AssessmentRunController.Get();

            var details = new List<ProficiencyTestDetail>();
            foreach (var profficiencyTestId in profficiencyTestIds)
            {
                var res = await _httpClient.GetAsync($"api/proficiency-tests/{profficiencyTestId}");
                res.EnsureSuccessStatusCode();
                var detail = await res.Content.ReadAsAsync<ProficiencyTestDetail>();
                details.Add(detail);
            }

            return details.Select(detail => detail.Id);

        }
        public async Task<string> Get(string id)
        {
            var token = await _tokenProvider.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var res = await _httpClient.GetAsync($"api/proficiency-tests/{id}");
            res.EnsureSuccessStatusCode();
            var detail = await res.Content.ReadAsAsync<ProficiencyTestDetail>();

            return detail.Id;
        }
    }
}