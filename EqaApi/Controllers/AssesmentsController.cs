using EqaApi.Controllers.Helpers;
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
    public class AssesmentsController : ApiController
    {

        private readonly HttpClient _httpClient;
        private readonly string _baseAddress = "https://online-assessment-api-dev.eqa-solutions.co.uk";
        public AssesmentsController()
        {
            _httpClient = new HttpClient(new EqaTokenHandler()) { BaseAddress = new Uri(_baseAddress) };
        }
        public async Task<string> Get()
        {

            var proficiencyTestsContoller = new ProficiencyTestsController();
            var assessmentIds = await proficiencyTestsContoller.Get();

            var details = new List<AssessmentDetail>();
            foreach (var assesmentId in assessmentIds)
            {
                var res = await _httpClient.GetAsync($"api/assessments/{assesmentId}");
                res.EnsureSuccessStatusCode();
                var detail = await res.Content.ReadAsAsync<AssessmentDetail>();
                details.Add(detail);
            }
            var resString = "";
            foreach (var detail in details)
            {
                string comments = string.Join(",",detail.References.Comments.Select(comment => comment.Comment));
                resString += $"Assessment ID: {detail.Id}, Task Code: {detail.TaskCode}, Is Neqas Task: {detail.IsNeqasTask}, Antigen ID: {detail.AntigenId}, Date Created: {detail.DateCreated}, Comments: {comments}\n";
                Console.WriteLine($"Assessment ID: {detail.Id}, Task Code: {detail.TaskCode}, Is Neqas Task: {detail.IsNeqasTask}, Antigen ID: {detail.AntigenId}, Date Created: {detail.DateCreated}, Comments: {comments}");
            }

            return resString;


        }
    }
}