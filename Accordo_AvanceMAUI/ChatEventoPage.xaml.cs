using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class ChatEventoPage : ContentPage
    {
        private List<Evento> _eventos = new();

        public ChatEventoPage()
        {
            InitializeComponent();
            CargarEventosAsync();
        }

        private async void CargarEventosAsync()
        {
            _eventos = await AccordoDatabaseService.ObtenerEventosAsync();
            PickerEventosChat.ItemsSource = _eventos.Select(e => $"#{e.Id} - {e.TipoEvento} ({e.FechaHoraInicio:dd/MM/yyyy})").ToList();
            if (_eventos.Count > 0)
                PickerEventosChat.SelectedIndex = 0;
        }

        private async void OnEventoChatCambiado(object? sender, EventArgs e)
        {
            await RefrescarMensajesAsync();
        }

        private async Task RefrescarMensajesAsync()
        {
            int idx = PickerEventosChat.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count) return;

            var mensajes = await AccordoDatabaseService.ObtenerMensajesEventoAsync(_eventos[idx].Id);
            ListaMensajes.ItemsSource = mensajes;
        }

        private async void OnEnviarMensajeClicked(object sender, EventArgs e)
        {
            int idx = PickerEventosChat.SelectedIndex;
            if (idx < 0 || idx >= _eventos.Count || string.IsNullOrWhiteSpace(EntryMensaje.Text)) return;

            await AccordoDatabaseService.EnviarMensajeEventoAsync(new MensajeEvento
            {
                EventoId = _eventos[idx].Id,
                AutorRol = $"{App.UsuarioActual} ({App.RolActual})",
                Contenido = EntryMensaje.Text.Trim(),
                FechaEnvio = DateTime.Now
            });

            EntryMensaje.Text = string.Empty;
            await RefrescarMensajesAsync();
        }
    }
}