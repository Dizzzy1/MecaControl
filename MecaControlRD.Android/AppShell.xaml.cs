
using MecaControlRD.Android.Pages;

namespace MecaControlRD.Android
{
    public partial class AppShell : ContentPage
    {
        private readonly MainPage mainPage;
        private readonly ClientesPage clientesPage;
        private readonly VehiculosPage vehiculosPage;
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
            VehiculosPage vehiculosPage)
        {
            InitializeComponent();

            this.mainPage = mainPage;
            this.clientesPage = clientesPage;
            this.vehiculosPage = vehiculosPage;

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
                    areaContenido.Content = CrearPaginaTemporal(
                        "Más opciones",
                        "Servicios, Trabajos, Pagos y Recordatorios.");
                    break;
            }

            ActualizarSeleccion(indice);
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
