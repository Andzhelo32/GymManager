using GymManager.Services.Interfaces;
using GymManager.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GymManager.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionsController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        // POST api/subscriptions/{memberId}/activate
        [HttpPost("{memberId}/activate")]
        public async Task<IActionResult> ActivateSubscription(Guid memberId, [FromBody] ActivateSubscriptionRequest request)
        {
            try
            {   
                await _subscriptionService.ActivateSubscriptionAsync(memberId, request.PlanType);

                return Ok(new { Message = "Subscription activated successfully!" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
