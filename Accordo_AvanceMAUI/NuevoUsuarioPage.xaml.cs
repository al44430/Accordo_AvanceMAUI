using Accordo_AvanceMAUI.Models;
using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class NuevoUsuarioPage : ContentPage
    {
        public NuevoUsuarioPage()
        {
            InitializeComponent();
            CargarRolesDisponibles();
        }

        private void CargarRolesDisponibles()
        {
            if (App.RolActual == "Admin")
                PickerRol.ItemsSource = new List<string> { "Admin", "Coordinador", "Músico", "Cliente" };
            else
                PickerRol.ItemsSource = new List<string> { "Coordinador", "Músico", "Cliente" };
        }

        private async void OnCrearCuentaClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(EntryNombreUsuario.Text) ||
                string.IsNullOrWhiteSpace(EntryCorreo.Text) ||
                string.IsNullOrWhiteSpace(EntryTelefono.Text) ||
                string.IsNullOrWhiteSpace(EntryWhatsApp.Text) ||
                PickerRol.SelectedItem == null)
            {
                LabelResultado.TextColor = Color.FromArgb("#FF6B6B");
                LabelResultado.Text = "Completa todos los campos obligatorios (incluyendo Teléfono y WhatsApp) y elige un rol.";
                return;
            }

            string pass = EntryPassTemp.Text ?? string.Empty;
            if (pass != EntryPassConfirm.Text || pass.Length < 11)
            {
                LabelResultado.TextColor = Color.FromArgb("#FF6B6B");
                LabelResultado.Text = "La contraseña debe coincidir y tener al menos 11 caracteres.";
                return;
            }

            var nuevo = new Usuario
            {
                NombreCompleto = EntryNombreCompleto.Text.Trim(),
                NombreUsuario = EntryNombreUsuario.Text.Trim(),
                Correo = EntryCorreo.Text.Trim(),
                Telefono = EntryTelefono.Text.Trim(),
                WhatsApp = EntryWhatsApp.Text.Trim(),
                Rol = PickerRol.SelectedItem.ToString() ?? "Músico",
                Instrumento = string.Empty,
                PasswordHash = pass,
                DebeCambiarPassword = true,
                Activo = true
            };

            var (exito, mensaje) = await AccordoDatabaseService.CrearUsuarioAsync(nuevo);
            LabelResultado.TextColor = exito ? Colors.LightGreen : Color.FromArgb("#FF6B6B");
            LabelResultado.Text = mensaje;

            if (exito)
            {
                EntryNombreCompleto.Text = string.Empty;
                EntryNombreUsuario.Text = string.Empty;
                EntryCorreo.Text = string.Empty;
                EntryTelefono.Text = string.Empty;
                EntryWhatsApp.Text = string.Empty;
                EntryPassTemp.Text = string.Empty;
                EntryPassConfirm.Text = string.Empty;
            }
        }
    }
}