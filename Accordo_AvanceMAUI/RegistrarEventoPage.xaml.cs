using System.Globalization;
using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class RegistrarEventoPage : ContentPage
    {
        private List<RecintoDb> _todosRecintos = new();
        private List<RecintoDb> _recintosFiltrados = new();
        private List<Cliente> _clientesRegistrados = new();
        private double _distanciaKm = 0;
        private int _tiempoNormalMin = 0;
        private int _tiempoPicoMin = 0;
        private bool _trasladoCalculado = false;

        public RegistrarEventoPage()
        {
            InitializeComponent();
            PickerTipoEvento.SelectedIndex = 0;
            PickerEstadoInicial.SelectedIndex = 0;
            CargarCatalogosAsync();
        }

        private async void CargarCatalogosAsync()
        {
            _clientesRegistrados = await AccordoDatabaseService.ObtenerClientesAsync();
            var opcionesClientes = new List<string> { "-- Nuevo cliente --" };
            opcionesClientes.AddRange(_clientesRegistrados.Select(c => $"{c.Id} - {c.NombreCompleto}"));
            PickerClienteExistente.ItemsSource = opcionesClientes;
            PickerClienteExistente.SelectedIndex = 0;

            _todosRecintos = await AccordoDatabaseService.ObtenerRecintosAsync();
            var municipios = new List<string> { "Todos" };
            municipios.AddRange(_todosRecintos.Select(r => r.Municipio).Distinct().OrderBy(m => m));
            PickerMunicipio.ItemsSource = municipios;
            PickerMunicipio.SelectedIndex = 0;
        }

        private void OnClienteExistenteChanged(object? sender, EventArgs e)
        {
            int idx = PickerClienteExistente.SelectedIndex;
            if (idx <= 0 || idx - 1 >= _clientesRegistrados.Count) return;

            var cli = _clientesRegistrados[idx - 1];
            EntryClienteNombre.Text = cli.NombreCompleto;
            EntryClienteWhatsApp.Text = cli.WhatsApp;
            EntryClienteTelefono.Text = cli.Telefono;
            EntryClienteCorreo.Text = cli.Correo;
        }

        private void OnMunicipioChanged(object? sender, EventArgs e)
        {
            string mun = PickerMunicipio.SelectedItem?.ToString() ?? "Todos";
            _recintosFiltrados = mun == "Todos"
                ? _todosRecintos
                : _todosRecintos.Where(r => r.Municipio == mun).ToList();

            PickerRecinto.ItemsSource = _recintosFiltrados.Select(r => r.NombreRecinto).ToList();
            if (_recintosFiltrados.Count > 0)
                PickerRecinto.SelectedIndex = 0;
        }

        private void OnRecintoChanged(object? sender, EventArgs e)
        {
            _trasladoCalculado = false;
            int idx = PickerRecinto.SelectedIndex;
            if (idx < 0 || idx >= _recintosFiltrados.Count) return;

            var r = _recintosFiltrados[idx];
            LabelDetalleRecinto.Text = $"{r.Calle} {r.NumeroExterior}, Col. {r.Colonia}, {r.Municipio}\nTel: {r.Telefono} | Contacto: {r.NombreContacto}";
        }

        private void OnCheckAlternoChanged(object? sender, CheckedChangedEventArgs e)
        {
            PanelAlterno.IsVisible = e.Value;
        }

        private void OnCalcularTrasladoClicked(object sender, EventArgs e)
        {
            LabelEstadoAgenda.Text = string.Empty;

            if (App.UbicacionBaseLat == null || App.UbicacionBaseLng == null)
            {
                LabelEstadoAgenda.TextColor = Color.FromArgb("#FF6B6B");
                LabelEstadoAgenda.Text = "Configura primero la Ubicación Base en el menú.";
                return;
            }

            int idx = PickerRecinto.SelectedIndex;
            if (idx < 0 || idx >= _recintosFiltrados.Count)
            {
                LabelEstadoAgenda.TextColor = Color.FromArgb("#FF6B6B");
                LabelEstadoAgenda.Text = "Selecciona un recinto válido.";
                return;
            }

            var recinto = _recintosFiltrados[idx];
            var resultado = EstimadorTrasladosMonterrey.CalcularTraslado(
                App.UbicacionBaseLat.Value,
                App.UbicacionBaseLng.Value,
                recinto.Latitud,
                recinto.Longitud);

            _distanciaKm = resultado.DistanciaKm;
            _tiempoNormalMin = (int)Math.Ceiling(resultado.TiempoNormalMinutos);
            _tiempoPicoMin = (int)Math.Ceiling(resultado.TiempoHoraPicoMinutos);
            _trasladoCalculado = true;

            EntryDistancia.Text = $"{resultado.DistanciaKm.ToString("F2", CultureInfo.InvariantCulture)} km";
            EntryTiempoNormal.Text = TimeSpan.FromMinutes(resultado.TiempoNormalMinutos).ToString(@"hh\:mm\:ss");
            EntryTiempoPico.Text = TimeSpan.FromMinutes(resultado.TiempoHoraPicoMinutos).ToString(@"hh\:mm\:ss");
        }

        private async void OnGuardarEventoClicked(object sender, EventArgs e)
        {
            var alertaHost = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;

            if (string.IsNullOrWhiteSpace(EntryClienteNombre.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteWhatsApp.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteTelefono.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteCorreo.Text))
            {
                await alertaHost.DisplayAlertAsync("Validación", "Completa todos los datos obligatorios del cliente principal.", "OK");
                return;
            }

            if (!_trasladoCalculado || PickerRecinto.SelectedIndex < 0)
            {
                await alertaHost.DisplayAlertAsync("Logística", "Selecciona un recinto y presiona 'Calcular Traslado' antes de guardar.", "OK");
                return;
            }

            int clienteId;
            if (PickerClienteExistente.SelectedIndex > 0)
            {
                clienteId = _clientesRegistrados[PickerClienteExistente.SelectedIndex - 1].Id;
            }
            else
            {
                var nuevoCliente = new Cliente
                {
                    NombreCompleto = EntryClienteNombre.Text.Trim(),
                    WhatsApp = EntryClienteWhatsApp.Text.Trim(),
                    Telefono = EntryClienteTelefono.Text.Trim(),
                    Correo = EntryClienteCorreo.Text.Trim(),
                    Notas = CheckAlterno.IsChecked ? $"Alterno: {EntryAlternoNombre.Text} ({EntryAlternoWhatsApp.Text})" : string.Empty
                };
                clienteId = await AccordoDatabaseService.GuardarClienteAsync(nuevoCliente);
            }

            int duracion = int.TryParse(EntryDuracion.Text, out int d) && d > 0 ? d : 60;
            DateTime fechaSeleccionada = PickerFecha.Date ?? DateTime.Today;
            TimeSpan horaSeleccionada = PickerHora.Time ?? new TimeSpan(18, 0, 0);
            DateTime fechaHoraInicio = fechaSeleccionada.Date.Add(horaSeleccionada);

            var recinto = _recintosFiltrados[PickerRecinto.SelectedIndex];
            string estadoSolicitado = PickerEstadoInicial.SelectedItem?.ToString() ?? "Cotizar";

            var evento = new Evento
            {
                ClienteId = clienteId,
                RecintoId = recinto.Id,
                TipoEvento = PickerTipoEvento.SelectedItem?.ToString() ?? "Boda Religiosa",
                FechaHoraInicio = fechaHoraInicio,
                DuracionMinutos = duracion,
                DistanciaKm = _distanciaKm,
                TiempoTrasladoMin = _tiempoPicoMin,
                ContactoAlternoNombre = CheckAlterno.IsChecked ? (EntryAlternoNombre.Text ?? string.Empty) : string.Empty,
                ContactoAlternoTelefono = CheckAlterno.IsChecked ? (EntryAlternoTelefono.Text ?? string.Empty) : string.Empty,
                ContactoAlternoWhatsApp = CheckAlterno.IsChecked ? (EntryAlternoWhatsApp.Text ?? string.Empty) : string.Empty,
                ContactoAlternoCorreo = CheckAlterno.IsChecked ? (EntryAlternoCorreo.Text ?? string.Empty) : string.Empty,
                NotasLogistica = EditorNotas.Text ?? string.Empty,
                Estatus = estadoSolicitado
            };

            var (exito, mensaje, estatusFinal) = await AccordoDatabaseService.RegistrarEventoAsync(evento);
            await alertaHost.DisplayAlertAsync("Registro de Evento (CU4)", mensaje, "Aceptar");

            if (exito)
            {
                LabelEstadoAgenda.TextColor = estatusFinal == "Borrador" ? Colors.Orange : Colors.LightGreen;
                LabelEstadoAgenda.Text = $"Guardado como: {estatusFinal}";
            }
        }
    }
}