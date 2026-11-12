using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace Supermarket.Api.Security {
 public static class Jwt {
  private static SymmetricSecurityKey Key {
   get {
    var secret = ConfigurationManager.AppSettings["JwtSecret"];
    if (String.IsNullOrWhiteSpace(secret) || secret.StartsWith("CHANGE_THIS", StringComparison.Ordinal) || Encoding.UTF8.GetByteCount(secret) < 32)
     throw new InvalidOperationException("Configure JwtSecret in Web.config with a private random value of at least 32 UTF-8 bytes.");
    return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
   }
  }
  public static string Issue(long userId, string username, string role, bool refresh = false) {
   var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()), new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, role), new Claim("token_type", refresh ? "refresh" : "access") };
   var token = new JwtSecurityToken(ConfigurationManager.AppSettings["JwtIssuer"], ConfigurationManager.AppSettings["JwtAudience"], claims, DateTime.UtcNow, DateTime.UtcNow.AddMinutes(refresh ? 10080 : 30), new SigningCredentials(Key, SecurityAlgorithms.HmacSha256));
   return new JwtSecurityTokenHandler().WriteToken(token);
  }
  public static ClaimsPrincipal Validate(string token, bool refresh = false) {
   SecurityToken validated; var principal = new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters { ValidateIssuerSigningKey = true, IssuerSigningKey = Key, ValidateIssuer = true, ValidIssuer = ConfigurationManager.AppSettings["JwtIssuer"], ValidateAudience = true, ValidAudience = ConfigurationManager.AppSettings["JwtAudience"], ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), RoleClaimType = ClaimTypes.Role, NameClaimType = ClaimTypes.Name }, out validated);
   if (principal.FindFirst("token_type")?.Value != (refresh ? "refresh" : "access")) throw new SecurityTokenException("Invalid token type."); return principal;
  }
  public static string HashToken(string token) { using (var sha = System.Security.Cryptography.SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(token))); }
 }
 public static class PasswordHasher {
  public static string HashPassword(string password) { var salt = new byte[16]; using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create()) rng.GetBytes(salt); using (var pbkdf = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, 150000)) return "PBKDF2$150000$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(pbkdf.GetBytes(32)); }
  public static bool Verify(string password, string stored) { try { var parts = stored.Split('$'); if (parts.Length != 4 || parts[0] != "PBKDF2") return false; var salt = Convert.FromBase64String(parts[2]); var expected = Convert.FromBase64String(parts[3]); using (var pbkdf = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, int.Parse(parts[1]))) { var actual = pbkdf.GetBytes(expected.Length); int diff = 0; for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i]; return diff == 0; } } catch { return false; } }
 }
}
