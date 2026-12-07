## Clerk webhooks — Local development

### Initial setup

Install the Clerk CLI:

```powershell
npm install -g clerk
```

Generate a Clerk relay token:

```powershell
$clerkRelayToken = clerk webhooks token
```

Store this token securely outside the repository and reuse it across development sessions to keep the same relay URL.

Start the webhook listener:

```powershell
clerk webhooks listen --token $clerkRelayToken --forward-to http://localhost:5097/api/webhooks/clerk
```

In the Clerk Development Dashboard:

- Create a webhook endpoint using the relay URL displayed by the CLI.
- Subscribe to `user.created`, `user.updated` and `user.deleted`.
- Copy the endpoint's Signing Secret.

From the `SuperPlanify.Api` directory, store the signing secret using .NET User Secrets:

```powershell
dotnet user-secrets set "Clerk:WebhookSigningSecret" "whsec_..."
```

### Start the webhook listener

Start the API using the HTTP launch profile:

```powershell
dotnet run --launch-profile http
```

In a separate terminal, load your existing relay token and run:

```powershell
clerk webhooks listen --token $clerkRelayToken --forward-to http://localhost:5097/api/webhooks/clerk
```

The listener is only required when testing webhook-related features.

### HTTP and HTTPS

HTTP is intentionally used for local webhook forwarding to avoid
ASP.NET Core development certificate trust issues with the Clerk CLI.

The local API must remain bound to localhost. Webhook signature
verification remains enabled regardless of the transport protocol.

Production webhook endpoints must use HTTPS.

### References

- [Clerk CLI](https://clerk.com/docs/cli)
- [Clerk webhooks](https://clerk.com/docs/guides/development/webhooks/overview)