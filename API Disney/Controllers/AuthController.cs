using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System;
using Microsoft.Extensions.Configuration; // ⬅️ Necesario para leer la configuración

namespace API_Disney.Controllers
{
    // Modelo simple para la petición de login
    public class LoginModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            // ⚠️ SIMULACIÓN de Autenticación ⚠️
            // En una aplicación real, validarías el usuario y contraseña contra una base de datos.
            if (login.Username != "admin" || login.Password != "password123")
            {
                return Unauthorized(new { message = "Credenciales inválidas." });
            }

            // Si las credenciales son válidas, generamos el token
            var tokenString = GenerateJwtToken(login.Username);

            return Ok(new { token = tokenString });
        }

        private string GenerateJwtToken(string username)
        {
            // 1. Definir los Claims (la información que lleva el token)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                // Puedes agregar más claims, como roles:
                // new Claim(ClaimTypes.Role, "Administrador")
            };

            // 2. Obtener la clave de configuración
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no configurado.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

            // 3. Crear las credenciales de firma (clave y algoritmo)
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Crear el token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30), // El token expira en 30 minutos
                signingCredentials: creds
            );


            // 5. Devolver el token serializado
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}