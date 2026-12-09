using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using TUnit.AspNetCore;

namespace SmoothNanners.Web.Tests.E2E;

/// <summary>
/// Hosts the application on Kestrel for browser-based tests.
/// </summary>
public sealed class AppFactory : TestWebApplicationFactory<Program>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppFactory"/> class configured to use an available port.
    /// </summary>
    public AppFactory()
    {
        UseKestrel(0);
    }

    /// <summary>
    /// Configures the test application to use the staging environment.
    /// </summary>
    /// <param name="builder">The web host builder to configure.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseEnvironment(Environments.Staging);
    }
}
