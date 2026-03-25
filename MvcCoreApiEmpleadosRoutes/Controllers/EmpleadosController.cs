using Microsoft.AspNetCore.Mvc;
using MvcCoreApiEmpleadosRoutes.Service;
using NugetApiModels.Models;

namespace MvcCoreApiEmpleadosRoutes.Controllers
{
    public class EmpleadosController : Controller
    {
        private ServiceEmpleados service;
        public EmpleadosController(ServiceEmpleados service)
        {
            this.service = service;
        }
        public async Task<IActionResult> Index()
        {
            List<string> oficio = await this.service.GetOficiosASync();
            List<Empleado> empleados = await this.service.GetEmpleadosAsync();
            ViewData["OFICIOS"] = oficio;
            return View(empleados);
        }
        [HttpPost]
        public async Task<IActionResult> Index(string oficio)
        {
            List<string> oficios = await this.service.GetOficiosASync();
            List<Empleado> empleados = await this.service.FindEmpleadosOficioAsync(oficio);
            ViewData["OFICIOS"] = oficios;
            return View(empleados);
        }
    }
}
