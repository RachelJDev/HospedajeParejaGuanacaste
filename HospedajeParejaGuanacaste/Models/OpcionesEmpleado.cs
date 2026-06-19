namespace HospedajeParejaGuanacaste.Models
{
    public class OpcionesEmpleado
    {

        public static List<string> Categorias { get; } = new List<string>
        {
            "mesero",
            "salonero",
            "lavaplatos",
            "recepcionista",
            "administrador",
            "mantenimiento",
            "cocinero",
            "Chef",
            "limpieza",
            "cocina",
            "seguridad",
            "atención al cliente",
            "guía turístico",
            "encargado de reservaciones"
        };


        // La funcionalidad principal es dinámica, provincia - cantones - distritos.
        public static Dictionary<string, List<string>> CantonesPorProvincia { get; } = new Dictionary<string, List<string>>
        {
            { "San José", new List<string> { "San José", "Escazú", "Desamparados", "Puriscal", "Tarrazú", "Aserrí" } },
            { "Alajuela", new List<string> { "Alajuela", "San Ramón", "Grecia", "San Mateo", "Atenas", "Naranjo", "Palmares" } },
            { "Cartago", new List<string> { "Cartago", "Paraíso", "La Unión", "Jiménez", "Turrialba" } },
            { "Heredia", new List<string> { "Heredia", "Barva", "Santo Domingo", "Santa Bárbara" } },
            { "Guanacaste", new List<string> { "Liberia", "Nicoya", "Santa Cruz", "Bagaces", "Carrillo", "Cañas", "Abangares", "Tilarán" } },
            { "Puntarenas", new List<string> { "Puntarenas", "Esparza", "Buenos Aires", "Montes de Oro", "Osa" } },
            { "Limón", new List<string> { "Limón", "Pococí", "Siquirres", "Talamanca" } }
        };

        public static Dictionary<string, List<string>> DistritosPorCanton { get; } = new Dictionary<string, List<string>>
        {
            { "San José", new List<string> { "Carmen", "Merced", "Hospital", "Catedral", "Zapote", "San Francisco de Dos Ríos", "La Uruca", "Pavas", "Hatillo", "San Sebastián", "Mata Redonda" } },
            { "Escazú", new List<string> { "Escazú", "San Antonio", "San Rafael" } },
            { "Desamparados", new List<string> { "Desamparados", "San Miguel", "San Juan de Dios", "San Rafael Arriba", "San Rafael Abajo", "San Antonio", "Frailes", "Patarrá", "San Cristóbal", "Rosario", "Damas", "Gravilias", "Los Guido" } },
            { "Puriscal", new List<string> { "Santiago", "Mercedes Sur", "Barbacoas", "Grifo Alto", "San Rafael", "Candelarita", "Desamparaditos", "San Antonio", "Chires" } },
            { "Tarrazú", new List<string> { "San Marcos", "San Lorenzo", "San Carlos" } },
            { "Aserrí", new List<string> { "Aserrí", "Tarbaca", "Vuelta de Jorco", "San Gabriel", "Legua", "Monterrey", "Salitrillos" } },

            { "Alajuela", new List<string> { "Alajuela", "San José", "Carrizal", "San Antonio", "Guácima", "San Isidro", "Sabanilla", "San Rafael", "Río Segundo", "Desamparados", "Turrucares", "Tambor", "La Garita", "Sarapiquí" } },
            { "San Ramón", new List<string> { "San Ramón", "Santiago", "San Pedro", "San Juan", "Piedades Norte", "Piedades Sur", "San Rafael", "San Isidro", "Ángeles", "Alfaro", "Volio", "Concepción", "Zapotal", "Peñas Blancas", "San Lorenzo" } },
            { "Grecia", new List<string> { "Grecia", "San Isidro", "San José", "San Roque", "Tacares", "Laguna", "Río Cuarto" } },
            { "San Mateo", new List<string> { "San Mateo", "Desmonte", "San Juan", "San Pablo", "Labrador" } },
            { "Atenas", new List<string> { "Atenas", "Jesús", "Mercedes Sur", "San Isidro", "San José", "Santa Eulalia", "Escobal" } },
            { "Naranjo", new List<string> { "Naranjo", "San Miguel", "San José", "Cirrí Sur", "San Jerónimo", "San Carlos", "Palmitos", "Pacayas", "Cirrí Norte", "Panamá" } },
            { "Palmares", new List<string> { "Palmares", "Zaragoza", "Buenos Aires", "Santiago", "Candelaria", "Esquipulas", "La Granja" } },

            { "Cartago", new List<string> { "Oriental", "Occidental", "Carmen", "San Nicolás", "Aguacaliente", "San Francisco", "Corralillo", "Tierra Blanca", "Dulce Nombre", "Llano Grande", "Quebradilla" } },
            { "Paraíso", new List<string> { "Paraíso", "Santiago", "Orosi", "Cachí", "Llanos de Santa Lucía", "Birris", "Tobosi", "Taquis" } },
            { "La Unión", new List<string> { "Tres Ríos", "San Diego", "San Juan", "San Rafael", "Concepción", "Dulce Nombre", "San Ramón", "Río Azul" } },
            { "Jiménez", new List<string> { "Juan Viñas", "Tucurrique", "Pejibaye" } },
            { "Turrialba", new List<string> { "Turrialba", "La Suiza", "Peralta", "Santa Cruz", "Santa Teresita", "Pavones", "Tuis", "Tayutic", "Santa Rosa", "Tres Equis", "La Isabel", "Chirripó" } },

            { "Heredia", new List<string> { "Heredia", "Mercedes", "San Francisco", "Ulloa", "Varablanca" } },
            { "Barva", new List<string> { "Barva", "San Pedro", "San Pablo", "San Roque", "Santa Lucía", "San José de la Montaña" } },
            { "Santo Domingo", new List<string> { "Santo Domingo", "San Vicente", "San Miguel", "Paracito", "Santo Tomás", "Santa Rosa", "Tures" } },
            { "Santa Bárbara", new List<string> { "Santa Bárbara", "San Pedro", "San Juan", "Jesús", "Santo Domingo", "Purabá" } },

            { "Liberia", new List<string> { "Liberia", "Cañas Dulces", "Mayorga", "Nacascolo", "Curubandé" } },
            { "Nicoya", new List<string> { "Nicoya", "Mansión", "San Antonio", "Quebrada Honda", "Sámara", "Nosara", "Belén de Nosarita" } },
            { "Santa Cruz", new List<string> { "Santa Cruz", "Bolsón", "Veintisiete de Abril", "Tempate", "Cartagena", "Cuajiniquil", "Diriá", "Cabo Velas", "Tamarindo" } },
            { "Bagaces", new List<string> { "Bagaces", "La Fortuna", "Mogote", "Río Naranjo" } },
            { "Carrillo", new List<string> { "Filadelfia", "Palmira", "Sardinal", "Belén" } },
            { "Cañas", new List<string> { "Cañas", "Palmira", "San Miguel", "Bebedero", "Porozal" } },
            { "Abangares", new List<string> { "Las Juntas", "Sierras", "San Juan", "Colorado" } },
            { "Tilarán", new List<string> { "Tilarán", "Quebrada Grande", "Tronadora", "Santa Rosa", "Líbano", "Tierras Morenas", "Arenal", "Cabeceras" } },

            { "Puntarenas", new List<string> { "Puntarenas", "Pitahaya", "Chomes", "Lepanto", "Paquera", "Manzanillo", "Guacimal", "Barranca", "Isla del Coco", "Cóbano", "Chacarita", "Chira", "Acapulco", "El Roble", "Arancibia" } },
            { "Esparza", new List<string> { "Espíritu Santo", "San Juan Grande", "Macacona", "San Rafael", "San Jerónimo", "Caldera" } },
            { "Buenos Aires", new List<string> { "Buenos Aires", "Volcán", "Potrero Grande", "Boruca", "Pilas", "Colinas", "Changuena", "Brunka" } },
            { "Montes de Oro", new List<string> { "Miramar", "La Unión", "San Isidro" } },
            { "Osa", new List<string> { "Puerto Cortés", "Palmar", "Sierpe", "Bahía Ballena", "Piedras Blancas", "Bahía Drake" } },

            { "Limón", new List<string> { "Limón", "Valle La Estrella", "Río Blanco", "Matama", "Panamá" } },
            { "Pococí", new List<string> { "Guápiles", "Jiménez", "La Rita", "Roxana", "Cariari", "Colorado", "La Colonia" } },
            { "Siquirres", new List<string> { "Siquirres", "Pacuare", "Cairo", "Florida", "Germania", "Alegría" } },
            { "Talamanca", new List<string> { "Bratsi", "Sixaola", "Cahuita", "Telire" } }
        };
    }
}
