using Microsoft.Extensions.Configuration;
using Shopi.Identity.Infrastructure.Strategies.Email;

namespace Shopi.Identity.Tests.Unit.Strategies;

public class SendGridStrategyTests
{
    [Fact]
    public void Constructor_ShouldThrow_WhenFrontendBaseUrlIsMissing()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "SendGridApiKey", "fake-api-key" }
            })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new SendGridStrategy(config));
        Assert.Contains("FrontendBaseUrl", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldNotThrow_WhenFrontendBaseUrlIsConfigured()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "SendGridApiKey", "fake-api-key" },
                { "FrontendBaseUrl", "https://app.shopi.solutions" }
            })
            .Build();

        var strategy = new SendGridStrategy(config);
        Assert.NotNull(strategy);
    }
}
