using NoleggioLibrary;
public class Program
{



    private static void Main(string[] args)
    {


        /*
        List<Noleggio> noleggi = new List<Noleggio>();

        int scelta;
        bool repeat = false;

        do
        {
            Console.WriteLine("\n=== NOLEGGIO VEICOLI ===");
            Console.WriteLine("1. Aggiungi noleggio");
            Console.WriteLine("2. Visualizza noleggi");
            Console.WriteLine("3. Visualizza scheda di dettaglio di un noleggio");
            Console.WriteLine("4. Totale per targa");
            Console.WriteLine("5. Totale per cliente");
            Console.WriteLine("6. Totale raggruppato per auto");
            Console.WriteLine("0. Esci");

            if (!int.TryParse(Console.ReadLine(), out scelta))
            {
                Console.WriteLine("Inserire un numero corretto!");
                repeat = true;
            }
            else if (scelta < 0 || scelta > 6)
            {
                Console.WriteLine("Inserire il numero compreso tra 1-6.");
                repeat = true;
            }
            else
                repeat = false;

            switch (scelta)
            {
                case 1:
                    Noleggio n1 = new Noleggio();
                    int idNoleggio;
                    Console.WriteLine("--Aggiungi noleggio--");

                    do
                    {
                        Console.WriteLine("Inserisci id: ");
                        if (!int.TryParse(Console.ReadLine(), out idNoleggio))
                        {
                            Console.WriteLine("Inserire un numero corretto!");
                            repeat = true;
                        }
                        else if (idNoleggio < 0)
                        {
                            Console.WriteLine("Id non puo essere negativo!");
                            repeat = true;
                        }
                        else
                            repeat = false;
                    } while (repeat);

                    n1.Id = idNoleggio;

                    DateTime dataInizio = new DateTime();
                    do
                    {
                        Console.WriteLine("Inserisci la data d`inizio: ");
                        if (!DateTime.TryParse(Console.ReadLine(), out dataInizio))
                        {
                            Console.WriteLine("Inserire la data correta!");
                            repeat = true;
                        }
                        else
                            repeat = false;
                    } while (repeat);

                    n1.DataInizio = dataInizio;

                    int numeroGiorni;
                    do
                    {
                        Console.WriteLine("Inserire il numero dei giorni del noleggio: ");
                        if (!int.TryParse(Console.ReadLine(), out numeroGiorni))
                        {
                            Console.WriteLine("Inserire un numero corretto!");
                            repeat = true;
                        }
                        else if (numeroGiorni < 0)
                        {
                            Console.WriteLine("Il numero non puo essere negativo!");
                            repeat = true;
                        }
                        else
                            repeat = false;
                    } while (repeat);
                    n1.NumeroGiorni = numeroGiorni;


                    


                    break;
            }


        } while (repeat);
    */



        GestioneNoleggi gestione = new GestioneNoleggi();
        MenuHelper menu = new MenuHelper(gestione);

        menu.Avvia();



    }
}