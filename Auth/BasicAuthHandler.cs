using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace CatalogoProdutos.Api.Auth;

public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly string _usuario;
    private readonly string _senha;

    public BasicAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder, IConfiguration configuration)
        : base(options, logger, encoder)
    {
        _usuario = configuration["Admin:Usuario"] ?? string.Empty;
        _senha = configuration["Admin:Senha"] ?? string.Empty;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (string.IsNullOrEmpty(_usuario) || string.IsNullOrEmpty(_senha))
            return AuthenticateResult.Fail("Credenciais de administrador não configuradas");

        if (!Request.Headers.ContainsKey("Authorization"))
            return AuthenticateResult.Fail("Missing Authorization Header");

        try
        {
            var authHeader = AuthenticationHeaderValue.Parse(Request.Headers.Authorization.ToString());
            if (!string.Equals(authHeader.Scheme, "Basic", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(authHeader.Parameter))
                return AuthenticateResult.Fail("Esquema de autenticação inválido");

            var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
            if (credentials.Length != 2)
                return AuthenticateResult.Fail("Credenciais malformadas");

            var usuario = credentials[0];
            var senha = credentials[1];

            // Valida o usuário e senha
            if (!string.Equals(usuario, _usuario, StringComparison.Ordinal)
                || !CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(senha), Encoding.UTF8.GetBytes(_senha)))
                return AuthenticateResult.Fail("Usuário ou senha inválidos");

            var claims = new[] { new Claim(ClaimTypes.Name, usuario) };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
        
        catch
        {
            return AuthenticateResult.Fail("Cabeçalho de autorização inválido");
        }
    }
}