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

            bool esAdmin = App.RolActual == "Admin";
            bool esCoord = App.RolActual == "Coordinador";
            bool esMusico = App.RolActual == "Músico" || App.RolActual == "Musico";

            BtnAgendarEvento.IsVisible = esCoord;
            BtnSeguimiento.IsVisible = esCoord;
            BtnAsignarMusicos.IsVisible = esCoord;
            BtnRecintos.IsVisible = esAdmin || esCoord;
            BtnClientes.IsVisible = esCoord;
            BtnNuevoUsuario.IsVisible = esAdmin || esCoord;
            BtnUbicacionBase.IsVisible = esAdmin || esCoord;
            BtnMisEventos.IsVisible = esMusico;
            BtnChatEvento.IsVisible = true;
            BtnReportes.IsVisible = esAdmin || esCoord;

            if (esAdmin)
                Detail = new NavigationPage(new NuevoUsuarioPage());
            else if (esCoord)
                Detail = new NavigationPage(new RegistrarEventoPage());
            else if (esMusico)
                Detail = new NavigationPage(new MisEventosPage());
            else
                Detail = new NavigationPage(new ChatEventoPage());
        }

        private void NavegarDetalle(Page pagina)
        {
            Detail = new NavigationPage(pagina);
            IsPresented = false;
        }

        private void OnAgendarEventoClicked(object sender, EventArgs e) => NavegarDetalle(new RegistrarEventoPage());
        private void OnSeguimientoClicked(object sender, EventArgs e) => NavegarDetalle(new SeguimientoEventosPage());
        private void OnAsignarMusicosClicked(object sender, EventArgs e) => NavegarDetalle(new AsignarMusicosPage());
        private void OnRecintosClicked(object sender, EventArgs e) => NavegarDetalle(new RecintosPage());
        private void OnClientesClicked(object sender, EventArgs e) => NavegarDetalle(new ClientesPage());
        private void OnNuevoUsuarioClicked(object sender, EventArgs e) => NavegarDetalle(new NuevoUsuarioPage());
        private void OnUbicacionBaseClicked(object sender, EventArgs e) => NavegarDetalle(new UbicacionBasePage());
        private void OnMisEventosClicked(object sender, EventArgs e) => NavegarDetalle(new MisEventosPage());
        private void OnChatEventoClicked(object sender, EventArgs e) => NavegarDetalle(new ChatEventoPage());
        private void OnReportesClicked(object sender, EventArgs e) => NavegarDetalle(new ReportesPage());

        private void OnCambiarAGalaxyClicked(object sender, EventArgs e)
        {
            App.ModoGalaxyA15 = true;
            App.NavegarAPagina(new AppFlyoutPage(), esRaiz: true);
        }

        private void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            App.UsuarioIdActual = 0;
            App.UsuarioActual = string.Empty;
            App.RolActual = string.Empty;
            App.NavegarAPagina(new LoginPage(), esRaiz: true);
        }
    }
}