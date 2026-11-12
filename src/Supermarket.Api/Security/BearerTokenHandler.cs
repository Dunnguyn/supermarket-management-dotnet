using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Supermarket.Api.Security;
namespace Supermarket.Api.Security {
 public sealed class BearerTokenHandler : DelegatingHandler {
  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
   var header=request.Headers.Authorization;
   if(header!=null && header.Scheme.Equals("Bearer",System.StringComparison.OrdinalIgnoreCase)) {
    try { var principal=Jwt.Validate(header.Parameter); Thread.CurrentPrincipal=principal; if(HttpContext.Current!=null) HttpContext.Current.User=principal; }
    catch { return request.CreateResponse(HttpStatusCode.Unauthorized,new { message="Invalid or expired access token." }); }
   }
   return await base.SendAsync(request,cancellationToken);
  }
 }
}