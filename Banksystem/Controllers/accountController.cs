using Banksystem.DTO;
using Banksystem.Repo.Account;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Banksystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class accountController : ControllerBase
    {
        private readonly IRepoaccount _repo;
        public accountController(IRepoaccount repo)
        {
            _repo = repo;
        }

        [HttpPost("Add Account")]
        public IActionResult addaccount(acountdto dto)
        {
            try
            {
                _repo.AddAccount(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while adding the account: {ex.Message}");
            }
        }
    }
}
