using HospedajeParejaGuanacaste.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospedajeParejaGuanacaste.Controllers
{
    public class HabitacionesController : Controller
    {
        public IActionResult Index()
        {
            return View(DatosMemoria.Habitaciones);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Habitacion habitacion)
        {
            if (DatosMemoria.Habitaciones.Any(h => h.NumeroHabitacion == habitacion.NumeroHabitacion))
            {
                ModelState.AddModelError("NumeroHabitacion", "Ya existe una habitación con este número.");
            }

            if (!ModelState.IsValid)
            {
                return View(habitacion);
            }

            DatosMemoria.Habitaciones.Add(habitacion);

            TempData["Mensaje"] = "Habitación registrada correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Buscar(int numeroHabitacion)
        {
            Habitacion? habitacionEncontrada = DatosMemoria.Habitaciones
                .FirstOrDefault(h => h.NumeroHabitacion == numeroHabitacion);

            if (habitacionEncontrada == null)
            {
                ViewBag.Mensaje = "No se encontró ninguna habitación con ese número.";
            }

            return View(habitacionEncontrada);
        }

        public IActionResult Edit(int numeroHabitacion)
        {
            Habitacion? habitacion = DatosMemoria.Habitaciones
                .FirstOrDefault(h => h.NumeroHabitacion == numeroHabitacion);

            if (habitacion == null)
            {
                TempData["Mensaje"] = "La habitación no existe.";
                return RedirectToAction("Index");
            }

            return View(habitacion);
        }

        [HttpPost]
        public IActionResult Edit(Habitacion habitacionActualizada)
        {
            if (!ModelState.IsValid)
            {
                return View(habitacionActualizada);
            }

            Habitacion? habitacion = DatosMemoria.Habitaciones
                .FirstOrDefault(h => h.NumeroHabitacion == habitacionActualizada.NumeroHabitacion);

            if (habitacion == null)
            {
                TempData["Mensaje"] = "La habitación no existe.";
                return RedirectToAction("Index");
            }

            habitacion.TipoHabitacion = habitacionActualizada.TipoHabitacion;
            habitacion.TarifaPorNoche = habitacionActualizada.TarifaPorNoche;
            habitacion.TvSatelital = habitacionActualizada.TvSatelital;
            habitacion.PendientesMantenimiento = habitacionActualizada.PendientesMantenimiento;

            TempData["Mensaje"] = "Habitación actualizada correctamente.";

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int numeroHabitacion)
        {
            Habitacion? habitacion = DatosMemoria.Habitaciones
                .FirstOrDefault(h => h.NumeroHabitacion == numeroHabitacion);

            if (habitacion == null)
            {
                TempData["Mensaje"] = "La habitación no existe.";
                return RedirectToAction("Index");
            }

            return View(habitacion);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int numeroHabitacion)
        {
            Habitacion? habitacion = DatosMemoria.Habitaciones
                .FirstOrDefault(h => h.NumeroHabitacion == numeroHabitacion);

            if (habitacion == null)
            {
                TempData["Mensaje"] = "La habitación no existe.";
                return RedirectToAction("Index");
            }

            if (DatosMemoria.Reservaciones.Any(r => r.NumeroHabitacion == numeroHabitacion))
            {
                TempData["Mensaje"] = "No se puede eliminar la habitación porque tiene reservaciones registradas.";
                return RedirectToAction("Index");
            }

            DatosMemoria.Habitaciones.Remove(habitacion);

            TempData["Mensaje"] = "Habitación eliminada correctamente.";

            return RedirectToAction("Index");
        }
    }
}

