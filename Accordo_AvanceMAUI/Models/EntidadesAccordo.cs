using SQLite;

namespace Accordo_AvanceMAUI.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        [Unique]
        public string NombreUsuario { get; set; } = string.Empty;
        [Unique]
        public string Correo { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Músico";
        public string Telefono { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Instrumento { get; set; } = string.Empty;
        public bool DebeCambiarPassword { get; set; } = true;
        public bool Activo { get; set; } = true;
    }

    [Table("ConfiguracionBase")]
    public class ConfiguracionBase
    {
        [PrimaryKey]
        public int Id { get; set; } = 1;
        public string Direccion { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
    }

    [Table("Recintos")]
    public class RecintoDb
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string TipoRecinto { get; set; } = string.Empty;
        public string NombreRecinto { get; set; } = string.Empty;
        public string Calle { get; set; } = string.Empty;
        public string NumeroExterior { get; set; } = string.Empty;
        public string NumeroInterior { get; set; } = string.Empty;
        public string Entrecalles { get; set; } = string.Empty;
        public string Colonia { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Estado { get; set; } = "Nuevo León";
        public string CodigoPostal { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string NombreContacto { get; set; } = string.Empty;

        [Ignore]
        public string LineaCalleNumero =>
            string.IsNullOrWhiteSpace(NumeroExterior) ? Calle : $"{Calle} {NumeroExterior}";

        [Ignore]
        public string LineaColoniaMunicipio =>
            string.IsNullOrWhiteSpace(Colonia) ? Municipio : $"{Colonia}, {Municipio}";

    }

    [Table("Clientes")]
    public class Cliente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Notas { get; set; } = string.Empty;
    }

    [Table("EstatusEvento")]
    public class EstatusEvento
    {
        [PrimaryKey]
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }

    [Table("Eventos")]
    public class Evento
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int RecintoId { get; set; }
        public string TipoEvento { get; set; } = string.Empty;
        public DateTime FechaHoraInicio { get; set; }
        public int DuracionMinutos { get; set; } = 60;
        public double DistanciaKm { get; set; }
        public int TiempoTrasladoMin { get; set; }
        public string ContactoAlternoNombre { get; set; } = string.Empty;
        public string ContactoAlternoTelefono { get; set; } = string.Empty;
        public string ContactoAlternoWhatsApp { get; set; } = string.Empty;
        public string ContactoAlternoCorreo { get; set; } = string.Empty;
        public string NotasLogistica { get; set; } = string.Empty;
        public string Estatus { get; set; } = "Cotizar";
    }

    [Table("EventoMusicos")]
    public class EventoMusico
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int MusicoId { get; set; }
        public bool Confirmado { get; set; } = true;
    }

    [Table("MensajesEvento")]
    public class MensajeEvento
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string AutorRol { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; } = DateTime.Now;
    }
}