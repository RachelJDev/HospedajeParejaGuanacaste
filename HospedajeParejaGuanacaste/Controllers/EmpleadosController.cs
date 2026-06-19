using HospedajeParejaGuanacaste.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospedajeParejaGuanacaste.Controllers
{
   
        // Controlador encargado de administrar las operaciones CRUD de empleados.
        public class EmpleadosController : Controller
        {
            private void CargarOpciones()
            { 
            ViewBag.Categorias = OpcionesEmpleado.Categorias;
            ViewBag.CantonesPorProvincia = OpcionesEmpleado.CantonesPorProvincia;
            ViewBag.DistritosPorCanton = OpcionesEmpleado.DistritosPorCanton;

        }

            public IActionResult Index()
            {ViewBag.Categorias = OpcionesEmpleado.Categorias;
            ViewBag.CantonesPorProvincia = OpcionesEmpleado.CantonesPorProvincia;
            ViewBag.DistritosPorCanton = OpcionesEmpleado.DistritosPorCanton;
                return View(DatosMemoria.Empleados);
            }

            public IActionResult Create()
            {
                CargarOpciones();
                return View();
            }

            [HttpPost]
            public IActionResult Create(Empleado empleado)
            {
                if (DatosMemoria.Empleados.Any(e => e.Identificacion == empleado.Identificacion))
                {
                    ModelState.AddModelError("Identificacion", "Ya existe un empleado con esta identificación.");
                }

                if (!ModelState.IsValid)
                {
                    CargarOpciones();
                    return View(empleado);
                }

                DatosMemoria.Empleados.Add(empleado);

                TempData["Mensaje"] = "Empleado registrado correctamente.";

                return RedirectToAction("Index");
            }

            public IActionResult Buscar()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Buscar(string identificacion)
            {
                Empleado? empleadoEncontrado = DatosMemoria.Empleados
                    .FirstOrDefault(e => e.Identificacion == identificacion);

                if (empleadoEncontrado == null)
                {
                    ViewBag.Mensaje = "No se encontró ningún empleado con esa identificación.";
                }

                return View(empleadoEncontrado);
            }

            public IActionResult Edit(string identificacion)
            {
                Empleado? empleado = DatosMemoria.Empleados
                    .FirstOrDefault(e => e.Identificacion == identificacion);

                if (empleado == null)
                {
                    TempData["Mensaje"] = "El empleado no existe.";
                    return RedirectToAction("Index");
                }

                CargarOpciones();
                return View(empleado);
            }

            [HttpPost]
            public IActionResult Edit(Empleado empleadoActualizado)
            {
                if (!ModelState.IsValid)
                {
                    CargarOpciones();
                    return View(empleadoActualizado);
                }

                Empleado? empleado = DatosMemoria.Empleados
                    .FirstOrDefault(e => e.Identificacion == empleadoActualizado.Identificacion);

                if (empleado == null)
                {
                    TempData["Mensaje"] = "El empleado no existe.";
                    return RedirectToAction("Index");
                }

                empleado.TipoIdentificacion = empleadoActualizado.TipoIdentificacion;
                empleado.Nombre = empleadoActualizado.Nombre;
                empleado.PrimerApellido = empleadoActualizado.PrimerApellido;
                empleado.SegundoApellido = empleadoActualizado.SegundoApellido;
                empleado.FechaNacimiento = empleadoActualizado.FechaNacimiento;
                empleado.SalarioMensual = empleadoActualizado.SalarioMensual;
                empleado.FechaIngreso = empleadoActualizado.FechaIngreso;
                empleado.Categoria = empleadoActualizado.Categoria;
                empleado.Provincia = empleadoActualizado.Provincia;
                empleado.Canton = empleadoActualizado.Canton;
                empleado.Distrito = empleadoActualizado.Distrito;
                empleado.DireccionExacta = empleadoActualizado.DireccionExacta;

                TempData["Mensaje"] = "Empleado actualizado correctamente.";

                return RedirectToAction("Index");
            }

            public IActionResult Delete(string identificacion)
            {
                Empleado? empleado = DatosMemoria.Empleados
                    .FirstOrDefault(e => e.Identificacion == identificacion);

                if (empleado == null)
                {
                    TempData["Mensaje"] = "El empleado no existe.";
                    return RedirectToAction("Index");
                }

                return View(empleado);
            }

            [HttpPost]
            public IActionResult DeleteConfirmed(string identificacion)
            {
                Empleado? empleado = DatosMemoria.Empleados
                    .FirstOrDefault(e => e.Identificacion == identificacion);

                if (empleado == null)
                {
                    TempData["Mensaje"] = "El empleado no existe.";
                    return RedirectToAction("Index");
                }

                DatosMemoria.Empleados.Remove(empleado);

                TempData["Mensaje"] = "Empleado eliminado correctamente.";

                return RedirectToAction("Index");
            }
        }
    }

