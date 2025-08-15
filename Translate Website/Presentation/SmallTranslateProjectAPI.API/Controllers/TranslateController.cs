using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.Extensibility;
using SmallTranslateProjectApi.Application.DtoforUI;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository;
using SmallTranslateProjectApi.Application.Repositories.TranslateRepository1;
using SmallTranslateProjectApi.Domain.Entities;

namespace SmallTranslateProjectAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TranslateController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWriteTranslateRepository writeTranslate;
        private readonly ITranslatereadrepository readTranslate;
        public TranslateController(IMapper mapper,IWriteTranslateRepository writeTranslate,ITranslatereadrepository readtranslate)
        { 
            this.mapper = mapper;
            this.writeTranslate = writeTranslate;
            this.readTranslate = readtranslate;
             
        }
        [HttpGet]
        public IActionResult GetTranslate() 
        {
            var value =  readTranslate.GetAll();
            
             
            return Ok (value);
        
        
        }
        [HttpPost]
        public async Task<IActionResult> PostTranslate(Translate translate) 
        {  
           
            writeTranslate.AddAsync(translate);
            

            return Ok("Translate data was added");
        }
    }
}
