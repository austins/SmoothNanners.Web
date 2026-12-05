using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace SmoothNanners.Web.Tests.E2E;

/// <summary>
/// Hosts the application on Kestrel for browser-based tests.
/// </summary>
public sealed class AppFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AppFactory"/> class and starts the server on an available port.
    /// </summary>
    public AppFactory()
    {
        UseKestrel(0);
        StartServer();
    }

    /// <summary>
    /// Configures the test application to use the staging environment.
    /// </summary>
    /// <param name="builder">The web host builder to configure.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Staging);
    }
}
