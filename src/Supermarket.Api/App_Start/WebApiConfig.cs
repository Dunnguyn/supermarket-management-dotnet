using System.Web.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Swashbuckle.Application;
namespace Supermarket.Api.App_Start {
 public static class WebApiConfig {
  public static void Register(HttpConfiguration config) {
   config.MapHttpAttributeRoutes();
   config.EnableCors(new System.Web.Http.Cors.EnableCorsAttribute("http://localhost:5173", "*", "*"));
   config.MessageHandlers.Add(new Supermarket.Api.Security.BearerTokenHandler());
   config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", new { id = RouteParameter.Optional });
   config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
   config.Formatters.JsonFormatter.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
   config.EnableSwagger(c => c.SingleApiVersion("v1", "Supermarket Management API")).EnableSwaggerUi();
  }
 }
}