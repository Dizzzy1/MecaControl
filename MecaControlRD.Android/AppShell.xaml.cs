
using MecaControlRD.Android.Pages;

namespace MecaControlRD.Android
{
    public partial class AppShell : ContentPage
    {
        private readonly MainPage mainPage;
        private readonly ClientesPage clientesPage;
        private readonly VehiculosPage vehiculosPage;
        private readonly ServiciosPage serviciosPage;

        private readonly View contenidoDashboard;

        private ContentView areaContenido;

        private readonly List<VerticalStackLayout> opcionesMenu = new();

        private readonly Color colorActivo =
            Color.FromArgb("#2563EB");

        private readonly Color colorInactivo =
            Color.FromArgb("#64748B");

        public AppShell(
            MainPage mainPage,
            ClientesPage clientesPage,
            VehiculosPage vehiculosPage,
            ServiciosPage serviciosPage)
        {
            InitializeComponent();

            this.mainPage = mainPage;
            this.clientesPage = clientesPage;
            this.vehiculosPage = vehiculosPage;
            this.serviciosPage = serviciosPage;

            contenidoDashboard = mainPage.Content;
            mainPage.Content = null;

            areaContenido = new ContentView
            {
                Content = contenidoDashboard
            };

            var contenedor = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Star },
                    new RowDefinition { Height = 85 }
                }
            };

            Grid.SetRow(areaContenido, 0);
            contenedor.Children.Add(areaContenido);

            var barra = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star)
                },
                BackgroundColor = Colors.White,
                Padding = new Thickness(4, 5),
                ColumnSpacing = 0
            };

            barra.Children.Add(CrearOpcion("⌂", "Inicio", 0));
            barra.Children.Add(CrearOpcion("♙", "Clientes", 1));
            barra.Children.Add(CrearOpcion("🚗", "Vehículos", 2));
            barra.Children.Add(CrearOpcion("☰", "Más", 3));

            var bordeBarra = new Border
            {
                Stroke = Color.FromArgb("#E2E8F0"),
                StrokeThickness = 1,
                BackgroundColor = Colors.White,
                Padding = 0,
                Content = barra
            };

            Grid.SetRow(bordeBarra, 1);
            contenedor.Children.Add(bordeBarra);

            Content = contenedor;

            ActualizarSeleccion(0);

            Loaded += async (s, e) =>
            {
                await mainPage.CargarDashboardDesdeShellAsync();
            };
        }

        private VerticalStackLayout CrearOpcion(
            string icono,
            string texto,
            int indice)
        {
            var lblIcono = new Label
            {
                Text = icono,
                FontSize = 27,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };

            var lblTexto = new Label
            {
                Text = texto,
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center
            };

            var opcion = new VerticalStackLayout
            {
                Spacing = 2,
                Padding = new Thickness(2, 3),
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill,
                Children = { lblIcono, lblTexto }
            };

            Grid.SetColumn(opcion, indice);

            opcion.GestureRecognizers.Add(
                new TapGestureRecognizer
                {
                    Command = new Command(() => CambiarPagina(indice))
                });

            opcionesMenu.Add(opcion);

            return opcion;
        }

        private void CambiarPagina(int indice)
        {
            switch (indice)
            {
                case 0:
                    areaContenido.Content = contenidoDashboard;
                    break;

                case 1:
                    areaContenido.Content = clientesPage;
                    break;

                case 2:
                    areaContenido.Content = vehiculosPage;
                    break;

                case 3:
                    areaContenido.Content = CrearMenuMas();
                    break;
            }

            ActualizarSeleccion(indice);
        }

        // MENU MAS

        private View CrearMenuMas()
        {
            var menu = new VerticalStackLayout
            {
                Padding = new Thickness(20),
                Spacing = 16,
                BackgroundColor = Color.FromArgb("#F4F6F9")
            };

            menu.Children.Add(new Label
            {
                Text = "Más opciones",
                FontSize = 25,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1E293B")
            });

            menu.Children.Add(new Label
            {
                Text = "Accede a los demás módulos de MecaControlRD",
                FontSize = 14,
                TextColor = Color.FromArgb("#64748B"),
                Margin = new Thickness(0, 0, 0, 8)
            });

            menu.Children.Add(CrearTarjetaMas(
                "🔧", "Servicios", "Administrar los servicios del taller", 0));

            menu.Children.Add(CrearTarjetaMas(
                "🚘", "Trabajos", "Consultar y administrar trabajos", 1));

            menu.Children.Add(CrearTarjetaMas(
                "💰", "Pagos", "Consultar los pagos registrados", 2));

            menu.Children.Add(CrearTarjetaMas(
                "🔔", "Recordatorios", "Gestionar recordatorios de clientes", 3));

            return menu;
        }

        // TARJETAS DEL MENU MAS
        private Border CrearTarjetaMas(
            string icono,
            string titulo,
            string descripcion,
            int indice)
        {
            var contenido = new HorizontalStackLayout
            {
                Spacing = 15,
                VerticalOptions = LayoutOptions.Center
            };

            contenido.Children.Add(new Label
            {
                Text = icono,
                FontSize = 30,
                VerticalOptions = LayoutOptions.Center
            });

            var textos = new VerticalStackLayout
            {
                Spacing = 4,
                VerticalOptions = LayoutOptions.Center
            };

            textos.Children.Add(new Label
            {
                Text = titulo,
                FontSize = 17,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#1E293B")
            });

            textos.Children.Add(new Label
            {
                Text = descripcion,
                FontSize = 12,
                TextColor = Color.FromArgb("#64748B")
            });

            contenido.Children.Add(textos);

            var tarjeta = new Border
            {
                Content = contenido,
                Padding = new Thickness(16),
                MinimumHeightRequest = 80,
                BackgroundColor = Colors.White,
                Stroke = Color.FromArgb("#DCE3EA"),
                StrokeThickness = 1,
            };

            tarjeta.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() => AbrirModuloMas(indice))
            });

            return tarjeta;
        }
        // NAVEGACION DE LOS MODULOS
        private void AbrirModuloMas(int indice)
        {
            switch (indice)
            {
                case 0:
                    areaContenido.Content = serviciosPage;
                    break;

                case 1:
                    areaContenido.Content = CrearPaginaTemporal(
                        "Trabajos",
                        "Aquí podrás registrar y consultar los trabajos del taller.");
                    break;

                case 2:
                    areaContenido.Content = CrearPaginaTemporal(
                        "Pagos",
                        "Aquí podrás registrar pagos y consultar las deudas de los clientes.");
                    break;

                case 3:
                    areaContenido.Content = CrearPaginaTemporal(
                        "Recordatorios",
                        "Aquí podrás gestionar los próximos recordatorios del taller.");
                    break;
            }
        }

        private void ActualizarSeleccion(int seleccionado)
        {
            for (int i = 0; i < opcionesMenu.Count; i++)
            {
                var color = i == seleccionado
                    ? colorActivo
                    : colorInactivo;

                foreach (var elemento in opcionesMenu[i].Children)
                {
                    if (elemento is Label etiqueta)
                        etiqueta.TextColor = color;
                }
            }
        }

        private View CrearPaginaTemporal(
            string titulo,
            string descripcion)
        {
            return new VerticalStackLayout
            {
                BackgroundColor = Color.FromArgb("#F4F6F9"),
                Padding = 25,
                Spacing = 15,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Fill,

                Children =
                {
                    new Label
                    {
                        Text = titulo,
                        FontSize = 26,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172554"),
                        HorizontalOptions = LayoutOptions.Center
                    },

                    new Label
                    {
                        Text = descripcion,
                        FontSize = 16,
                        TextColor = Color.FromArgb("#64748B"),
                        HorizontalTextAlignment = TextAlignment.Center
                    }
                }
            };
        }
    }
}
