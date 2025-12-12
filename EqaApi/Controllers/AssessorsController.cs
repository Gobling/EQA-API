using EqaApi.Controllers.Helpers;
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
        public AssessorsController()
        {
            _httpClient = new HttpClient(new EqaTokenHandler()) { BaseAddress = new Uri(_baseAddress) };
        }

        public async Task<IEnumerable<string>> Get()
        {

            HttpResponseMessage response = await _httpClient.GetAsync("/api/assessors");
            response.EnsureSuccessStatusCode();

            var Assessors = await response.Content.ReadAsAsync<IEnumerable<Assessor>>();

            return Assessors.Select(assessor => assessor.Id);


        }
    }
}