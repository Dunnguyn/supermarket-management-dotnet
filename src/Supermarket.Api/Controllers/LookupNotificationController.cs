using System;
using System.Data;
using System.Threading.Tasks;
using System.Web.Http;
using Supermarket.Api.Data;

namespace Supermarket.Api.Controllers
{
    [AllowAnonymous, RoutePrefix("api/health")]
    public class HealthController : ApiController
    {
        [HttpGet, Route("")]
        public async Task<IHttpActionResult> Get()
        {
            await Sql.Scalar("SELECT 1");
            return Ok(new { status = "ok", database = "connected" });
        }
    }

    [Authorize, RoutePrefix("api/brands")]
    public class BrandsController : ApiController
    {
        [HttpGet, Route("")]
        public Task<DataTable> List()
        {
            return Sql.Query("SELECT brand_id, name, description, is_active FROM dbo.Brand WHERE is_active=1 ORDER BY name");
        }
    }

    [Authorize, RoutePrefix("api/units")]
    public class UnitsController : ApiController
    {
        [HttpGet, Route("")]
        public Task<DataTable> List()
        {
            return Sql.Query("SELECT unit_id, code, name, symbol FROM dbo.Unit WHERE is_active=1 ORDER BY name");
        }
    }

    [Authorize(Roles = "ADMIN"), RoutePrefix("api/roles")]
    public class RolesController : ApiController
    {
        [HttpGet, Route("")]
        public Task<DataTable> List()
        {
            return Sql.Query("SELECT role_id, code, name, description FROM dbo.Role WHERE is_active=1 ORDER BY role_id");
        }
    }

    [Authorize, RoutePrefix("api/notifications")]
    public class NotificationsController : ApiController
    {
        [HttpGet, Route("")]
        public Task<DataTable> List(bool? unreadOnly = null)
        {
            long userId = UserId();
            return Sql.Query("SELECT notification_id, type, severity, title, message, entity_type, entity_id, is_read, read_at, created_at FROM dbo.Notification WHERE user_account_id=@user AND (@unread IS NULL OR is_read=CONVERT(bit,@unread)) ORDER BY created_at DESC",
                Sql.P("@user", userId), Sql.P("@unread", unreadOnly.HasValue ? (object)!unreadOnly.Value : null));
        }

        [HttpPut, Route("{id:long}/read")]
        public async Task<IHttpActionResult> MarkRead(long id)
        {
            int rows = await Sql.Execute("UPDATE dbo.Notification SET is_read=1,read_at=COALESCE(read_at,SYSUTCDATETIME()) WHERE notification_id=@id AND user_account_id=@user",
                Sql.P("@id", id), Sql.P("@user", UserId()));
            return rows == 0 ? (IHttpActionResult)NotFound() : Ok();
        }

        [HttpPut, Route("read-all")]
        public async Task<IHttpActionResult> MarkAllRead()
        {
            await Sql.Execute("UPDATE dbo.Notification SET is_read=1,read_at=COALESCE(read_at,SYSUTCDATETIME()) WHERE user_account_id=@user AND is_read=0",
                Sql.P("@user", UserId()));
            return Ok(new { message = "Notifications marked as read." });
        }

        private long UserId()
        {
            return Convert.ToInt64(((System.Security.Claims.ClaimsPrincipal)User).FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
        }
    }
}
