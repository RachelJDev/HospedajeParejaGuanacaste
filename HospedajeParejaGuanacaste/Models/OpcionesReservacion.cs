namespace HospedajeParejaGuanacaste.Models
{
    public class OpcionesReservacion
    {
        public static List<string> Estados { get; } = new List<string>
        {
            "Reservada",
            "Confirmada",
            "Cancelada",
            "Completada"
        };
    }
}

