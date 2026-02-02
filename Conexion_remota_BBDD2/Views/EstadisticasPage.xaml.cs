using Conexion_remota_BBDD2.Services;
using System.Linq; // <--- IMPRESCINDIBLE PARA QUE FUNCIONE .Where y .Average

namespace Conexion_remota_BBDD2.Views
{
    public partial class EstadisticasPage : ContentPage
    {
        private readonly RestService _restService;

        public EstadisticasPage(RestService restService)
        {
            InitializeComponent();
            _restService = restService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CalcularEstadisticas();
        }

        private async void OnActualizarClicked(object sender, EventArgs e)
        {
            await CalcularEstadisticas();
        }

        private async Task CalcularEstadisticas()
        {
            var registros = await _restService.GetRegistrosAsync();

            // Filtro: Últimos 7 días
            var fechaLimite = DateTime.Now.Date.AddDays(-7);
            var registrosSemana = registros.Where(r => r.Fecha >= fechaLimite).ToList();

            if (registrosSemana.Count > 0)
            {
                var promActividad = registrosSemana.Average(r => r.NivelActividad);
                var promEnergia = registrosSemana.Average(r => r.NivelEnergia);

                promedioActividadLabel.Text = $"Promedio Actividad: {promActividad:F1}";
                promedioEnergiaLabel.Text = $"Promedio Energía: {promEnergia:F1}";

                progresoActividad.Progress = promActividad / 10.0;
            }
            else
            {
                promedioActividadLabel.Text = "No hay datos recientes";
                promedioEnergiaLabel.Text = "-";
                progresoActividad.Progress = 0;
            }
        }
    }
}