namespace Accordo_AvanceMAUI
{
    public partial class RegistrarEventoPage : ContentPage
    {
        private bool _trasladoCalculado = false;

        public RegistrarEventoPage()
        {
            InitializeComponent();
            PickerTipoEvento.SelectedIndex = 0;
            PickerRecinto.SelectedIndex = 0;
            LabelAvisoBase.IsVisible = App.UbicacionBaseLat == null;
        }

        private void OnCheckAlternoChanged(object sender, CheckedChangedEventArgs e)
        {
            PanelAlterno.IsVisible = e.Value;
        }

        private void OnCalcularTrasladoClicked(object sender, EventArgs e)
        {
            if (App.UbicacionBaseLat == null)
            {
                LabelEstadoAgenda.TextColor = Color.FromArgb("#FF5252");
                LabelEstadoAgenda.Text = "Error: Primero debes configurar la Ubicación Base.";
                return;
            }

            int indice = PickerRecinto.SelectedIndex;
            double km = (indice + 1) * 8.5;
            int min = (indice + 1) * 14;

            EntryDistancia.Text = $"{km:F2} km";
            EntryTiempo.Text = $"{min} min";
            _trasladoCalculado = true;

            LabelEstadoAgenda.TextColor = Color.FromArgb("#4ADE80");
            LabelEstadoAgenda.Text = "Sin conflictos de agenda. Listo para guardar.";
        }

        private async void OnGuardarEventoClicked(object sender, EventArgs e)
        {
            if (App.UbicacionBaseLat == null)
            {
                await DisplayAlert("Aviso", "Configura primero la Ubicación Base del ensamble.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EntryClienteNombre.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteWhatsApp.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteTelefono.Text) ||
                string.IsNullOrWhiteSpace(EntryClienteCorreo.Text))
            {
                await DisplayAlert("Validación", "Completa todos los datos obligatorios del cliente principal.", "OK");
                return;
            }

            if (!_trasladoCalculado)
            {
                await DisplayAlert("Logística", "Presiona 'Calcular Traslado' antes de guardar el evento.", "OK");
                return;
            }

            string resumen = $"Tipo: {PickerTipoEvento.SelectedItem}\n" +
                             $"Recinto: {PickerRecinto.SelectedItem}\n" +
                             $"Cliente: {EntryClienteNombre.Text}\n" +
                             $"Fecha: {PickerFecha.Date:dd/MM/yyyy} {PickerHora.Time:hh\\:mm}\n" +
                             $"Traslado: {EntryDistancia.Text} ({EntryTiempo.Text})\n" +
                             $"Estado: Borrador";

            await DisplayAlert("Evento Registrado (CU4)", resumen, "Aceptar");
        }
    }
}