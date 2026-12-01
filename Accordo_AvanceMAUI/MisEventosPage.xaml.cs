using System.Globalization;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public class ItemAgendaMusico
    {
        public string Encabezado { get; set; } = string.Empty;
        public string FechaHoraTexto { get; set; } = string.Empty;
        public string DireccionTexto { get; set; } = string.Empty;
        public string EntrecallesTexto { get; set; } = string.Empty;
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string NombreRecinto { get; set; } = string.Empty;
    }

    public partial class MisEventosPage : ContentPage
    {
        public MisEventosPage()
        {
            InitializeComponent();
            CargarAgendaAsync();
        }

        private async void CargarAgendaAsync()
        {
            var eventos = await AccordoDatabaseService.ObtenerEventosParaMusicoAsync(App.UsuarioIdActual);
            var recintos = await AccordoDatabaseService.ObtenerRecintosAsync();

            var lista = new List<ItemAgendaMusico>();
            foreach (var ev in eventos)
            {
                var r = recintos.FirstOrDefault(x => x.Id == ev.RecintoId);
                lista.Add(new ItemAgendaMusico
                {
                    Encabezado = $"{ev.TipoEvento} [{ev.Estatus}] - {r?.NombreRecinto ?? "Recinto"}",
                    FechaHoraTexto = $"Cita: {ev.FechaHoraInicio:dd/MM/yyyy HH:mm} ({ev.DuracionMinutos} min)",
                    DireccionTexto = r != null ? $"{r.Calle} {r.NumeroExterior}, Col. {r.Colonia}, {r.Municipio}" : string.Empty,
                    EntrecallesTexto = r != null && !string.IsNullOrWhiteSpace(r.Entrecalles) ? $"Entre calles: {r.Entrecalles}" : string.Empty,
                    Latitud = r?.Latitud ?? 25.676175,
                    Longitud = r?.Longitud ?? -100.314400,
                    NombreRecinto = r?.NombreRecinto ?? "Evento Accordo"
                });
            }

            LabelSubtitulo.Text = lista.Count == 0
                ? "Aún no tienes eventos asignados en estatus oficial."
                : $"Tienes {lista.Count} evento(s) en tu agenda:";

            ListaMisEventos.ItemsSource = lista;
        }

        private async void OnAbrirMapaClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is ItemAgendaMusico item)
            {
                string lat = item.Latitud.ToString(CultureInfo.InvariantCulture);
                string lng = item.Longitud.ToString(CultureInfo.InvariantCulture);
                string url = $"https://google.com{lat},{lng}";
                await Launcher.Default.OpenAsync(new Uri(url));
            }
        }
    }
}