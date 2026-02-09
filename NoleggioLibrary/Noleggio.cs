namespace NoleggioLibrary;

public class Noleggio
{
    public int Id { get; set; }
    public DateTime DataInizio { get; set; }
    public int NumeroGiorni { get; set; }
    public decimal Costo { get; set; }

    public Veicolo Veicolo { get; set; }
    public Cliente Cliente { get; set; }

    public DateTime DataFine => DataInizio.AddDays(NumeroGiorni);
}