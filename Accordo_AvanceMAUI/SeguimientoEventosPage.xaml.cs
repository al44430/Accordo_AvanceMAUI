using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class SeguimientoEventosPage : ContentPage
    {
        private List<Evento> _eventos = new();
        private List<RecintoDb> _recintos = new();
        private List<Cliente> _clientes = new();

        public SeguimientoEventosPage()
        {
            InitializeComponent();
            CargarDatosAsync();
        }

        private async void CargarDatosAsync()
        {
            _eventos = await AccordoDatabaseService.ObtenerEventosAsync();
            _recintos = await AccordoDatabaseService.ObtenerRecintosAsync();
            _clientes = await AccordoDatabaseService.ObtenerClientesAsync();

            PickerEventos.ItemsSource = _eventos.Select(e => $"#{e.Id} - {e.TipoEvento} [{e.Estatus}] ({e.FechaHoraInicio:dd/MM/yyyy HH:mm})").ToList();
            if (_eventos.Count > 0)
                PickerEventos.SelectedIndex = 0;
        }

        private void OnEventoSeleccionadoChanged(object? sender, EventArgs e)
        {
            int idx = PickerEventos.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count) return;

            var ev = _eventos[idx];
            var rec = _recintos.FirstOrDefault(r => r.Id == ev.RecintoId);
            var cli = _clientes.FirstOrDefault(c => c.Id == ev.ClienteId);

            LabelDetalleEvento.Text = $"Cliente: {cli?.NombreCompleto ?? "N/D"}\n" +
                                      $"Recinto: {rec?.NombreRecinto ?? "N/D"} ({rec?.Municipio})\n" +
                                      $"Fecha: {ev.FechaHoraInicio:dd/MM/yyyy HH:mm} ({ev.DuracionMinutos} min)\n" +
                                      $"Traslado: {ev.DistanciaKm:F2} km ({ev.TiempoTrasladoMin} min)\n" +
                                      $"Estatus actual: {ev.Estatus}";

            PickerNuevoEstatus.ItemsSource = ObtenerTransicionesPermitidas(ev.Estatus);
            if (PickerNuevoEstatus.ItemsSource.Count > 0)
                PickerNuevoEstatus.SelectedIndex = 0;
        }

        private static List<string> ObtenerTransicionesPermitidas(string estatusActual)
        {
            return estatusActual switch
            {
                "Borrador" => new List<string> { "Cotizar", "Programado", "Cancelado" },
                "Cotizar" => new List<string> { "Programado", "Cancelado" },
                "Programado" => new List<string> { "Confirmado", "Cancelado" },
                "Confirmado" => new List<string> { "En Curso", "Finalizado", "Suspendido", "Cancelado" },
                "En Curso" => new List<string> { "Finalizado", "Suspendido", "Cancelado" },
                "Suspendido" => new List<string> { "Programado", "Cancelado" },
                _ => new List<string>()
            };
        }

        private async void OnActualizarEstatusClicked(object sender, EventArgs e)
        {
            var alertaHost = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            int idx = PickerEventos.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count || PickerNuevoEstatus.SelectedItem == null)
            {
                await alertaHost.DisplayAlertAsync("Aviso", "Este evento ya está en un estado terminal o no elegiste estatus.", "OK");
                return;
            }

            var ev = _eventos[idx];
            string nuevo = PickerNuevoEstatus.SelectedItem.ToString() ?? ev.Estatus;

            await AccordoDatabaseService.ActualizarEstatusEventoAsync(ev.Id, nuevo);
            await alertaHost.DisplayAlertAsync("Seguimiento (CU8)", $"Evento #{ev.Id} actualizado a '{nuevo}'.", "OK");
            CargarDatosAsync();
        }
    }
}