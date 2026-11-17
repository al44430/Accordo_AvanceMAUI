namespace Accordo_AvanceMAUI
{
    public partial class GalaxyA15HostPage : ContentPage
    {
        // Dimensiones lógicas base del Samsung Galaxy A15 (411x891 dp + biseles)
        private const double BasePhoneWidth = 427.0;
        private const double BasePhoneHeight = 907.0;

        public GalaxyA15HostPage(Page paginaInterna)
        {
            InitializeComponent();
            AppViewport.Content = (paginaInterna as ContentPage)?.Content
                                  ?? CrearVistaNavegable(paginaInterna);
        }

        private View CrearVistaNavegable(Page pagina)
        {
            // Permite que NavigationPage o FlyoutPage vivan dentro del marco A15
            if (pagina is NavigationPage nav && nav.CurrentPage is ContentPage cp)
            {
                return cp.Content;
            }
            if (pagina is FlyoutPage fp)
            {
                return new SimuladorFlyoutWrapper(fp);
            }
            return new Label { Text = "Cargando vista...", TextColor = Colors.White };
        }

        private void OnHostSizeChanged(object sender, EventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            // Margen de seguridad para la etiqueta superior de la expo
            double availableWidth = Width - 24;
            double availableHeight = Height - 44;

            double scaleX = availableWidth / BasePhoneWidth;
            double scaleY = availableHeight / BasePhoneHeight;
            double scale = Math.Min(scaleX, scaleY);

            // Evita agrandar más de 1.15x en monitores muy grandes y ajusta en tablets
            PhoneContainer.Scale = Math.Min(scale, 1.15);
        }
    }

    /// <summary>
    /// Adaptador ligero para desplegar el menú lateral y detalle dentro del marco A15
    /// </summary>
    public class SimuladorFlyoutWrapper : Grid
    {
        private readonly FlyoutPage _flyoutPage;
        private readonly Grid _drawerOverlay;
        private readonly ContentView _detailHost;

        public SimuladorFlyoutWrapper(FlyoutPage flyoutPage)
        {
            _flyoutPage = flyoutPage;
            BackgroundColor = Colors.Black;
            RowDefinitions.Add(new RowDefinition { Height = 48 });
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });

            // Barra superior estilo One UI Dark
            var topBar = new Grid
            {
                BackgroundColor = Color.FromArgb("#0D0F14"),
                Padding = new Thickness(12, 0),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            var btnMenu = new Button
            {
                Text = "☰ Menú",
                BackgroundColor = Color.FromArgb("#1F2430"),
                TextColor = Colors.White,
                FontSize = 13,
                HeightRequest = 36,
                Padding = new Thickness(10, 0)
            };

            var lblTitulo = new Label
            {
                Text = "Accordo · Galaxy A15",
                TextColor = Colors.White,
                FontAttributes = FontAttributes.Bold,
                FontSize = 16,
                VerticalOptions = VerticalOptions.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };

            topBar.Add(btnMenu, 0, 0);
            topBar.Add(lblTitulo, 1, 0);
            Add(topBar, 0, 0);

            _detailHost = new ContentView { BackgroundColor = Colors.Black };
            Add(_detailHost, 0, 1);

            // Panel lateral superpuesto
            _drawerOverlay = new Grid
            {
                BackgroundColor = Color.FromArgb("#CC000000"),
                IsVisible = false,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = 250 },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            if (_flyoutPage.Flyout is ContentPage menuPage)
            {
                menuPage.BackgroundColor = Color.FromArgb("#111318");
                _drawerOverlay.Add(menuPage.Content, 0, 0);
            }

            var tapCerrar = new TapGestureRecognizer();
            tapCerrar.Tapped += (s, e) => _drawerOverlay.IsVisible = false;
            var zonaVacia = new BoxView { Color = Colors.Transparent };
            zonaVacia.GestureRecognizers.Add(tapCerrar);
            _drawerOverlay.Add(zonaVacia, 1, 0);

            Add(_drawerOverlay, 0, 1);

            btnMenu.Clicked += (s, e) => _drawerOverlay.IsVisible = !_drawerOverlay.IsVisible;

            _flyoutPage.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(FlyoutPage.Detail))
                {
                    ActualizarDetalle();
                }
                else if (e.PropertyName == nameof(FlyoutPage.IsPresented))
                {
                    _drawerOverlay.IsVisible = _flyoutPage.IsPresented;
                }
            };

            ActualizarDetalle();
        }

        private void ActualizarDetalle()
        {
            if (_flyoutPage.Detail is NavigationPage nav && nav.CurrentPage is ContentPage cp)
            {
                cp.BackgroundColor = Colors.Black;
                _detailHost.Content = cp.Content;
            }
            else if (_flyoutPage.Detail is ContentPage directCp)
            {
                directCp.BackgroundColor = Colors.Black;
                _detailHost.Content = directCp.Content;
            }
        }
    }
}