using System;

namespace Accordo_AvanceMAUI.Services
{
    public static class EstimadorTrasladosMonterrey
    {
        private const double RadioTierraKm = 6371.0;
        private const double FactorDesvioMty = 1.5;
        private const double VelocidadTraficoNormalKmh = 30.0;
        private const double VelocidadHoraPicoKmh = 18.0;

        public static (double DistanciaKm, double TiempoNormalMinutos, double TiempoHoraPicoMinutos) CalcularTraslado(
            double latOrigen, double lonOrigen,
            double latDestino, double lonDestino)
        {
            double dLat = GradosARadianes(latDestino - latOrigen);
            double dLon = GradosARadianes(lonDestino - lonOrigen);

            double lat1Rad = GradosARadianes(latOrigen);
            double lat2Rad = GradosARadianes(latDestino);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distanciaLineaRectaKm = RadioTierraKm * c;

            double distanciaVialKm = distanciaLineaRectaKm * FactorDesvioMty;

            if (distanciaVialKm < 0.05)
                return (0, 0, 0);

            double tiempoNormalMin = (distanciaVialKm / VelocidadTraficoNormalKmh) * 60.0;
            double tiempoHoraPicoMin = (distanciaVialKm / VelocidadHoraPicoKmh) * 60.0;

            return (
                Math.Round(distanciaVialKm, 2),
                Math.Round(tiempoNormalMin, 1),
                Math.Round(tiempoHoraPicoMin, 1)
            );
        }

        private static double GradosARadianes(double grados) => grados * (Math.PI / 180.0);
    }
}