namespace Accordo_AvanceMAUI
{
    public class Recinto
    {
        public string TipoRecinto { get; set; } = string.Empty;
        public string NombreRecinto { get; set; } = string.Empty;
        public string Calle { get; set; } = string.Empty;
        public string NumeroExterior { get; set; } = string.Empty;
        public string NumeroInterior { get; set; } = string.Empty;
        public string Entrecalles { get; set; } = string.Empty;
        public string Colonia { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string CodigoPostal { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string NombreContacto { get; set; } = string.Empty;

        public string DisplayNombre => $"{NombreRecinto} ({Municipio})";

        public string DireccionCompleta
        {
            get
            {
                string num = string.IsNullOrWhiteSpace(NumeroInterior)
                    ? NumeroExterior
                    : $"{NumeroExterior} Int. {NumeroInterior}";
                string entre = string.IsNullOrWhiteSpace(Entrecalles)
                    ? string.Empty
                    : $" (Entre {Entrecalles})";
                return $"{Calle} #{num}{entre}, Col. {Colonia}, {Municipio}, {Estado}, C.P. {CodigoPostal}";
            }
        }
    }
}