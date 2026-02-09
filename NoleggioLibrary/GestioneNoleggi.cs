namespace NoleggioLibrary;

public class GestioneNoleggi
{
    public List<Veicolo> Veicoli { get; set; } = new();
    public List<Cliente> Clienti { get; set; } = new();
    public List<Noleggio> Noleggi { get; set; } = new();

    private int nextId = 1;

    public void AggiungiNoleggio(string targa, string cf, DateTime dataInizio, int giorni)
    {
        var veicolo = Veicoli.FirstOrDefault(v => v.Targa == targa);
        var cliente = Clienti.FirstOrDefault(c => c.CodiceFiscale == cf);

        if (veicolo == null || cliente == null)
        {
            Console.WriteLine("Veicolo o cliente non trovato.");
            return;
        }

        DateTime dataFine = dataInizio.AddDays(giorni);

        bool occupato = Noleggi.Any(n =>
            n.Veicolo.Targa == targa &&
            dataInizio < n.DataFine &&
            dataFine > n.DataInizio);

        if (occupato)
        {
            Console.WriteLine("Veicolo già impegnato in quelle date!");
            return;
        }

        var noleggio = new Noleggio
        {
            Id = nextId++,
            DataInizio = dataInizio,
            NumeroGiorni = giorni,
            Veicolo = veicolo,
            Cliente = cliente,
            Costo = veicolo.TariffaGiornaliera * giorni
        };

        Noleggi.Add(noleggio);
        Console.WriteLine("Noleggio aggiunto correttamente!");
    }

    public void TotalePerTarga(string targa)
    {
        var totale = Noleggi
            .Where(n => n.Veicolo.Targa == targa)
            .Sum(n => n.Costo);

        Console.WriteLine($"Totale per {targa}: {totale} euro");
    }

    public void TotalePerCliente(string cf)
    {
        var totale = Noleggi
            .Where(n => n.Cliente.CodiceFiscale == cf)
            .Sum(n => n.Costo);

        Console.WriteLine($"Totale cliente {cf}: {totale} euro");
    }

    public void TotaleRaggruppatoPerAuto()
    {
        var gruppi = Noleggi
            .GroupBy(n => n.Veicolo.Targa)
            .Select(g => new
            {
                Targa = g.Key,
                Totale = g.Sum(n => n.Costo)
            });

        foreach (var g in gruppi)
            Console.WriteLine($"{g.Targa} → {g.Totale} euro");
    }


    public void VisualizzaNoleggi(string filtro)
    {
        var risultati = Noleggi
            .Where(n => n.Veicolo.Targa == filtro ||
                        n.Cliente.CodiceFiscale == filtro);

        if (!risultati.Any())
        {
            Console.WriteLine("Nessun noleggio trovato.");
            return;
        }

        foreach (var n in risultati)
        {
            Console.WriteLine($"ID: {n.Id} | {n.Veicolo.Modello} ({n.Veicolo.Targa}) | " +
                              $"{n.Cliente.Nome} {n.Cliente.Cognome} | " +
                              $"{n.DataInizio:dd/MM/yyyy} | {n.NumeroGiorni} giorni | {n.Costo} euro");
        }
    }

    public void DettaglioNoleggio(int id)
    {
        var n = Noleggi.FirstOrDefault(x => x.Id == id);

        if (n == null)
        {
            Console.WriteLine("Noleggio non trovato.");
            return;
        }

        Console.WriteLine("\n=== DETTAGLIO NOLEGGIO ===");
        Console.WriteLine($"ID: {n.Id}");
        Console.WriteLine($"Data inizio: {n.DataInizio:dd/MM/yyyy}");
        Console.WriteLine($"Giorni: {n.NumeroGiorni}");
        Console.WriteLine($"Costo: {n.Costo} euro");

        Console.WriteLine("\n--- VEICOLO ---");
        Console.WriteLine($"Targa: {n.Veicolo.Targa}");
        Console.WriteLine($"Modello: {n.Veicolo.Modello}");
        Console.WriteLine($"Tariffa: {n.Veicolo.TariffaGiornaliera} euro");

        if (n.Veicolo is Automobile auto)
            Console.WriteLine($"Posti: {auto.NumeroPosti}");

        if (n.Veicolo is Furgone f)
            Console.WriteLine($"Capacità carico: {f.CapacitaCaricoKg} kg");

        Console.WriteLine("\n--- CLIENTE ---");
        Console.WriteLine($"CF: {n.Cliente.CodiceFiscale}");
        Console.WriteLine($"Nome: {n.Cliente.Nome}");
        Console.WriteLine($"Cognome: {n.Cliente.Cognome}");
    }



}
