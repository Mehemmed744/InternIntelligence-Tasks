using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SmallTranslateProjectApi.Application.Repositories.UserRepository;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectApi.Persistance.Concretes.UserRepository;
using SmallTranslateProjectAPI.API.DtoforUI;
using System.Xml.Serialization;

namespace SmallTranslateProjectAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
       private readonly IUserReadRepository userReadRepository;
       private readonly IWriteUserRepository writeUserRepository;
        private readonly IMapper _mapper;
        public UsersController(IUserReadRepository userReadRepository,IWriteUserRepository writeUserRepository,IMapper mapper)
        {
            this.userReadRepository = userReadRepository;
            this.writeUserRepository = writeUserRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult>  GetAllUser()
        {


           var value = userReadRepository.GetAll();

            return Ok(value);

        }
        [HttpGet("GetByID")]
        public async Task<IActionResult> GetbyidUser(Guid id) 
        {

            var value = await userReadRepository.GetByIdAsync(id);


            return Ok(value);
        
        }
        [HttpPost]
        public IActionResult AddUser(UserDto userDto) 
        {
           var value = _mapper.Map<User>(userDto);

            writeUserRepository.AddAsync(value);
            return Ok("Client added to databae");
           
        }
        //Take from DTO and add data
        [HttpGet("Getbycondition")]
        public IActionResult GetUser(UserDto user) 
        {
            
            var value = userReadRepository.GetSingleAsync(x => x.Name == user.Name && x.Password == user.Password&& x.Email==user.Email);

            return Ok(_mapper.Map<User>(value));

        }

    }
}
