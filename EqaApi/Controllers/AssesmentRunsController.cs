using EqaApi.Controllers.Helpers;
using EqaApi.Models;
using EqaApi.Models.Eqa;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace EqaApi.Controllers
{
    public class AssesmentRunsController : ApiController
    {

        private readonly HttpClient _httpClient;
        private readonly string _baseAddress = "https://online-assessment-api-dev.eqa-solutions.co.uk";
        public AssesmentRunsController()
        {
            _httpClient = new HttpClient(new EqaTokenHandler()) { BaseAddress = new Uri(_baseAddress) };
        }

        public async Task<IEnumerable<string>> Get()
        {

            HttpResponseMessage response = await _httpClient.GetAsync("/api/assessment-runs/latest");
            response.EnsureSuccessStatusCode();

            var AssesmentRunDetails = await response.Content.ReadAsAsync<AssessmentRunDetail>();
            return AssesmentRunDetails.References.ProficiencyTests.Select(test => test.Id);


        }

        public string Get(int id)
        {
            return "value";
        }

        public void Post([FromBody] string value)
        {
        }

        public void Put(int id, [FromBody] string value)
        {
        }

        public void Delete(int id)
        {
        }
    }
}
