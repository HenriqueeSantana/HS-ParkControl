namespace HS_ParkControl.Models;

public enum TipoVeiculo
{
    Carro,
    Moto,
    Caminhonete
}

public class RegistroEstacionamento
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public TipoVeiculo Tipo { get; set; } = TipoVeiculo.Carro;
    public string Vaga { get; set; } = string.Empty;
    public DateTime HoraEntrada { get; set; } = DateTime.Now;
    public DateTime? HoraSaida { get; set; }
    public string? FormaPagamento { get; set; }
    public decimal ValorPago { get; set; }
    public string Observacao { get; set; } = string.Empty;

    public bool EstaAtivo => HoraSaida is null;
}
