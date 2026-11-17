namespace Accordo_AvanceMAUI
{
    public partial class LoginPage : ContentPage
    {
        private bool _inicializando = true;

        public LoginPage()
        {
            InitializeComponent();
            PickerRolPrueba.SelectedIndex = 0;

            RadioGalaxyA15.IsChecked = App.EsModoGalaxyA15;
            RadioResponsivo.IsChecked = !App.EsModoGalaxyA15;
            _inicializando = false;
        }

        private void OnModoInterfazChanged(object sender, CheckedChangedEventArgs e)
        {
            if (_inicializando || !e.Value) return;

            bool nuevoModoA15 = sender == RadioGalaxyA15;
            if (App.EsModoGalaxyA15 == nuevoModoA15) return;

            App.EsModoGalaxyA15 = nuevoModoA15;
            App.CambiarRaiz(new NavigationPage(new LoginPage()));
        }

        private async void OnIngresarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryUsuario.Text) || string.IsNullOrWhiteSpace(EntryPassword.Text))
            {
                LabelMensaje.Text = "Captura tu usuario o correo y tu contraseña.";
                EntryUsuario.Text = string.Empty;
                EntryPassword.Text = string.Empty;
                return;
            }

            App.UsuarioActual = EntryUsuario.Text.Trim();
            App.RolActual = PickerRolPrueba.SelectedItem?.ToString() ?? "Coordinador";

            if (CheckPrimerIngreso.IsChecked)
            {
                if (App.EsModoGalaxyA15)
                {
                    App.CambiarRaiz(new CambiarPasswordPage(EntryPassword.Text));
                }
                else
                {
                    await Navigation.PushAsync(new CambiarPasswordPage(EntryPassword.Text));
                }
                return;
            }

            App.CambiarRaiz(new AppFlyoutPage());
        }
    }
}