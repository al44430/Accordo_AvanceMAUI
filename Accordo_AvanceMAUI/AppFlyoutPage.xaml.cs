namespace Accordo_AvanceMAUI
{
    public partial class AppFlyoutPage : FlyoutPage
    {
        public AppFlyoutPage()
        {
            InitializeComponent();
            ConfigurarPorRol();
        }

        private void ConfigurarPorRol()
        {
            LabelUsuarioRol.Text = $"Usuario: {App.UsuarioActual} ({App.RolActual})";

            switch (App.RolActual)
            {
                case "Admin":
                    BtnAgendarEvento.IsVisible = false;
                    BtnNuevoUsuario.IsVisible = true;
                    BtnUbicacionBase.IsVisible = true;
                    Detail = new NavigationPage(new NuevoUsuarioPage());
                    break;

                case "Coordinador":
                    BtnAgendarEvento.IsVisible = true;
                    BtnNuevoUsuario.IsVisible = true;
                    BtnUbicacionBase.IsVisible = true;
                    Detail = new NavigationPage(new RegistrarEventoPage());
                    break;

                case "Musico":
                case "Cliente":
                    BtnAgendarEvento.IsVisible = false;
                    BtnNuevoUsuario.IsVisible = false;
                    BtnUbicacionBase.IsVisible = false;
                    BtnMisEventos.IsVisible = true;
                    Detail = new NavigationPage(CrearPaginaMisEventos());
                    break;
            }
        }

        private ContentPage CrearPaginaMisEventos()
        {
            return new ContentPage
            {
                Title = "Mis Eventos",
                BackgroundColor = App.EsModoGalaxyA15 ? Colors.Black : Colors.White,
                Content = new VerticalStackLayout
                {
                    Padding = 20,
                    Spacing = 15,
                    Children =
                    {
                        new Label
                        {
                            Text = $"Panel de {App.RolActual}: Mis Eventos",
                            FontSize = 20,
                            FontAttributes = FontAttributes.Bold,
                            TextColor = App.EsModoGalaxyA15 ? Colors.White : Colors.Black
                        },
                        new Label
                        {
                            Text = "Aquí se mostrarán los eventos asignados, repertorio y chat.",
                            TextColor = Colors.Gray
                        }
                    }
                }
            };
        }

        private void OnAgendarEventoClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new RegistrarEventoPage());
            IsPresented = false;
        }

        private void OnNuevoUsuarioClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new NuevoUsuarioPage());
            IsPresented = false;
        }

        private void OnUbicacionBaseClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(new UbicacionBasePage());
            IsPresented = false;
        }

        private void OnMisEventosClicked(object sender, EventArgs e)
        {
            Detail = new NavigationPage(CrearPaginaMisEventos());
            IsPresented = false;
        }

        private void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            App.UsuarioActual = string.Empty;
            App.RolActual = string.Empty;
            App.CambiarRaiz(new NavigationPage(new LoginPage()));
        }
    }
}