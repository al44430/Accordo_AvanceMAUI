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
                PickerRol.ItemsSource = new List<string> { "Admin", "Coordinador", "Musico", "Cliente" };
            else
                PickerRol.ItemsSource = new List<string> { "Coordinador", "Musico", "Cliente" };
        }

        private void OnRolCambiado(object sender, EventArgs e)
        {
            string rolElegido = PickerRol.SelectedItem?.ToString() ?? string.Empty;
            PanelVinculoMusico.IsVisible = rolElegido is "Musico" or "Admin" or "Coordinador";
            PanelVinculoCliente.IsVisible = rolElegido == "Cliente";
        }

        private void OnCrearCuentaClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryNombreCompleto.Text) ||
                string.IsNullOrWhiteSpace(EntryNombreUsuario.Text) ||
                string.IsNullOrWhiteSpace(EntryCorreo.Text) ||
                PickerRol.SelectedItem == null)
            {
                LabelResultado.TextColor = Color.FromArgb("#FF5252");
                LabelResultado.Text = "Completa todos los campos obligatorios y elige un rol.";
                return;
            }

            string pass = EntryPassTemp.Text ?? string.Empty;
            if (pass != EntryPassConfirm.Text || pass.Length < 11)
            {
                LabelResultado.TextColor = Color.FromArgb("#FF5252");
                LabelResultado.Text = "La contraseña debe coincidir y tener al menos 11 caracteres.";
                EntryPassTemp.Text = string.Empty;
                EntryPassConfirm.Text = string.Empty;
                return;
            }

            LabelResultado.TextColor = Color.FromArgb("#4ADE80");
            LabelResultado.Text = $"Cuenta creada para {EntryNombreCompleto.Text} ({PickerRol.SelectedItem}).";

            EntryNombreCompleto.Text = string.Empty;
            EntryNombreUsuario.Text = string.Empty;
            EntryCorreo.Text = string.Empty;
            EntryPassTemp.Text = string.Empty;
            EntryPassConfirm.Text = string.Empty;
        }
    }
}