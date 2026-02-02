using Conexion_remota_BBDD2.Models;
using Conexion_remota_BBDD2.Services;

// Asegúrate de que la clase RestService exista en el espacio de nombres Conexion_remota_BBDD2.Services
// Si no existe, crea la clase RestService en ese espacio de nombres.

namespace Conexion_remota_BBDD2.Views
{
    public partial class RegistroPage : ContentPage
    {
        private readonly RestService _restService;

        public RegistroPage(RestService restService)
        {
            InitializeComponent();
            _restService = restService;
            progresoSemanal.Progress = activitySlider.Value / 10;
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            progresoSemanal.Progress = e.NewValue / 10;
        }

        private void OnEnergyStepperValueChanged(object sender, ValueChangedEventArgs e)
        {
            energyValueLabel.Text = e.NewValue.ToString();
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(editorNota.Text)) return;

            var nuevoRegistro = new RegistroDiario
            {
                Fecha = datePicker.Date,
                Nota = editorNota.Text,
                NivelActividad = (int)activitySlider.Value,
                NivelEnergia = (int)energyStepper.Value
            };

            await _restService.AddRegistroAsync(nuevoRegistro);
            await DisplayAlert("Éxito", "Guardado en Supabase (REST)", "OK");

            // Limpiar
            editorNota.Text = string.Empty;
            activitySlider.Value = 0;
            energyStepper.Value = 1;
        }
    }
}