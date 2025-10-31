using Banksystem.DTO;
using Banksystem.Repo.Account;
using Banksystem.Repo.branch;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Banksystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class branchsController : ControllerBase
    {
        private readonly IRepobranch _repo;
        public branchsController(IRepobranch repoaccount)
        {
            _repo = repoaccount;
        }

        [HttpPost("Add Branch")]
        public IActionResult addbranch(branchdto dto)
        {
            try
            {
                _repo.AddBranch(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while adding the branch: {ex.Message}");
            }
        }

        [HttpGet("Get All Branches")]
        public IActionResult getallbranch()
        {
            try
            {
                var res = _repo.getall();
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while retrieving branches: {ex.Message}");
            }
        }

        [HttpPut("Update Branch/{id}"), ActionName("update")]
        public IActionResult update(int id, branchdto dto)
        {

            try
            {
                var res = _repo.updatebranch(id, dto);
                if (!res)
                {
                    return NotFound($"Branch with ID {id} not found.");
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while updating the branch: {ex.Message}");
            }


        }
        [HttpDelete("Delete Branch/{id}"), ActionName("deletebyid")]
        public IActionResult deletebyid(int id)
        {
           var res= _repo.deletebyid(id);
            if (!res)
            {
                return NotFound($"Branch with ID {id} not found.");
            }
            return Ok(res);

        }
    }
}
