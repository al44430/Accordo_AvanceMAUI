using Microsoft.Maui.Controls.Shapes;

namespace Accordo_AvanceMAUI
{
    public partial class GalaxyA15HostPage : ContentPage
    {
        private readonly Grid _rootViewport;
        private readonly Grid _phoneRig;
        private readonly ContentView _screenHost;
        private readonly Grid _simDrawerOverlay;
        private readonly Label _labelSimUsuarioRol;

        private readonly Button _btnAgendar;
        private readonly Button _btnSeguimiento;
        private readonly Button _btnAsignarMusicos;
        private readonly Button _btnRecintos;
        private readonly Button _btnClientes;
        private readonly Button _btnUsuario;
        private readonly Button _btnUbicacion;
        private readonly Button _btnMisEventos;
        private readonly Button _btnChat;
        private readonly Button _btnReportes;

        public GalaxyA15HostPage() : this(new LoginPage()) { }

        public GalaxyA15HostPage(Page paginaInicial)
        {
            NavigationPage.SetHasNavigationBar(this, false);
            BackgroundColor = Color.FromArgb("#0F2B1D");

            _rootViewport = new Grid();
            _rootViewport.SizeChanged += OnViewportSizeChanged;

            _phoneRig = new Grid
            {
                WidthRequest = 431,
                HeightRequest = 911,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            _phoneRig.Add(new BoxView { Color = Color.FromArgb("#2C2C2E"), WidthRequest = 4, HeightRequest = 75, CornerRadius = 2, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(0, 165, 6, 0) });
            _phoneRig.Add(new BoxView { Color = Color.FromArgb("#2C2C2E"), WidthRequest = 4, HeightRequest = 45, CornerRadius = 2, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Start, Margin = new Thickness(0, 260, 6, 0) });

            var barraEstado = new Grid
            {
                Padding = new Thickness(18, 0),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            barraEstado.Add(new Label { Text = "12:30", TextColor = Colors.White, FontSize = 12, FontAttributes = FontAttributes.Bold, VerticalOptions = LayoutOptions.Center }, 0, 0);
            barraEstado.Add(new BoxView { WidthRequest = 24, HeightRequest = 22, CornerRadius = 11, Color = Color.FromArgb("#0A0A0C"), VerticalOptions = LayoutOptions.Start }, 1, 0);
            barraEstado.Add(new Label { Text = "5G  100%", TextColor = Colors.White, FontSize = 11, HorizontalOptions = LayoutOptions.End, VerticalOptions = LayoutOptions.Center }, 2, 0);

            _screenHost = new ContentView { BackgroundColor = Color.FromArgb("#0F2B1D") };
            _labelSimUsuarioRol = new Label { FontSize = 12, TextColor = Color.FromArgb("#CCCCCC") };

            _btnAgendar = CrearBotonMenu("Agendar Evento (CU4)", () => new RegistrarEventoPage());
            _btnSeguimiento = CrearBotonMenu("Seguimiento (CU8)", () => new SeguimientoEventosPage());
            _btnAsignarMusicos = CrearBotonMenu("Asignar Músicos (CU7)", () => new AsignarMusicosPage());
            _btnRecintos = CrearBotonMenu("Recintos (CU5)", () => new RecintosPage());
            _btnClientes = CrearBotonMenu("Clientes (CU6)", () => new ClientesPage());
            _btnUsuario = CrearBotonMenu("Nuevo Usuario (CU2)", () => new NuevoUsuarioPage());
            _btnUbicacion = CrearBotonMenu("Ubicación Base (CU3)", () => new UbicacionBasePage());
            _btnMisEventos = CrearBotonMenu("Mis Eventos (CU9)", () => new MisEventosPage());
            _btnChat = CrearBotonMenu("Chat Evento (CU10)", () => new ChatEventoPage());
            _btnReportes = CrearBotonMenu("Reportes (CU11)", () => new ReportesPage());

            var btnCambiarResponsivo = new Button
            {
                Text = "Modo Responsivo",
                BackgroundColor = Color.FromArgb("#333333"),
                TextColor = Colors.White,
                FontSize = 12,
                Margin = new Thickness(0, 8, 0, 0)
            };
            btnCambiarResponsivo.Clicked += (_, _) =>
            {
                App.ModoGalaxyA15 = false;
                App.NavegarAPagina(new AppFlyoutPage(), esRaiz: true);
            };

            var btnCerrarSesion = new Button
            {
                Text = "Cerrar Sesión",
                BackgroundColor = Color.FromArgb("#B00020"),
                TextColor = Colors.White,
                FontSize = 12
            };
            btnCerrarSesion.Clicked += (_, _) =>
            {
                App.UsuarioIdActual = 0;
                App.UsuarioActual = string.Empty;
                App.RolActual = string.Empty;
                App.NavegarAPagina(new LoginPage(), esRaiz: true);
            };

            var panelMenu = new ScrollView
            {
                BackgroundColor = Color.FromArgb("#0A1E14"),
                Content = new VerticalStackLayout
                {
                    Padding = 14,
                    Spacing = 8,
                    Children =
                    {
                        new Label { Text = "Accordo", FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#C5A059") },
                        _labelSimUsuarioRol,
                        _btnAgendar, _btnSeguimiento, _btnAsignarMusicos,
                        _btnRecintos, _btnClientes, _btnUsuario, _btnUbicacion,
                        _btnMisEventos, _btnChat, _btnReportes,
                        btnCambiarResponsivo, btnCerrarSesion
                    }
                }
            };

            var fondoOscuroMenu = new BoxView { Color = Color.FromArgb("#80000000") };
            var tapCerrar = new TapGestureRecognizer();
            tapCerrar.Tapped += (_, _) => _simDrawerOverlay.IsVisible = false;
            fondoOscuroMenu.GestureRecognizers.Add(tapCerrar);

            _simDrawerOverlay = new Grid
            {
                IsVisible = false,
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = 240 },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            _simDrawerOverlay.Add(panelMenu, 0, 0);
            _simDrawerOverlay.Add(fondoOscuroMenu, 1, 0);

            var areaPantalla = new Grid();
            areaPantalla.Add(_screenHost);
            areaPantalla.Add(_simDrawerOverlay);

            var barraGestos = new BoxView { WidthRequest = 120, HeightRequest = 4, CornerRadius = 2, Color = Color.FromArgb("#666666"), HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };

            var layoutInterno = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 34 },
                    new RowDefinition { Height = GridLength.Star },
                    new RowDefinition { Height = 22 }
                }
            };
            layoutInterno.Add(barraEstado, 0, 0);
            layoutInterno.Add(areaPantalla, 0, 1);
            layoutInterno.Add(barraGestos, 0, 2);

            var pantallaAmoled = new Border
            {
                Margin = 7,
                BackgroundColor = Color.FromArgb("#0F2B1D"),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 35 },
                Content = layoutInterno
            };

