using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Svix;
using Svix.Exceptions;

namespace SuperPlanify.Api.Controllers;

[ApiController]
[Route("api/webhooks/clerk")]
public class ClerkWebhooksController(
    Webhook webhook,
    ILogger<ClerkWebhooksController> logger)
    : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [RequestSizeLimit(1_048_576)]
    public async Task<IActionResult> Receive(
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(
            Request.Body,
            new UTF8Encoding(false, true),
            detectEncodingFromByteOrderMarks: false);

        string payload;

        try
        {
            payload = await reader.ReadToEndAsync(cancellationToken);
        }
        catch (DecoderFallbackException)
        {
            return BadRequest();
        }

        var headers = new WebHeaderCollection
        {
            ["svix-id"] =
                Request.Headers["svix-id"].ToString(),

            ["svix-timestamp"] =
                Request.Headers["svix-timestamp"].ToString(),

            ["svix-signature"] =
                Request.Headers["svix-signature"].ToString()
        };

        try
        {
            webhook.Verify(payload, headers);
        }
        catch (WebhookVerificationException)
        {
            logger.LogWarning(
                "Clerk webhook verification failed.");

            return BadRequest();
        }

        try
        {
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("type", out var type) ||
                type.ValueKind != JsonValueKind.String)
            {
                return BadRequest();
            }

            logger.LogInformation(
                "Received verified Clerk webhook: {EventType}",
                type.GetString());

            // Temporary: no business processing yet.

            return Ok();
        }
        catch (JsonException)
        {
            return BadRequest();
        }
    }
}