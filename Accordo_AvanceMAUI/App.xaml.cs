namespace Accordo_AvanceMAUI
{
    public partial class App : Application
    {
        public static bool ModoGalaxyA15 { get; set; } = false;
        public static bool EsModoGalaxyA15
        {
            get => ModoGalaxyA15;
            set => ModoGalaxyA15 = value;
        }

        public static int UsuarioIdActual { get; set; } = 0;
        public static string UsuarioActual { get; set; } = string.Empty;
        public static string RolActual { get; set; } = string.Empty;
        public static string UbicacionBaseDireccion { get; set; } = "Av. Benito Juárez & Av. José Silvestre Aramberri, Centro, Monterrey, Nuevo León";
        public static double? UbicacionBaseLat { get; set; } = 25.676175;
        public static double? UbicacionBaseLng { get; set; } = -100.314400;

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new LoginPage()));
        }

        public static void NavegarAPagina(Page nuevaPagina, bool esRaiz = false)
        {
            if (Current?.Windows.Count == 0) return;

            if (ModoGalaxyA15)
            {
                if (Current!.Windows[0].Page is GalaxyA15HostPage host)
                {
                    host.MostrarPagina(nuevaPagina);
                }
                else
                {
                    Current.Windows[0].Page = new GalaxyA15HostPage(nuevaPagina);
                }
            }
            else
            {
                Current!.Windows[0].Page = nuevaPagina is FlyoutPage
                    ? nuevaPagina
                    : new NavigationPage(nuevaPagina);
            }
        }

        public static void CambiarRaiz(Page nuevaPagina) => NavegarAPagina(nuevaPagina, esRaiz: true);
    }
}