            var chasisA15 = new Border
            {
                Margin = 10,
                BackgroundColor = Color.FromArgb("#0A0A0C"),
                Stroke = Color.FromArgb("#3A3A3C"),
                StrokeThickness = 3,
                StrokeShape = new RoundRectangle { CornerRadius = 42 },
                Content = pantallaAmoled
            };

            _phoneRig.Add(chasisA15);
            _rootViewport.Add(_phoneRig);
            Content = _rootViewport;

            MostrarPagina(paginaInicial);
        }

        private Button CrearBotonMenu(string texto, Func<ContentPage> fabricaPagina)
        {
            var btn = new Button
            {
                Text = texto,
                BackgroundColor = Color.FromArgb("#C5A059"),
                TextColor = Colors.White,
                FontSize = 12,
                Padding = new Thickness(8, 6)
            };
            btn.Clicked += (_, _) =>
            {
                MontarContenidoConBotonMenu(fabricaPagina());
                _simDrawerOverlay.IsVisible = false;
            };
            return btn;
        }

        public void MostrarPagina(Page pagina)
        {
            _simDrawerOverlay.IsVisible = false;

            if (pagina is FlyoutPage flyout)
            {
                ConfigurarMenuPorRol();
                if (flyout.Detail is NavigationPage nav && nav.CurrentPage is ContentPage cpDetalle)
                    MontarContenidoConBotonMenu(cpDetalle);
                else if (flyout.Detail is ContentPage cpDirecto)
                    MontarContenidoConBotonMenu(cpDirecto);
                return;
            }

            if (pagina is NavigationPage navPage && navPage.CurrentPage is ContentPage cpNav)
            {
                MontarContenido(cpNav, mostrarBotonMenu: !string.IsNullOrEmpty(App.RolActual));
                return;
            }

            if (pagina is ContentPage contentPage)
                MontarContenido(contentPage, mostrarBotonMenu: !string.IsNullOrEmpty(App.RolActual));
        }

