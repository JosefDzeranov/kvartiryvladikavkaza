using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KVK.Api.Contracts;
using KVK.Api.Data;
using KVK.Api.Domain.Entities;

namespace KVK.Api.Controllers;

[ApiController]
[Route("api/integrations")]
public class IntegrationsController(AppDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpPost("instagram/webhook")]
    [AllowAnonymous]
    public async Task<ActionResult> InstagramWebhook([FromBody] InstagramLeadRequest request)
    {
        var configuredSecret = configuration["Integrations:InstagramWebhookSecret"];
        if (!string.IsNullOrWhiteSpace(configuredSecret))
        {
            var provided = Request.Headers["X-Webhook-Secret"].ToString();
            if (!string.Equals(configuredSecret, provided, StringComparison.Ordinal))
            {
                return Unauthorized();
            }
        }

        var lead = new Lead
        {
            Source = request.Source,
            ContactName = request.ContactName,
            Phone = request.Phone,
            InstagramUsername = request.InstagramUsername,
            Message = request.Message,
            Status = "new"
        };

        db.Leads.Add(lead);
        await db.SaveChangesAsync();

        return Accepted(new { lead.Id });
    }
}
