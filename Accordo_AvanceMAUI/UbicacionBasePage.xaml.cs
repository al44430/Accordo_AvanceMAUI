using System.Globalization;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class UbicacionBasePage : ContentPage
    {
        public UbicacionBasePage()
        {
            InitializeComponent();
            EditorDireccion.Text = App.UbicacionBaseDireccion;
            if (App.UbicacionBaseLat.HasValue)
                EntryLatitud.Text = App.UbicacionBaseLat.Value.ToString("F6", CultureInfo.InvariantCulture);
            if (App.UbicacionBaseLng.HasValue)
                EntryLongitud.Text = App.UbicacionBaseLng.Value.ToString("F6", CultureInfo.InvariantCulture);
            ActualizarEstadoVisual();
        }

        private void ActualizarEstadoVisual()
        {
            if (App.UbicacionBaseLat == null || App.UbicacionBaseLng == null)
            {
                LabelEstadoActual.TextColor = Colors.OrangeRed;
                LabelEstadoActual.Text = "Ubicación base aún no configurada.";
            }
            else
            {
                LabelEstadoActual.TextColor = Colors.LightGreen;
                LabelEstadoActual.Text = $"Actual: {App.UbicacionBaseDireccion} ({App.UbicacionBaseLat:F6}, {App.UbicacionBaseLng:F6})";
            }
        }

        private async void OnGuardarUbicacionClicked(object sender, EventArgs e)
        {
            string latTxt = (EntryLatitud.Text ?? string.Empty).Replace(',', '.');
            string lngTxt = (EntryLongitud.Text ?? string.Empty).Replace(',', '.');

            if (!double.TryParse(latTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out double lat) || lat < -90 || lat > 90 ||
                !double.TryParse(lngTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out double lng) || lng < -180 || lng > 180)
            {
                LabelMensaje.TextColor = Color.FromArgb("#FF6B6B");
                LabelMensaje.Text = "Ingresa latitud (-90 a 90) y longitud (-180 a 180) válidas.";
                return;
            }

            string direccion = string.IsNullOrWhiteSpace(EditorDireccion.Text)
                ? $"Coordenadas ({lat.ToString("F6", CultureInfo.InvariantCulture)}, {lng.ToString("F6", CultureInfo.InvariantCulture)})"
                : EditorDireccion.Text.Trim();

            await AccordoDatabaseService.GuardarUbicacionBaseAsync(direccion, lat, lng);
            ActualizarEstadoVisual();

            LabelMensaje.TextColor = Colors.LightGreen;
            LabelMensaje.Text = "Ubicación base guardada en SQLite correctamente.";
        }
    }
}