        private void MontarContenidoConBotonMenu(ContentPage pagina)
        {
            ConfigurarMenuPorRol();
            MontarContenido(pagina, mostrarBotonMenu: true);
        }
        private void MontarContenido(ContentPage pagina, bool mostrarBotonMenu)
        {
            View? contenidoOriginal = pagina.Content;
            if (contenidoOriginal == null) return;
            pagina.Content = null;
            contenidoOriginal.BackgroundColor = Color.FromArgb("#0F2B1D");
            if (!mostrarBotonMenu)
            {
                _screenHost.Content = contenidoOriginal;
                return;
            }
            var barraSuperior = new Grid
            {
                BackgroundColor = Color.FromArgb("#0A1E14"),
                Padding = new Thickness(12, 8),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };
            var btnHamburguesa = new Button
            {
                Text = "☰",
                FontSize = 18,
                BackgroundColor = Color.FromArgb("#C5A059"),
                TextColor = Colors.White,
                Padding = new Thickness(10, 2),
                HeightRequest = 36
            };
            btnHamburguesa.Clicked += (_, _) => _simDrawerOverlay.IsVisible = !_simDrawerOverlay.IsVisible;
            var lblTitulo = new Label
            {
                Text = pagina.Title ?? "Accordo",
                TextColor = Colors.White,
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };
            barraSuperior.Add(btnHamburguesa, 0, 0);
            barraSuperior.Add(lblTitulo, 1, 0);
            var contenedor = new Grid
            {
                BackgroundColor = Color.FromArgb("#0F2B1D"),
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Star }
                }
            };
            contenedor.Add(barraSuperior, 0, 0);
            contenedor.Add(contenidoOriginal, 0, 1);
            _screenHost.Content = contenedor;
        }
        private void ConfigurarMenuPorRol()
        {
            _labelSimUsuarioRol.Text = $"{App.UsuarioActual} ({App.RolActual})";
            bool esAdmin = App.RolActual == "Admin";
            bool esCoord = App.RolActual == "Coordinador";
            bool esMusico = App.RolActual == "Músico" || App.RolActual == "Musico";
            _btnAgendar.IsVisible = esCoord;
            _btnSeguimiento.IsVisible = esCoord;
            _btnAsignarMusicos.IsVisible = esCoord;
            _btnRecintos.IsVisible = esAdmin || esCoord;
            _btnClientes.IsVisible = esCoord;
            _btnUsuario.IsVisible = esAdmin || esCoord;
            _btnUbicacion.IsVisible = esAdmin || esCoord;
            _btnMisEventos.IsVisible = esMusico;
            _btnChat.IsVisible = true;
            _btnReportes.IsVisible = esAdmin || esCoord;
        }
        private void OnViewportSizeChanged(object? sender, EventArgs e)
        {
            if (_rootViewport.Width <= 0 || _rootViewport.Height <= 0) return;
            double margen = 24;
            double escalaX = (_rootViewport.Width - margen) / 431.0;
            double escalaY = (_rootViewport.Height - margen) / 911.0;
            double escala = Math.Min(escalaX, escalaY);
            if (escala > 0)
                _phoneRig.Scale = escala;
        }
    }
}