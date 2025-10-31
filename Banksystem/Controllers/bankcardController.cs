using Banksystem.DTO;
using Banksystem.Repo.bankcard;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Banksystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class bankcardController : ControllerBase
    {
        private readonly IRepobankcard _repobankcard;
        public bankcardController(IRepobankcard repobankcard)
        {
            _repobankcard = repobankcard;
        }

        [HttpPut("Update Bankcard/{id}/{oldid}/{newid}"), ActionName("update")]
        public IActionResult update(int id, int oldid, int newid, banckcarddto dto)
        {
            try
            {
                 _repobankcard.updatebankcard(id, oldid, newid, dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while updating the bankcard: {ex.Message}");
            }
        }



        [HttpPut("Update Bankcard22/{id}/{oldid}/{newid}"), ActionName("update")]
        public IActionResult updat2e(int id, int oldid, int newid, banckcarddto dto)
        {
            try
            {
                _repobankcard.updatebankcard2(id, oldid, newid, dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred while updating the bankcard: {ex.Message}");
            }
        }

        [HttpPost("Add Bankcard")]
        public IActionResult Addbankcrad(banckcarddto dto)
        {
            try
            {
                _repobankcard.AddBankcard(dto);
                return Ok();
            }
            catch(Exception ex)
            {
                return BadRequest($"An error occurred while adding the bankcard: {ex.Message}");
            }

        }
    }
}
