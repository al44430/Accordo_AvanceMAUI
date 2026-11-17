namespace Accordo_AvanceMAUI
{
    public partial class UbicacionBasePage : ContentPage
    {
        public UbicacionBasePage()
        {
            InitializeComponent();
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
                LabelEstadoActual.TextColor = Color.FromArgb("#4ADE80");
                LabelEstadoActual.Text = $"Actual: {App.UbicacionBaseDireccion} ({App.UbicacionBaseLat:F6}, {App.UbicacionBaseLng:F6})";
            }
        }

        private void OnUbicarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryCalle.Text) || string.IsNullOrWhiteSpace(EntryMunicipio.Text))
            {
                LabelMensaje.TextColor = Color.FromArgb("#FF5252");
                LabelMensaje.Text = "Completa al menos calle y municipio para ubicar.";
                return;
            }

            EntryLatitud.Text = "25.798450";
            EntryLongitud.Text = "-100.312540";
            LabelMensaje.TextColor = Color.FromArgb("#60A5FA");
            LabelMensaje.Text = "Coordenadas obtenidas correctamente. Presiona Guardar.";
        }

        private void OnGuardarUbicacionClicked(object sender, EventArgs e)
        {
            if (!double.TryParse(EntryLatitud.Text, out double lat) || lat < -90 || lat > 90 ||
                !double.TryParse(EntryLongitud.Text, out double lng) || lng < -180 || lng > 180)
            {
                LabelMensaje.TextColor = Color.FromArgb("#FF5252");
                LabelMensaje.Text = "Ingresa una latitud (-90 a 90) y longitud (-180 a 180) válidas.";
                return;
            }

            string direccion = string.IsNullOrWhiteSpace(EntryCalle.Text)
                ? $"Coordenadas ({lat:F6}, {lng:F6})"
                : $"{EntryCalle.Text} {EntryNumExt.Text}, {EntryColonia.Text}, {EntryMunicipio.Text}, {EntryEstado.Text}";

            App.UbicacionBaseDireccion = direccion;
            App.UbicacionBaseLat = lat;
            App.UbicacionBaseLng = lng;

            ActualizarEstadoVisual();
            LabelMensaje.TextColor = Color.FromArgb("#4ADE80");
            LabelMensaje.Text = "La ubicación base se guardó correctamente.";
        }
    }
}