using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestionProfesoral.Api.Modelos;
using Microsoft.IdentityModel.Tokens;

namespace GestionProfesoral.Api.Servicios;

public class TokenServicio : ITokenServicio
{
    private readonly ConfiguracionJwt _config;

    public TokenServicio(ConfiguracionJwt config) => _config = config;

    public LoginToken Generar(int idUsuario, string username)
    {
        DateTime ahora = DateTime.UtcNow;
        DateTime expira = ahora.AddMinutes(_config.Minutos);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, idUsuario.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, username),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(ahora).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.Clave));
        var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _config.Emisor,
            audience: _config.Audiencia,
            claims: claims,
            expires: expira,
            signingCredentials: credenciales);

        return new LoginToken
        {
            Token = new JwtSecurityTokenHandler().WriteToken(jwt),
            ExpiraEn = expira.ToString("O")
        };
    }
}
