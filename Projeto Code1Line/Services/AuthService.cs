using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Code1Line.Interfaces;
using Code1Line.Domain;
using BCrypt.Net;

namespace Code1Line.Services;

public interface IAuthService
{
    Task<string?> AuthenticateAsync(string email, string password);
    Task<Usuarios> RegisterAsync(string nome, string email, string password, string cargo);
}

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IConfiguration _config;

    public AuthService(IUsuarioRepository usuarioRepo, IConfiguration config)
    {
        _usuarioRepo = usuarioRepo;
        _config = config;
    }

    public async Task<Usuarios> RegisterAsync(string nome, string email, string password, string cargo)
    {
        var exists = await _usuarioRepo.GetByEmailAsync(email);
        if (exists != null) throw new Exception("Email already registered");

        var user = new Usuarios
        {
            nome = nome,
            email = email,
            senha = BCrypt.Net.BCrypt.HashPassword(password),
            cargo = cargo
        };

        await _usuarioRepo.AddAsync(user);
        return user;
    }

    public async Task<string?> AuthenticateAsync(string email, string password)
    {
        var user = await _usuarioRepo.GetByEmailAsync(email);
        if (user == null) return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.senha)) return null;

        var jwt = _config.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwt["Key"]!);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.id_usuario.ToString()),
            new Claim(ClaimTypes.Name, user.nome),
            new Claim(ClaimTypes.Role, user.cargo)
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpireMinutes"]!)),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
