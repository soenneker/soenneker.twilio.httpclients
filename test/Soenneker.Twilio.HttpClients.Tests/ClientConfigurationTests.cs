using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.Twilio.HttpClients.Tests;

public sealed class ClientConfigurationTests
{
    [Test]
    public async Task CachedClientAndNewProviderUseIndependentSettings(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();

        await using var first = new TwilioOpenApiHttpClient(cache, config);
        var original = await first.Get(cancellationToken);
        if (original.BaseAddress != new Uri("https://api.twilio.com/"))
            throw new InvalidOperationException("Unexpected initial endpoint.");

        config["Twilio:ClientBaseUrl"] = "https://override.invalid/api/";
        if (!ReferenceEquals(original, await first.Get(cancellationToken)))
            throw new InvalidOperationException("The cached client changed.");

        await using var second = new TwilioOpenApiHttpClient(cache, config);
        var client = await second.Get(cancellationToken);
        if (ReferenceEquals(original, client) || client.BaseAddress != new Uri("https://override.invalid/api/"))
            throw new InvalidOperationException("New provider did not use the configured endpoint.");
    }
}
