namespace Accordo_AvanceMAUI
{
    public partial class App : Application
    {
        // Estado global en memoria (Cascarón)
        public static string UsuarioActual { get; set; } = string.Empty;
        public static string RolActual { get; set; } = string.Empty;
        public static string UbicacionBaseDireccion { get; set; } = string.Empty;
        public static double? UbicacionBaseLat { get; set; } = null;
        public static double? UbicacionBaseLng { get; set; } = null;

        // Control de línea de interfaz: false = Responsivo, true = Samsung Galaxy A15
        public static bool EsModoGalaxyA15 { get; set; } = false;

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(ConstruirRaiz(new NavigationPage(new LoginPage())));
        }

        /// <summary>
        /// Envuelve cualquier página o navegación dentro del marco del Galaxy A15
        /// si el modo simulador está activo, o la devuelve directamente en modo Responsivo.
        /// </summary>
        public static Page ConstruirRaiz(Page contenido)
        {
            if (EsModoGalaxyA15)
            {
                if (Application.Current != null)
                    Application.Current.UserAppTheme = AppTheme.Dark;

                return new GalaxyA15HostPage(contenido);
            }
            else
            {
                if (Application.Current != null)
                    Application.Current.UserAppTheme = AppTheme.Light;

                return contenido;
            }
        }

        public static void CambiarRaiz(Page nuevaPagina)
        {
            if (Current?.Windows.Count > 0)
            {
                Current.Windows[0].Page = ConstruirRaiz(nuevaPagina);
            }
        }
    }
}