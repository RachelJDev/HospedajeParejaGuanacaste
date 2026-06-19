using HospedajeParejaGuanacaste.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospedajeParejaGuanacaste.Controllers
{
    // Controlador encargado de administrar las operaciones CRUD de reservaciones.
    public class ReservacionesController : Controller
    {
        private void CargarOpciones()
        {
            ViewBag.Clientes = DatosMemoria.clientes;
            ViewBag.Habitaciones = DatosMemoria.Habitaciones;
            ViewBag.Estados = OpcionesReservacion.Estados;
        }

        private bool ExisteTraslape(Reservaciones nuevaReservacion)
        {
            return DatosMemoria.Reservaciones.Any(r =>
                r.NumeroHabitacion == nuevaReservacion.NumeroHabitacion &&
                r.CodigoReservacion != nuevaReservacion.CodigoReservacion &&
                r.EstadoReservacion != "Cancelada" &&
                nuevaReservacion.FechaIngreso < r.FechaSalida &&
                nuevaReservacion.FechaSalida > r.FechaIngreso
            );
        }

        public IActionResult Index()
        {
            return View(DatosMemoria.Reservaciones);
        }

        public IActionResult Create()
        {
            CargarOpciones();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Reservaciones reservacion)
        {
            if (DatosMemoria.Reservaciones.Any(r => r.CodigoReservacion == reservacion.CodigoReservacion))
            {
                ModelState.AddModelError("CodigoReservacion", "Ya existe una reservación con este código.");
            }

            if (!DatosMemoria.clientes.Any(c => c.Identificacion == reservacion.IdentificacionCliente))
            {
                ModelState.AddModelError("IdentificacionCliente", "Debe seleccionar un cliente registrado.");
            }

            if (!DatosMemoria.Habitaciones.Any(h => h.NumeroHabitacion == reservacion.NumeroHabitacion))
            {
                ModelState.AddModelError("NumeroHabitacion", "Debe seleccionar una habitación registrada.");
            }

            if (ExisteTraslape(reservacion))
            {
                ModelState.AddModelError("FechaIngreso", "La habitación ya tiene una reservación en ese rango de fechas.");
            }

            if (!ModelState.IsValid)
            {
                CargarOpciones();
                return View(reservacion);
            }

            DatosMemoria.Reservaciones.Add(reservacion);

            TempData["Mensaje"] = "Reservación registrada correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Buscar(string criterio)
        {
            List<Reservaciones> resultados = DatosMemoria.Reservaciones
                .Where(r => r.CodigoReservacion == criterio || r.IdentificacionCliente == criterio)
                .ToList();

            if (resultados.Count == 0)
            {
                ViewBag.Mensaje = "No se encontraron reservaciones con ese código o identificación de cliente.";
            }

            return View(resultados);
        }

        public IActionResult Edit(string codigoReservacion)
        {
            Reservaciones? reservacion = DatosMemoria.Reservaciones
                .FirstOrDefault(r => r.CodigoReservacion == codigoReservacion);

            if (reservacion == null)
            {
                TempData["Mensaje"] = "La reservación no existe.";
                return RedirectToAction("Index");
            }

            CargarOpciones();
            return View(reservacion);
        }

        [HttpPost]
        public IActionResult Edit(Reservaciones reservacionActualizada)
        {
            if (ExisteTraslape(reservacionActualizada))
            {
                ModelState.AddModelError("FechaIngreso", "La habitación ya tiene una reservación en ese rango de fechas.");
            }

            if (!ModelState.IsValid)
            {
                CargarOpciones();
                return View(reservacionActualizada);
            }

            Reservaciones? reservacion = DatosMemoria.Reservaciones
                .FirstOrDefault(r => r.CodigoReservacion == reservacionActualizada.CodigoReservacion);

            if (reservacion == null)
            {
                TempData["Mensaje"] = "La reservación no existe.";
                return RedirectToAction("Index");
            }

            reservacion.IdentificacionCliente = reservacionActualizada.IdentificacionCliente;
            reservacion.NumeroHabitacion = reservacionActualizada.NumeroHabitacion;
            reservacion.FechaIngreso = reservacionActualizada.FechaIngreso;
            reservacion.FechaSalida = reservacionActualizada.FechaSalida;
            reservacion.CantidadPersonas = reservacionActualizada.CantidadPersonas;
            reservacion.EstadoReservacion = reservacionActualizada.EstadoReservacion;

            TempData["Mensaje"] = "Reservación actualizada correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(string codigoReservacion)
        {
            Reservaciones? reservacion = DatosMemoria.Reservaciones
                .FirstOrDefault(r => r.CodigoReservacion == codigoReservacion);

            if (reservacion == null)
            {
                TempData["Mensaje"] = "La reservación no existe.";
                return RedirectToAction("Index");
            }

            return View(reservacion);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(string codigoReservacion)
        {
            Reservaciones? reservacion = DatosMemoria.Reservaciones
                .FirstOrDefault(r => r.CodigoReservacion == codigoReservacion);

            if (reservacion == null)
            {
                TempData["Mensaje"] = "La reservación no existe.";
                return RedirectToAction("Index");
            }

            DatosMemoria.Reservaciones.Remove(reservacion);

            TempData["Mensaje"] = "Reservación eliminada correctamente.";

            return RedirectToAction("Index");
        }
    }
}