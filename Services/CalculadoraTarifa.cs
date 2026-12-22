using HS_ParkControl.Models;

namespace HS_ParkControl.Services;

public static class CalculadoraTarifa
{
    public static decimal Calcular(
        DateTime entrada,
        TipoVeiculo tipo,
        ConfiguracaoGaragem config,
        DateTime? saida = null)
    {
        var fim = saida ?? DateTime.Now;
        var minutos = Math.Max(0, (fim - entrada).TotalMinutes);

        if (minutos <= config.ToleranciaMinutos)
            return 0m;

        var multiplicador = tipo switch
        {
            TipoVeiculo.Moto => config.FatorMotoPercentual / 100m,
            TipoVeiculo.Caminhonete => config.FatorCaminhonetePercentual / 100m,
            _ => 1m
        };

        var horasExtras = (int)Math.Max(0, Math.Ceiling((minutos - 60.0) / 60.0));
        var valorBase = config.PrimeiraHoraCarro + (horasExtras * config.HoraAdicional);

        return Math.Round(valorBase * multiplicador, 2);
    }

    public static string FormatarDuracao(DateTime entrada, DateTime? saida = null)
    {
        var span = (saida ?? DateTime.Now) - entrada;
        if (span.TotalMinutes < 0) span = TimeSpan.Zero;

        var horas = (int)span.TotalHours;
        var minutos = span.Minutes;

        return horas == 0 ? $"{minutos} min" : $"{horas}h {minutos:00}m";
    }
}
