using HospedajeParejaGuanacaste.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospedajeParejaGuanacaste.Controllers
{
    public class ClientesController : Controller
    {
        public IActionResult Index()
        {
            return View(DatosMemoria.clientes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cliente cliente)
        {
            if (DatosMemoria.clientes.Any(c => c.Identificacion == cliente.Identificacion))
            {
                ModelState.AddModelError("Identificacion", "Ya existe un cliente con esta identificación.");
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            DatosMemoria.clientes.Add(cliente);

            TempData["Mensaje"] = "Cliente registrado correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Buscar(string identificacion)
        {
            Cliente? clienteEncontrado = DatosMemoria.clientes
                .FirstOrDefault(c => c.Identificacion == identificacion);

            if (clienteEncontrado == null)
            {
                ViewBag.Mensaje = "No se encontró ningún cliente con esa identificación.";
            }

            return View(clienteEncontrado);
        }

        public IActionResult Edit(string identificacion)
        {
            Cliente? cliente = DatosMemoria.clientes
                .FirstOrDefault(c => c.Identificacion == identificacion);

            if (cliente == null)
            {
                TempData["Mensaje"] = "El cliente no existe.";
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        [HttpPost]
        public IActionResult Edit(Cliente clienteActualizado)
        {
            if (!ModelState.IsValid)
            {
                return View(clienteActualizado);
            }

            Cliente? cliente = DatosMemoria.clientes
                .FirstOrDefault(c => c.Identificacion == clienteActualizado.Identificacion);

            if (cliente == null)
            {
                TempData["Mensaje"] = "El cliente no existe.";
                return RedirectToAction("Index");
            }

            cliente.TipoIdentificacion = clienteActualizado.TipoIdentificacion;
            cliente.Nombre = clienteActualizado.Nombre;
            cliente.PrimerApellido = clienteActualizado.PrimerApellido;
            cliente.SegundoApellido = clienteActualizado.SegundoApellido;
            cliente.FechaNacimiento = clienteActualizado.FechaNacimiento;

            TempData["Mensaje"] = "Cliente actualizado correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(string identificacion)
        {
            Cliente? cliente = DatosMemoria.clientes
                .FirstOrDefault(c => c.Identificacion == identificacion);

            if (cliente == null)
            {
                TempData["Mensaje"] = "El cliente no existe.";
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(string identificacion)
        {
            Cliente? cliente = DatosMemoria.clientes
                .FirstOrDefault(c => c.Identificacion == identificacion);

            if (cliente == null)
            {
                TempData["Mensaje"] = "El cliente no existe.";
                return RedirectToAction("Index");
            }

            if (DatosMemoria.Reservaciones.Any(r => r.IdentificacionCliente == identificacion))
            {
                TempData["Mensaje"] = "No se puede eliminar el cliente porque tiene reservaciones registradas.";
                return RedirectToAction("Index");
            }
            DatosMemoria.clientes.Remove(cliente);

            TempData["Mensaje"] = "Cliente eliminado correctamente.";

            return RedirectToAction("Index");
        }
    }
}
    

