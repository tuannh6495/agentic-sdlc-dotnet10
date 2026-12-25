using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OrderApi.Controllers;

namespace OrderApi.Tests.Controllers;

internal sealed class OrderApiTestFactory : WebApplicationFactory<OrdersController>
{
    private const string TestIssuer = "https://issuer.example";
    private const string TestAudience = "orders";
    private const string TestSigningSecret = "test-only-signing-key-not-for-production";
    private static readonly SymmetricSecurityKey TestSigningKey = new(Encoding.UTF8.GetBytes(TestSigningSecret));
    private readonly bool _provideAuthenticationConfiguration;
    private readonly bool _useJwtBearer;

    public OrderApiTestFactory(bool provideAuthenticationConfiguration = true, bool useJwtBearer = false)
    {
        _provideAuthenticationConfiguration = provideAuthenticationConfiguration;
        _useJwtBearer = useJwtBearer;
    }

    public HttpClient CreateAuthenticatedClient(string subject)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Subject", subject);
        return client;
    }

    public HttpClient CreateBearerClient(
        string subject,
        string issuer = TestIssuer,
        string audience = TestAudience,
        DateTime? expires = null,
        bool useTrustedSigningKey = true)
    {
        var client = CreateClient();
        var signingKey = useTrustedSigningKey ? TestSigningKey : new SymmetricSecurityKey(Encoding.UTF8.GetBytes("wrong-test-signing-key-not-trusted"));
        var expiration = expires ?? DateTime.UtcNow.AddMinutes(5);
        var token = new JwtSecurityToken(
            issuer,
            audience,
            [new Claim("sub", subject)],
            expires.HasValue ? expiration.AddMinutes(-2) : DateTime.UtcNow.AddMinutes(-1),
            expiration,
            new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Authentication:Authority", _provideAuthenticationConfiguration ? TestIssuer : "");
        builder.UseSetting("Authentication:Audience", _provideAuthenticationConfiguration ? TestAudience : "");
        if (_provideAuthenticationConfiguration)
        {
            builder.ConfigureServices(services =>
            {
                if (_useJwtBearer)
                {
                    services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                    {
                        options.ConfigurationManager = null;
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidIssuer = TestIssuer,
                            ValidateIssuer = true,
                            ValidAudience = TestAudience,
                            ValidateAudience = true,
                            IssuerSigningKey = TestSigningKey,
                            ValidateIssuerSigningKey = true,
                            ValidateLifetime = true,
                            RequireExpirationTime = true,
                            RequireSignedTokens = true
                        };
                    });
                }
                else
                {
                    services.AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = "Test";
                        options.DefaultChallengeScheme = "Test";
                    }).AddScheme<AuthenticationSchemeOptions, TestHandler>("Test", _ => { });
                }
            });
        }
    }

    private sealed class TestHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var subject = Request.Headers["X-Test-Subject"].ToString();
            if (string.IsNullOrEmpty(subject))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var claims = subject.Split('|').Select(value => new Claim("sub", value));
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
