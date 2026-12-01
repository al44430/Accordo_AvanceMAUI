using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            if (App.ModoGalaxyA15)
                RadioGalaxyA15.IsChecked = true;
            else
                RadioResponsivo.IsChecked = true;
        }

        private void OnModoVisualChanged(object? sender, CheckedChangedEventArgs e)
        {
            if (!e.Value) return;
            bool nuevoModo = RadioGalaxyA15.IsChecked;
            if (App.ModoGalaxyA15 != nuevoModo)
            {
                App.ModoGalaxyA15 = nuevoModo;
                App.NavegarAPagina(new LoginPage(), esRaiz: true);
            }
        }

        private async void OnIngresarClicked(object? sender, EventArgs e)
        {
            LabelMensaje.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(EntryUsuario.Text) || string.IsNullOrWhiteSpace(EntryPassword.Text))
            {
                LabelMensaje.Text = "Captura tu usuario o correo y tu contraseña.";
                return;
            }

            var usuario = await AccordoDatabaseService.ValidarLoginAsync(EntryUsuario.Text.Trim(), EntryPassword.Text);
            if (usuario == null)
            {
                LabelMensaje.Text = "Credenciales inválidas o cuenta inactiva.";
                EntryPassword.Text = string.Empty;
                return;
            }

            App.UsuarioIdActual = usuario.Id;
            App.UsuarioActual = usuario.NombreCompleto;
            App.RolActual = usuario.Rol;

            if (usuario.DebeCambiarPassword)
            {
                App.NavegarAPagina(new CambiarPasswordPage(EntryPassword.Text), esRaiz: false);
                return;
            }

            App.NavegarAPagina(new AppFlyoutPage(), esRaiz: true);
        }
    }
}