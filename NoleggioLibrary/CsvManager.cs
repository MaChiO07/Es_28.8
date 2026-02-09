namespace NoleggioLibrary;

public static class CsvManager
{
    public static void SalvaVeicoli(List<Veicolo> veicoli)
    {
        var righe = veicoli.Select(v =>
        {
            if (v is Automobile auto)
                return $"AUTO;{auto.Targa};{auto.Modello};{auto.TariffaGiornaliera};{auto.NumeroPosti}";
            else if (v is Furgone f)
                return $"FURGONE;{f.Targa};{f.Modello};{f.TariffaGiornaliera};{f.CapacitaCaricoKg}";
            return "";
        });

        File.WriteAllLines("veicoli.csv", righe);
    }

    public static void SalvaClienti(List<Cliente> clienti)
    {
        var righe = clienti.Select(c =>
            $"{c.CodiceFiscale};{c.Nome};{c.Cognome}");

        File.WriteAllLines("clienti.csv", righe);
    }

    public static void SalvaNoleggi(List<Noleggio> noleggi)
    {
        var righe = noleggi.Select(n =>
            $"{n.Id};{n.Veicolo.Targa};{n.Cliente.CodiceFiscale};{n.DataInizio:yyyy-MM-dd};{n.NumeroGiorni};{n.Costo}");

        File.WriteAllLines("noleggi.csv", righe);
    }

    public static void SalvaTutto(GestioneNoleggi gestione)
    {
        SalvaVeicoli(gestione.Veicoli);
        SalvaClienti(gestione.Clienti);
        SalvaNoleggi(gestione.Noleggi);
        Console.WriteLine("Dati salvati su file CSV!");
    }
}

