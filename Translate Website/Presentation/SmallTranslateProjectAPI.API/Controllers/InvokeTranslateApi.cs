using Google.Cloud.Translation.V2;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SmallTranslateProjectApi.Domain.Entities;
using System.Text;

namespace SmallTranslateProjectAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvokeTranslateApi : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public InvokeTranslateApi()
        {
            _httpClient = new HttpClient();

        }
        [HttpPost]
        public async Task<IActionResult> InvokeexternalAPI([FromBody] TranslateRequest translateRequest) 
        {
            var apiUrl = "http://localhost:5000/translate";
            var jsonbody = JsonConvert.SerializeObject(new
            {
                q = translateRequest.Text,
                source = translateRequest.Source,
                target = translateRequest.Target,
                format ="text"
            });
            var content = new StringContent(jsonbody,Encoding.UTF8,"application/json");
            var response = await _httpClient.PostAsync(apiUrl, content);
            if (!response.IsSuccessStatusCode) 
            {
                return StatusCode((int) response.StatusCode,"TranslateAPI error");
            }
            var jsonresult= await response.Content.ReadAsStringAsync();
            dynamic result =JsonConvert.DeserializeObject<dynamic>(jsonresult);
            return Ok(new {translatedtext =result.translatedText.ToString()});
        }
    }
}
