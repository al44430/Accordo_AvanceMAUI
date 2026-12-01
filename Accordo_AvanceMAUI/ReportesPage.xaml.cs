using Accordo_AvanceMAUI.Services;

namespace Accordo_AvanceMAUI
{
    public partial class ReportesPage : ContentPage
    {
        public ReportesPage()
        {
            InitializeComponent();
            CargarEstadisticasAsync();
        }

        private async void OnActualizarClicked(object sender, EventArgs e) => await CargarEstadisticasAsync();

        private async Task CargarEstadisticasAsync()
        {
            var eventos = await AccordoDatabaseService.ObtenerEventosAsync();
            var recintos = await AccordoDatabaseService.ObtenerRecintosAsync();

            int total = eventos.Count;
            int confirmados = eventos.Count(e => e.Estatus is "Confirmado" or "En Curso" or "Finalizado");
            int cotizando = eventos.Count(e => e.Estatus is "Cotizar" or "Programado" or "Borrador");
            int cancelados = eventos.Count(e => e.Estatus is "Cancelado" or "Suspendido");
            double kmTotales = eventos.Sum(e => e.DistanciaKm);

            LabelTotalEventos.Text = $"Total de eventos registrados: {total}";
            LabelConfirmados.Text = $"Confirmados / Ejecutados: {confirmados}";
            LabelCotizaciones.Text = $"En cotización / programados: {cotizando}";
            LabelCancelados.Text = $"Cancelados / Suspendidos: {cancelados}";
            LabelKmAcumulados.Text = $"Kilómetros estimados acumulados: {kmTotales:F2} km";

            var grupos = eventos
                .Select(e => recintos.FirstOrDefault(r => r.Id == e.RecintoId)?.Municipio ?? "Sin municipio")
                .GroupBy(m => m)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => $"• {g.Key}: {g.Count()} evento(s)")
                .ToList();

            LabelTopMunicipios.Text = grupos.Count == 0
                ? "Aún no hay eventos registrados para agrupar por municipio."
                : string.Join("\n", grupos);
        }
    }
}