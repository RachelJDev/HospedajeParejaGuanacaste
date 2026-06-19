namespace HospedajeParejaGuanacaste.Models
{
    public class DatosMemoria
    {
        // Clase centralizada para almacenar los datos temporalmente en memoria.
        // Al cerrar la aplicación la información se pierde como lo solicita en el proyecto.
        public static List<Cliente> clientes { get; set; } = new List<Cliente>();
        public static List<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
        public static List<Empleado> Empleados { get; set; } = new List<Empleado>();
        public static List<Reservaciones> Reservaciones { get; set; } = new List<Reservaciones>();


    }
}
