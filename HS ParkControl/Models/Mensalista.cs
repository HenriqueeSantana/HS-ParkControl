namespace HS_ParkControl.Models;

public class Mensalista
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Vaga { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public TipoVeiculo Tipo { get; set; } = TipoVeiculo.Carro;
    public decimal ValorMensal { get; set; } = 250.00m;
    public DateTime DataVencimento { get; set; } = DateTime.Today.AddDays(30);
    public bool Ativo { get; set; } = true;

    public bool EmDia => Ativo && DataVencimento.Date >= DateTime.Today;
}