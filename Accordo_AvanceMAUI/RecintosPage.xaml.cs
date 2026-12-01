using System.Globalization;
using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class RecintosPage : ContentPage
    {
        private List<RecintoDb> _todos = new();

        public RecintosPage()
        {
            InitializeComponent();
            CargarDatosAsync();
        }

        private async void CargarDatosAsync()
        {
            _todos = await AccordoDatabaseService.ObtenerRecintosAsync();
            var municipios = new List<string> { "Todos" };
            municipios.AddRange(_todos.Select(r => r.Municipio).Distinct().OrderBy(m => m));
            PickerFiltroMunicipio.ItemsSource = municipios;
            PickerFiltroMunicipio.SelectedIndex = 0;
            AplicarFiltro();
        }

        private void OnFiltroChanged(object? sender, EventArgs e) => AplicarFiltro();

        private void AplicarFiltro()
        {
            string mun = PickerFiltroMunicipio.SelectedItem?.ToString() ?? "Todos";
            string texto = (EntryBuscarRecinto.Text ?? string.Empty).Trim().ToLowerInvariant();

            var filtrados = _todos.Where(r =>
                (mun == "Todos" || r.Municipio == mun) &&
                (string.IsNullOrEmpty(texto) || r.NombreRecinto.ToLowerInvariant().Contains(texto) || r.Colonia.ToLowerInvariant().Contains(texto))
            ).ToList();

            ListaRecintos.ItemsSource = filtrados;
        }

        private void OnToggleFormNuevoClicked(object sender, EventArgs e)
        {
            PanelNuevoRecinto.IsVisible = !PanelNuevoRecinto.IsVisible;
        }

        private async void OnGuardarRecintoClicked(object sender, EventArgs e)
        {
            var alertaHost = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            string latTxt = (EntryNuevaLat.Text ?? string.Empty).Replace(',', '.');
            string lngTxt = (EntryNuevaLng.Text ?? string.Empty).Replace(',', '.');

            if (string.IsNullOrWhiteSpace(EntryNuevoNombre.Text) ||
                string.IsNullOrWhiteSpace(EntryNuevoCalle.Text) ||
                string.IsNullOrWhiteSpace(EntryNuevoMunicipio.Text) ||
                !double.TryParse(latTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out double lat) ||
                !double.TryParse(lngTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out double lng))
            {
                await alertaHost.DisplayAlertAsync("Validación", "Captura nombre, calle, municipio y coordenadas válidas.", "OK");
                return;
            }

            var nuevo = new RecintoDb
            {
                TipoRecinto = "Recinto",
                NombreRecinto = EntryNuevoNombre.Text.Trim(),
                Calle = EntryNuevoCalle.Text.Trim(),
                NumeroExterior = EntryNuevoNumeroExt.Text?.Trim() ?? string.Empty,
                Colonia = EntryNuevaColonia.Text?.Trim() ?? string.Empty,
                Municipio = EntryNuevoMunicipio.Text.Trim(),
                Estado = "Nuevo León",
                Latitud = lat,
                Longitud = lng,
                NombreContacto = EntryNuevoContacto.Text?.Trim() ?? string.Empty
            };

            await AccordoDatabaseService.AgregarRecintoAsync(nuevo);
            PanelNuevoRecinto.IsVisible = false;
            EntryNuevoNombre.Text = string.Empty;
            EntryNuevoCalle.Text = string.Empty;
            EntryNuevoNumeroExt.Text = string.Empty;
            EntryNuevaColonia.Text = string.Empty;
            EntryNuevoMunicipio.Text = string.Empty;
            EntryNuevaLat.Text = string.Empty;
            EntryNuevaLng.Text = string.Empty;
            EntryNuevoContacto.Text = string.Empty;
            CargarDatosAsync();
        }
    }
}