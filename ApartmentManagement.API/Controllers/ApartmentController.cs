using ApartmentManagement.Business.DTOs;
using ApartmentManagement.Business.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace ApartmentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApartmentController : ControllerBase
    {
        private readonly IApartmentService _service;

        public ApartmentController(IApartmentService service)
        {
            _service = service;
        }


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAll();

            return Ok(result);
        }

        [HttpPost("Save")]
        public async Task<IActionResult> Save(ApartmentInfoDTO ap)
        {
            var result = await _service.Save(ap);

            return Ok(result);
        }
    }
}
