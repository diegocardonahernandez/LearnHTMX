using System.Diagnostics;
using HTMXEjemplos.Models;
using Microsoft.AspNetCore.Mvc;

namespace HTMXEjemplos.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //--------------------------------------------

        //EJEMPLO 1

        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerificarUsuario(string username)
        {
            var usuarios = new[] { "admin", "profesor", "juan99" };

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            {
                return Content("<span class='text-warning'>Escribe al menos 3 letras...</span>");
            }

            if (usuarios.Contains(username.ToLower()))
            {
                return Content("<span class='text-danger'> Lo siento, este usuario ya existe.</span>");
            }

            return Content("<span class='text-success'>¡Usuario disponible!</span>");
        }

        //--------------------------------------------

        //EJEMPLO 2

        // Base de datos simulada
        private static readonly List<string> _productos = new List<string>
    {
        "Laptop ASUS ROG", "Teclado Mecánico Razer", "Ratón Logitech G502",
        "Monitor Dell 27 pulgadas", "Auriculares HyperX", "Silla Gaming Corsair",
        "MacBook Pro 16", "iPad Air", "Cable HDMI 2m"
    };

        public IActionResult Buscador()
        {
            return View(_productos);
        }

        [HttpGet]
        public IActionResult Buscar(string busqueda)
        {
            var resultados = _productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                resultados = resultados.Where(p => p.Contains(busqueda, System.StringComparison.OrdinalIgnoreCase));
            }

            return PartialView("_ResultadosBusqueda", resultados.ToList());
        }

        //--------------------------------------------

        //EJEMPLO 3

        private static List<Tarea> _tareas = new List<Tarea>
    {
        new Tarea { Id = 1, Descripcion = "Terminar presentación de .NET Core" },
        new Tarea { Id = 2, Descripcion = "Aprobar la asignatura con notaza" },
        new Tarea { Id = 3, Descripcion = "Aprender a usar HTMX" }
    };

        public IActionResult Tareas()
        {
            return View(_tareas);
        }

        [HttpDelete]
        public IActionResult Borrar(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
            {
                _tareas.Remove(tarea);
            }

            return Ok();
        }

    }
}
