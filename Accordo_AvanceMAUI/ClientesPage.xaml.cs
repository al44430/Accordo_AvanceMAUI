using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class ClientesPage : ContentPage
    {
        public ClientesPage()
        {
            InitializeComponent();
            CargarClientesAsync();
        }

        private async void CargarClientesAsync()
        {
            ListaClientes.ItemsSource = await AccordoDatabaseService.ObtenerClientesAsync();
        }

        private async void OnGuardarClienteClicked(object sender, EventArgs e)
        {
            var alertaHost = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
            if (string.IsNullOrWhiteSpace(EntryNombre.Text) || string.IsNullOrWhiteSpace(EntryWhatsApp.Text))
            {
                await alertaHost.DisplayAlertAsync("Validación", "Captura al menos nombre completo y WhatsApp.", "OK");
                return;
            }

            await AccordoDatabaseService.GuardarClienteAsync(new Cliente
            {
                NombreCompleto = EntryNombre.Text.Trim(),
                Telefono = EntryTelefono.Text?.Trim() ?? string.Empty,
                WhatsApp = EntryWhatsApp.Text.Trim(),
                Correo = EntryCorreo.Text?.Trim() ?? string.Empty,
                Notas = EntryNotas.Text?.Trim() ?? string.Empty
            });

            EntryNombre.Text = string.Empty;
            EntryTelefono.Text = string.Empty;
            EntryWhatsApp.Text = string.Empty;
            EntryCorreo.Text = string.Empty;
            EntryNotas.Text = string.Empty;
            CargarClientesAsync();
        }
    }
}