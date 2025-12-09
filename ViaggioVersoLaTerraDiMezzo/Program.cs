namespace ViaggioVersoLaTerraDiMezzo
{
    internal class Program
    {

        static string personaggi (string personaggio) {

            if (personaggio == "Frodo") {

            }

        }

        static void Main(string[] args)
        {

            Console.WriteLine("Benvenuto nel viaggio Verso la Terra di Mezzo");

            Console.WriteLine(" ");

            Console.WriteLine("Adesso la scelta sta a te, chi vuoi diventare in questo duro e avventuroso mondo?");
            Console.WriteLine("NOTA BENE, ogni personaggio ha diverse statistiche e capacita");


            Console.WriteLine(" ---------------------------------------------------- ");
            Console.WriteLine("|       |  Un hobbit coraggioso e riluttante,    |");
            Console.WriteLine("| Frodo |  incaricato di portare l’Unico Anello  |");
            Console.WriteLine("|       |  fino a Mordor per distruggerlo.       |");
            Console.WriteLine(" ---------------------------------------------------- ");

            Console.WriteLine(" ---------------------------------------------------- ");
            Console.WriteLine("|       |  Il fedele amico e giardiniere di      |");
            Console.WriteLine("|  Sam  |  Frodo, dotato di grande lealtà e      |");
            Console.WriteLine("|       |  forza d’animo.                        |");
            Console.WriteLine(" ---------------------------------------------------- ");

            Console.WriteLine(" ---------------------------------------------------- ");
            Console.WriteLine("|       |  Un hobbit vivace e astuto, sempre     |");
            Console.WriteLine("| Merry |  pronto all’avventura e fondamentale   |");
            Console.WriteLine("|       |  nella lotta contro le forze di Sauron.|");
            Console.WriteLine(" ---------------------------------------------------- ");

            string personaggio = Convert.ToString(Console.ReadLine());




        }
    }
}
