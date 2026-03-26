using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentAPI.Models;
using PaymentAPI.Repositories.Interface;

namespace PaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentDetail _paymentService;
        public PaymentController(IPaymentDetail paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPaymentDetails()
        {
            var paymentDetails = await _paymentService.GetPaymentDetails();
            if (paymentDetails == null)
            {
                return NotFound("No payment details found.");
            }
            return Ok(paymentDetails);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentDetailById(int id)
        {
            var paymentDetail = await _paymentService.GetPaymentDetailById(id);
            if (paymentDetail == null)
            {
                return NotFound($"Payment detail with ID {id} not found.");
            }
            return Ok(paymentDetail);
        }

        [HttpPost]
        public async Task<IActionResult> AddPaymentDetail([FromBody] PaymentDetail paymentDetail)
        {
            var createdPaymentDetail = await _paymentService.AddPaymentDetail(paymentDetail);
            if(createdPaymentDetail == null)
            {
                return BadRequest("Failed to create payment detail.");
            }
           // return CreatedAtAction(nameof(GetPaymentDetailById), new { id = createdPaymentDetail.PaymentId }, createdPaymentDetail);
           return Ok(await _paymentService.GetPaymentDetails()); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaymentDetail(int id, [FromBody] PaymentDetail paymentDetail)
        {
            var updatedPaymentDetail = await _paymentService.UpdatePaymentDetail(id, paymentDetail);
            if (updatedPaymentDetail == null)
            {
                return NotFound($"Payment detail with ID {id} not found.");
            }
            //return Ok(updatedPaymentDetail);
            return Ok(await _paymentService.GetPaymentDetails());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaymentDetail(int id)
        {
            var isDeleted = await _paymentService.DeletePaymentDetail(id);
            if (!isDeleted)
            {
                return NotFound($"Payment detail with ID {id} not found.");
            }
            //return NoContent();
            return Ok(await _paymentService.GetPaymentDetails());
        }
    }
}
