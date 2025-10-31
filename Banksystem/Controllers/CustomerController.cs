using Banksystem.DTO;
using Banksystem.Repo.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Banksystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IRepo _repo;
        public CustomerController(IRepo repo)
        {
            _repo = repo;
        }

        [HttpPost("AddCustomer only")]   
        public  IActionResult Addcustoneronly(customerdto dto)
        {
            _repo.AddCustomer(dto);
            return Ok();
        }

        [HttpPost("Add Customer woth all")]
        public IActionResult Addcustomerwithall(customerdto2 dto)
        {
            _repo.Addcutomerwothall(dto);
            return Ok();
        }

        [HttpGet("get all")]
        public IActionResult Getall(int id)
        {
            var result = _repo.getbyid(id);
            if (result == null || !result.Any())
            {
                return NotFound("No customers found with the provided ID.");
            }
            return Ok(result);
        }




    }
}
