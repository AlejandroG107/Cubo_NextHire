using System.Web.Http;
using System.Net.Http.Formatting;
using Newtonsoft.Json;

namespace WebAPICuboNextHire
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Configuración y servicios de Web API

            // Rutas de Web API
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // ================================
            // Forzar JSON y evitar XML
            // ================================
            config.Formatters.Clear(); // Limpiar todos los formatters
            config.Formatters.Add(new JsonMediaTypeFormatter()); // Agregar solo JSON

            // Evitar referencias circulares
            config.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling =
                ReferenceLoopHandling.Ignore;

            // Opcional: poner JSON indentado para leer más fácil
            config.Formatters.JsonFormatter.SerializerSettings.Formatting =
                Formatting.Indented;
        }
    }
}
