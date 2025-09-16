using FasMail.Helpers;
using FasMail.Models.Logs;
using FasMail.Models.Users;
using Microsoft.AspNetCore.Mvc;

namespace FasMail.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
    
            private readonly string __constr;
            private readonly IConfiguration _config;
            public IActionResult Index()
            {
                return View();
            }

            public UserController(IConfiguration config)
            {
                _config = config;
                __constr = _config.GetConnectionString("DefaultConnection");
            }


            [HttpPost("register")]
            public IActionResult Register([FromBody] Users registerData)
            {

                if (string.IsNullOrEmpty(registerData.Email) || string.IsNullOrEmpty(registerData.Password))
                {
                    return BadRequest(new { message = "Email dan password harus diisi" });
                }

                UsersContext context = new UsersContext(__constr);


             
     

                bool isRegistered = context.RegisterPerson(registerData);

                if (isRegistered)
                {
                    return Ok(new { message = "Registrasi berhasil" });
                }
                else
                {
                    return StatusCode(500, new { message = "Registrasi gagal" });
                }
            }



            //[HttpPost("login")]
            //public IActionResult Login([FromBody] Login loginData)
            //{
            //    AuthContext context = new AuthContext(__constr);
            //    Person person = context.GetPersonByEmail(loginData.email);

            //    if (person == null || person.password != loginData.password)
            //    {
            //        return Unauthorized(new { message = "Email atau password salah" });
            //    }

            //    JwtHelper jwtHelper = new JwtHelper(_config);
            //    var token = jwtHelper.GenerateToken(person);

            //    return Ok(new
            //    {
            //        token = token,
            //        person = new
            //        {
            //            id = person.id_person,
            //            name = person.nama,
            //            email = person.email
            //        }
            //    });
            //}

       
    }
}
