using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using Supermarket.Api.Data;
using Supermarket.Api.Models;
using Supermarket.Api.Security;
namespace Supermarket.Api.Controllers {
 [RoutePrefix("api/auth")] public class AuthController : ApiController {
  [AllowAnonymous, HttpPost, Route("login")] public async Task<IHttpActionResult> Login(LoginRequest request) {
   if (request == null || String.IsNullOrWhiteSpace(request.Username) || String.IsNullOrEmpty(request.Password)) return BadRequest("Username and password are required.");
   var t = await Sql.Query("SELECT TOP 1 ua.user_account_id, ua.username, ua.password_hash, ua.status, r.code AS role_code FROM dbo.UserAccount ua JOIN dbo.Role r ON r.role_id=ua.role_id WHERE ua.username=@username AND r.is_active=1", Sql.P("@username", request.Username.Trim()));
   if (t.Rows.Count == 0 || t.Rows[0]["status"].ToString() != "ACTIVE" || !PasswordHasher.Verify(request.Password, t.Rows[0]["password_hash"].ToString())) return Unauthorized();
   var row=t.Rows[0]; long id=Convert.ToInt64(row["user_account_id"]); string user=row["username"].ToString(), role=row["role_code"].ToString(); string access=Jwt.Issue(id,user,role), refresh=Jwt.Issue(id,user,role,true);
   await Sql.Execute("UPDATE dbo.UserAccount SET last_login_at=SYSUTCDATETIME(), failed_login_count=0, updated_at=SYSUTCDATETIME() WHERE user_account_id=@id; INSERT dbo.RefreshToken(user_account_id,token_hash,expires_at,created_at) VALUES(@id,@hash,DATEADD(day,7,SYSUTCDATETIME()),SYSUTCDATETIME())", Sql.P("@id",id),Sql.P("@hash",Jwt.HashToken(refresh)));
   return Ok(new { accessToken=access, refreshToken=refresh, tokenType="Bearer", expiresIn=1800, user=new { id, username=user, role } });
  }
  [AllowAnonymous, HttpPost, Route("refresh")] public async Task<IHttpActionResult> Refresh(RefreshRequest request) {
   if(request==null || String.IsNullOrEmpty(request.RefreshToken)) return BadRequest("RefreshToken is required.");
   try { var p=Jwt.Validate(request.RefreshToken,true); long id=Convert.ToInt64(p.FindFirst(ClaimTypes.NameIdentifier).Value); var hash=Jwt.HashToken(request.RefreshToken); var t=await Sql.Query("SELECT TOP 1 u.username,r.code FROM dbo.RefreshToken rt JOIN dbo.UserAccount u ON u.user_account_id=rt.user_account_id JOIN dbo.Role r ON r.role_id=u.role_id WHERE rt.token_hash=@hash AND rt.revoked_at IS NULL AND rt.expires_at>SYSUTCDATETIME() AND u.status='ACTIVE'",Sql.P("@hash",hash)); if(t.Rows.Count==0)return Unauthorized(); await Sql.Execute("UPDATE dbo.RefreshToken SET revoked_at=SYSUTCDATETIME() WHERE token_hash=@hash",Sql.P("@hash",hash)); string access=Jwt.Issue(id,t.Rows[0]["username"].ToString(),t.Rows[0]["code"].ToString());string refresh=Jwt.Issue(id,t.Rows[0]["username"].ToString(),t.Rows[0]["code"].ToString(),true);await Sql.Execute("INSERT dbo.RefreshToken(user_account_id,token_hash,expires_at,created_at) VALUES(@id,@hash,DATEADD(day,7,SYSUTCDATETIME()),SYSUTCDATETIME())",Sql.P("@id",id),Sql.P("@hash",Jwt.HashToken(refresh)));return Ok(new {accessToken=access,refreshToken=refresh,tokenType="Bearer",expiresIn=1800}); } catch { return Unauthorized(); }
  }
  [Authorize, HttpPost, Route("logout")] public async Task<IHttpActionResult> Logout(RefreshRequest request) { if(request!=null && !String.IsNullOrEmpty(request.RefreshToken)) await Sql.Execute("UPDATE dbo.RefreshToken SET revoked_at=SYSUTCDATETIME() WHERE token_hash=@hash AND revoked_at IS NULL",Sql.P("@hash",Jwt.HashToken(request.RefreshToken))); return Ok(new { message="Signed out." }); }
 }
}