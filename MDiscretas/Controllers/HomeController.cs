using MDiscretas.Models.DTOs;
using MDiscretas.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MDiscretas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        public HomeController(EjerciciosService ejerciciosService)
        {
            EjerciciosService = ejerciciosService;
        }

        public EjerciciosService EjerciciosService { get; }


        [HttpGet("aleatorio")]
        public IActionResult ProblemasAleatorios()
        {
            var p = EjerciciosService.GetRandom();

            return Ok(p);
        }

        [HttpPost("revisar")]
        public IActionResult RevisarProblemas(RevisarDTO dto)
        {
            return Ok();
        }
    }
}
