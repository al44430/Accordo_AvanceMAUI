using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class CambiarPasswordPage : ContentPage
    {
        private readonly string _passwordTemporal;

        public CambiarPasswordPage(string passwordTemporal)
        {
            InitializeComponent();
            _passwordTemporal = passwordTemporal;
        }

        private async void OnGuardarPasswordClicked(object? sender, EventArgs e)
        {
            string nueva = EntryNuevaPassword.Text ?? string.Empty;
            string confirmacion = EntryConfirmarPassword.Text ?? string.Empty;

            if (nueva != confirmacion)
            {
                LabelErrores.Text = "Las contraseñas no coinciden.";
                return;
            }

            if (nueva == _passwordTemporal)
            {
                LabelErrores.Text = "La nueva contraseña debe ser distinta de la temporal.";
                return;
            }

            if (nueva.Length < 11 ||
                !nueva.Any(char.IsUpper) ||
                !nueva.Any(char.IsLower) ||
                !nueva.Any(char.IsDigit) ||
                !nueva.Any(c => !char.IsLetterOrDigit(c)))
            {
                LabelErrores.Text = "Debe tener al menos 11 caracteres, mayúscula, minúscula, número y carácter especial.";
                return;
            }

            await AccordoDatabaseService.ActualizarPasswordAsync(App.UsuarioIdActual, nueva);
            App.NavegarAPagina(new AppFlyoutPage(), esRaiz: true);
        }
    }
}