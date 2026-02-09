namespace NoleggioLibrary;

public class MenuHelper
{
    private GestioneNoleggi gestione;

    public MenuHelper(GestioneNoleggi gestione)
    {
        this.gestione = gestione;
    }

    public void Avvia()
    {
        int scelta;

        do
        {
            Console.WriteLine("\n=== NOLEGGIO VEICOLI ===");
            Console.WriteLine("1. Aggiungi automobile");
            Console.WriteLine("2. Aggiungi furgone");
            Console.WriteLine("3. Aggiungi cliente");
            Console.WriteLine("4. Aggiungi noleggio");
            Console.WriteLine("5. Totale per targa");
            Console.WriteLine("6. Totale per cliente");
            Console.WriteLine("7. Totale raggruppato per auto");
            Console.WriteLine("8. Visualizza noleggi");
            Console.WriteLine("9. Dettaglio noleggio");
            Console.WriteLine("10. Salva dati su CSV");

            Console.WriteLine("0. Esci");

            while (!int.TryParse(Console.ReadLine(), out scelta) || scelta < 0 || scelta > 10)
                Console.WriteLine("Scelta non valida. Inserire numero tra 0 e 10:");

            switch (scelta)
            {
                case 1:
                    AggiungiAutomobile();
                    break;
                case 2:
                    AggiungiFurgone();
                    break;
                case 3:
                    AggiungiCliente();
                    break;
                case 4:
                    AggiungiNoleggio();
                    break;
                case 5:
                    TotalePerTarga();
                    break;
                case 6:
                    TotalePerCliente();
                    break;
                case 7:
                    gestione.TotaleRaggruppatoPerAuto();
                    break;
                case 8:
                    Console.Write("Inserire Targa o Codice Fiscale: ");
                    string filtro = Console.ReadLine();
                    gestione.VisualizzaNoleggi(filtro);
                    break;

                case 9:
                    int id;
                    Console.Write("Inserire ID noleggio: ");
                    while (!int.TryParse(Console.ReadLine(), out id))
                        Console.Write("ID non valido. Reinserire: ");
                    gestione.DettaglioNoleggio(id);
                    break;

                case 10:
                    CsvManager.SalvaTutto(gestione);
                    break;

            }

        } while (scelta != 0);
    }

    private void AggiungiAutomobile()
    {
        Console.Write("Targa: ");
        string targa = Console.ReadLine();

        Console.Write("Modello: ");
        string modello = Console.ReadLine();

        decimal tariffa;
        Console.Write("Tariffa giornaliera: ");
        while (!decimal.TryParse(Console.ReadLine(), out tariffa) || tariffa <= 0)
            Console.Write("Tariffa non valida. Reinserire: ");

        int posti;
        Console.Write("Numero posti: ");
        while (!int.TryParse(Console.ReadLine(), out posti) || posti <= 0)
            Console.Write("Numero posti non valido. Reinserire: ");

        gestione.Veicoli.Add(new Automobile
        {
            Targa = targa,
            Modello = modello,
            TariffaGiornaliera = tariffa,
            NumeroPosti = posti
        });

        Console.WriteLine("Automobile aggiunta!");
    }

    private void AggiungiFurgone()
    {
        Console.Write("Targa: ");
        string targa = Console.ReadLine();

        Console.Write("Modello: ");
        string modello = Console.ReadLine();

        decimal tariffa;
        Console.Write("Tariffa giornaliera: ");
        while (!decimal.TryParse(Console.ReadLine(), out tariffa) || tariffa <= 0)
            Console.Write("Tariffa non valida. Reinserire: ");

        int capacita;
        Console.Write("Capacità carico (kg): ");
        while (!int.TryParse(Console.ReadLine(), out capacita) || capacita <= 0)
            Console.Write("Capacità non valida. Reinserire: ");

        gestione.Veicoli.Add(new Furgone
        {
            Targa = targa,
            Modello = modello,
            TariffaGiornaliera = tariffa,
            CapacitaCaricoKg = capacita
        });

        Console.WriteLine("Furgone aggiunto!");
    }

    private void AggiungiCliente()
    {
        Console.Write("Codice Fiscale: ");
        string cf = Console.ReadLine();

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Cognome: ");
        string cognome = Console.ReadLine();

        gestione.Clienti.Add(new Cliente
        {
            CodiceFiscale = cf,
            Nome = nome,
            Cognome = cognome
        });

        Console.WriteLine("Cliente aggiunto!");
    }

    private void AggiungiNoleggio()
    {
        Console.Write("Targa: ");
        string targa = Console.ReadLine();

        Console.Write("Codice Fiscale: ");
        string cf = Console.ReadLine();

        DateTime data;
        Console.Write("Data inizio (yyyy-mm-dd): ");
        while (!DateTime.TryParse(Console.ReadLine(), out data))
            Console.Write("Data non valida. Reinserire: ");

        int giorni;
        Console.Write("Numero giorni: ");
        while (!int.TryParse(Console.ReadLine(), out giorni) || giorni <= 0)
            Console.Write("Numero giorni non valido. Reinserire: ");

        gestione.AggiungiNoleggio(targa, cf, data, giorni);
    }

    private void TotalePerTarga()
    {
        Console.Write("Targa: ");
        string targa = Console.ReadLine();
        gestione.TotalePerTarga(targa);
    }

    private void TotalePerCliente()
    {
        Console.Write("Codice Fiscale: ");
        string cf = Console.ReadLine();
        gestione.TotalePerCliente(cf);
    }
}
