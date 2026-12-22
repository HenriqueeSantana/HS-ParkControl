namespace HS_ParkControl.Models;

public class ConfiguracaoGaragem
{
    public string NomeGaragem { get; set; } = "HS ParkControl";
    public int TotalVagas { get; set; } = 20;
    public decimal PrimeiraHoraCarro { get; set; } = 12.00m;
    public decimal HoraAdicional { get; set; } = 6.00m;
    public int ToleranciaMinutos { get; set; } = 15;
    public decimal FatorMotoPercentual { get; set; } = 60m;
    public decimal FatorCaminhonetePercentual { get; set; } = 140m;
}
