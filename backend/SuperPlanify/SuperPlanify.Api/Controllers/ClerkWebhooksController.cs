using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SuperPlanify.Api.Integrations.Clerk;
using Svix;
using Svix.Exceptions;

namespace SuperPlanify.Api.Controllers;

[ApiController]
[Route("api/webhooks/clerk")]
public class ClerkWebhooksController(
    Webhook webhook,
    ClerkUserSyncService userSyncService,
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

            switch (type.GetString())
            {
                case "user.created":
                case "user.updated":
                {
                    if (!root.TryGetProperty("data", out var data) ||
                        data.ValueKind != JsonValueKind.Object)
                    {
                        return BadRequest();
                    }

                    var clerkUser = data.Deserialize<ClerkUserData>();

                    if (clerkUser is null)
                    {
                        return BadRequest();
                    }

                    var success = type.GetString() == "user.created"
                        ? await userSyncService.CreateAsync(
                            clerkUser, cancellationToken)
                        : await userSyncService.UpdateAsync(
                            clerkUser, cancellationToken);
                    
                    if (!success)
                    {
                        logger.LogWarning("Invalid or incomplete Clerk user data.");

                        return UnprocessableEntity();
                    }

                    break;
                }
                case "user.deleted":
                    // Not implemented yet
                    return StatusCode(503);
            }

            return Ok();
        }
        catch (JsonException)
        {
            return BadRequest();
        }
    }
}