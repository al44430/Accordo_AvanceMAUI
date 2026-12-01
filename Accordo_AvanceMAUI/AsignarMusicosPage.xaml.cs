using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public class ItemMusicoConvocatoria
    {
        public int MusicoId { get; set; }
        public string NombreInstrumento { get; set; } = string.Empty;
        public string EstadoDisponibilidad { get; set; } = string.Empty;
        public bool Disponible { get; set; }
        public bool Seleccionado { get; set; }
        public Color ColorFondo { get; set; } = Color.FromArgb("#1A1A1A");
        public Color ColorTextoEstado { get; set; } = Colors.LightGreen;
    }

    public partial class AsignarMusicosPage : ContentPage
    {
        private List<Evento> _eventos = new();
        private List<ItemMusicoConvocatoria> _items = new();

        public AsignarMusicosPage()
        {
            InitializeComponent();
            CargarEventosAsync();
        }

        private async void CargarEventosAsync()
        {
            _eventos = (await AccordoDatabaseService.ObtenerEventosAsync())
                .Where(e => e.Estatus != "Cancelado" && e.Estatus != "Finalizado")
                .ToList();

            PickerEvento.ItemsSource = _eventos.Select(e => $"#{e.Id} - {e.TipoEvento} ({e.FechaHoraInicio:dd/MM/yyyy HH:mm})").ToList();
            if (_eventos.Count > 0)
                PickerEvento.SelectedIndex = 0;
        }

        private async void OnEventoCambiado(object? sender, EventArgs e)
        {
            int idx = PickerEvento.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count) return;

            var eventoActual = _eventos[idx];
            var recintos = await AccordoDatabaseService.ObtenerRecintosAsync();
            var recintoDestino = recintos.FirstOrDefault(r => r.Id == eventoActual.RecintoId);

            LabelInfoEvento.Text = $"Recinto: {recintoDestino?.NombreRecinto ?? "N/D"} | Estatus: {eventoActual.Estatus}";

            var musicos = await AccordoDatabaseService.ObtenerMusicosAsync();
            var yaAsignados = await AccordoDatabaseService.ObtenerMusicosDeEventoAsync(eventoActual.Id);
            var idsAsignados = yaAsignados.Select(a => a.MusicoId).ToHashSet();

            _items = new List<ItemMusicoConvocatoria>();
            foreach (var m in musicos)
            {
                string conflicto = await AccordoDatabaseService.VerificarTraslapeMusicoAsync(m.Id, eventoActual, recintoDestino, recintos);
                bool libre = string.IsNullOrEmpty(conflicto);

                _items.Add(new ItemMusicoConvocatoria
                {
                    MusicoId = m.Id,
                    NombreInstrumento = $"{m.NombreCompleto} ({(string.IsNullOrWhiteSpace(m.Instrumento) ? "Músico" : m.Instrumento)})",
                    Disponible = libre,
                    Seleccionado = libre && idsAsignados.Contains(m.Id),
                    EstadoDisponibilidad = libre ? "Disponible para este horario" : conflicto,
                    ColorFondo = libre ? Color.FromArgb("#1A1A1A") : Color.FromArgb("#3B1212"),
                    ColorTextoEstado = libre ? Colors.LightGreen : Color.FromArgb("#FF8A8A")
                });
            }

            ListaMusicos.ItemsSource = _items;
        }

        private async void OnGuardarAsignacionClicked(object sender, EventArgs e)
        {
            var alertaHost = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            int idx = PickerEvento.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count) return;

            var eventoActual = _eventos[idx];
            var idsSeleccionados = _items.Where(i => i.Disponible && i.Seleccionado).Select(i => i.MusicoId).ToList();

            await AccordoDatabaseService.GuardarAsignacionMusicosAsync(eventoActual.Id, idsSeleccionados);
            await alertaHost.DisplayAlertAsync("Convocatoria (CU7)", $"Se asignaron {idsSeleccionados.Count} músico(s) al evento #{eventoActual.Id}.", "OK");
        }
    }
}