using Conexion_remota_BBDD2.Services; // <--- Importante para RestService
using Conexion_remota_BBDD2.Models;

namespace Conexion_remota_BBDD2.Views // <--- Importante el namespace
{
    public partial class ListaRegistrosPage : ContentPage
    {
        private readonly RestService _restService;

        public ListaRegistrosPage(RestService restService)
        {
            InitializeComponent();
            _restService = restService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Asegúrate de que este método exista en RestService
            listViewRegistros.ItemsSource = await _restService.GetRegistrosAsync();
        }
    }
}