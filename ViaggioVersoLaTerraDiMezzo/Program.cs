using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;

namespace ViaggioVersoLaTerraDiMezzo
{
    internal class Program
    {

        static void inventario (ref int pCura, ref int Acqua, ref int Torta) {

            Console.WriteLine(" -----------------------------");
            Console.WriteLine("|  pCura  |  Acqua  |  Torta  |");
            Console.WriteLine(" -----------------------------");
            Console.WriteLine("     " + pCura + "         " + Acqua + "          " + Torta);

        }

        static void statistiche( ref int vita, ref int danno, ref int pFuga ) {

            Console.WriteLine(" ----------------------------");
            Console.WriteLine("|  Vita  |  danno  |  pFuga  |");
            Console.WriteLine(" ----------------------------");
            Console.WriteLine("    " + vita + "        " + danno + "         " + pFuga);

        }
        static string DescrizionePosto(string[] mappa, int pos) {

            string des;

            if (mappa[pos] == "Boschi di Bordacqua")
            {

                des = "ciao";

            }
            else if (mappa[pos] == "Brea")
            {
                des = "Brea è una città di frontiera, rumorosa e fumosa, dove uomini e hobbit convivono. Tra le ombre della locanda si annidano spie e pericoli.";
            }
            else if (mappa[pos] == "Colle Vento")
            {
                des = "Antiche rovine di una torre di guardia dominano la collina. Il vento ulula portando con sé presagi di morte.";
            }
            else if (mappa[pos] == "Gran Burrone")
            {
                des = "Una valle nascosta, colma di luce e canto. Qui il tempo sembra fermarsi e le ferite del mondo trovano sollievo.";
            }
            else if (mappa[pos] == "Montagne Nebbiose")
            {
                des = "Picchi innevati e sentieri pericolosi mettono alla prova la Compagnia. Il freddo e il vento sembrano alleati dell’Oscuro Signore.";
            }
            else if (mappa[pos] == "Miniere di Moria")
            {
                des = "Un regno nanico abbandonato, colmo di oscurità e di echi del passato. Le sale gigantesche nascondono orrori dimenticati.";
            }
            else if (mappa[pos] == "Lorien")
            {
                des = "Un bosco dorato dove la luce filtra come un sogno. Qui il cuore trova pace, ma la guerra incombe.";
            }
            else if (mappa[pos] == "Il Grande Fiume Anduin")
            {
                des = "Il grande fiume segna il confine tra speranza e disperazione. Le acque portano via certezze e amicizie.";
            }
            else if (mappa[pos] == "Amon Hen")
            {
                des = "Collina della Vista, luogo di scelte dolorose.";
            }
            else if (mappa[pos] == "Rohan")
            {
                des = "Terra di cavalieri e vaste pianure battute dal vento.";
            }
            else if (mappa[pos] == "Edoras")
            {
                des = "La città dorata sorge su una collina, simbolo di orgoglio e resistenza.";
            }
            else if (mappa[pos] == "Il fosso di Helm")
            {
                des = "Una fortezza incassata nella roccia, ultimo baluardo contro l’oscurità.";
            }
            else if (mappa[pos] == "Isengard")
            {
                des = "Torre di Orthanc, simbolo della corruzione di Saruman.";
            }
            else if (mappa[pos] == "Dol Amroth")
            {
                des = "Città costiera elegante e luminosa, affacciata sul mare. Torri bianche, vele azzurre e canti di marinai contrastano con l’oscurità che avanza da est. Dol Amroth rappresenta la nobiltà antica degli Uomini, ancora pura e non corrotta dal male.";
            }
            else if (mappa[pos] == "Paludi Morte")
            {
                des = "Terre malsane, dove i morti giacciono sotto l’acqua.";
            }
            else if (mappa[pos] == "Gondor")
            {
                des = "La Città Bianca resiste all’assedio.";
            }
            else if (mappa[pos] == "Cirith Ungol")
            {
                des = "Passaggio oscuro infestato da Shelob.";

            }
            else if (mappa[pos] == "Colle dei Tumuli")
            {
                des = "Dolci colline erbose si estendono a perdita d’occhio, punteggiate da antichi tumuli di pietra. Sotto queste colline riposano re dimenticati e guerrieri di epoche remote. Un’aria fredda e innaturale avvolge il luogo, e il silenzio è carico di minaccia. Qui il passato non è morto, ma attende nell’oscurità.";
            }
            else if (mappa[pos] == "Morannon")
            {
                des = "Il Cancello Nero, davanti al cuore del male.";

            }
            else if (mappa[pos] == "Monte Fato")
            {
                des = "Un vulcano ardente, cuore del potere dell’Anello.";
            }
            else
            {
                des = "";
            }


            Console.WriteLine( des );

            return des;
        }

        static void EventoCasuale( ref int vita, ref int danno, ref int pFuga, ref int pCura, ref int Torta ) {

            int vMostro = 0, dMostro = 0, tiroDanno = 0;

            Random rng = new Random();
            int evento = rng.Next(1, 3);//combattimento, altri eventi

            if ( evento == 1 ) {//combattimento

                string[] listaMostri = { "Balrog", "Nazgul", "Shelob", "Troll", "Warg", "Spettro", "Drago", "Ragni", "Uruk-hai" };

                string mostro = listaMostri[rng.Next(0, listaMostri.Length)];// sceglie il mostro

                Console.WriteLine("ATTENZIONE!");
                Console.WriteLine("Un " + mostro + " ti ha appena sbarrato la strada");

                vMostro = rng.Next(6, 13);

                Console.WriteLine("----Statistiche mostro----");
                Console.WriteLine("vita: " + vMostro);

                //Combattimento

                while (vita > 0 && vMostro > 0) {

                    tiroDanno = rng.Next(1, 7);
                    dMostro = rng.Next(1, 7);

                    if (tiroDanno > dMostro) {

                        if (tiroDanno >= 4)
                        {

                            Console.WriteLine("Bel colpo");

                        }
                        else
                        {

                            Console.WriteLine("Continua Cosi");

                        }
                        Console.WriteLine("Con questo attacco hai totalizzato un totale di: " + tiroDanno + " danni al mostro");
                        vMostro = vMostro - tiroDanno;
                    }
                    else {

                        Console.WriteLine("Attento, il mostro ti sta attaccando!");
                        Console.WriteLine("Ti ha colpito e ti ha causato " + dMostro + " punti danno");
                        vita = vita - dMostro;

                    }

                    if (vita < 15) {

                        string risposta;
                        int fuga = 0;

                        Console.WriteLine("Stai attento,");
                        Console.WriteLine("La tua vita e scesa sotto a 15");
                        Console.WriteLine("vuoi provare a fuggire? (Si o No)");
                        risposta = Convert.ToString(Console.ReadLine());

                        if (risposta == "Si") {

                            Console.WriteLine("Bene,");
                            Console.WriteLine("La tua probabilita di fuga e di: " + pFuga + " su 5");

                            fuga = rng.Next(1, 6);

                            if ( fuga == pFuga ) {
                                Console.WriteLine("Bene, sei riuscito a fuggire");
                                return;
                            }
                            else {

                                Console.WriteLine("Mi dispiace questa volta non ci sei riuscito e il mostro ti ha causato altri " + dMostro + " Danni");
                                vita = vita - dMostro;
                            }

                        }

                    }

                }
                if (vita <= 0)
                {
                    Console.WriteLine("Mi dispiace guerriero...");
                    Console.WriteLine("Purtroppo sei stato sconfitto e il tuo viaggio finisce qui");
                    Console.WriteLine("Ritenta e sarai piu fortunato");

                    return;
                }

                Console.WriteLine("Complimenti Guerriero");
                Console.WriteLine("Sei riuscito a vincere questo combattimento...");
                Console.WriteLine("Ma non rilassarti, ti aspettano altre sfide...");
            }

            else {// altri eventi
                int ev = 0;

                ev = rng.Next(1, 5);

                if (ev == 1) { //trovi una pozione di cura

                    int risp;

                    Console.WriteLine("Hai trovato una pozione di cura");
                    Console.WriteLine("Vuoi utilizzarla(1) o metterla nell inventario(2)?");
                    risp = Convert.ToInt32(Console.ReadLine());

                    if (risp == 1)
                    {
                        vita = vita + 5;
                        Console.WriteLine("hai guadagnato 5 punti vita, adesso hai: " + vita + " punti vita totali");

                    }
                    else {

                        pCura = pCura + 1;

                    }

                }
                else if ( ev == 2 ) { //trovi una torta

                    int risp = 0;
                    Console.WriteLine("Hai trovato una Torta");
                    Console.WriteLine("Vuoi utilizzarla(1) o metterla nell inventario(2)?");
                    risp = Convert.ToInt32(Console.ReadLine());

                    if (risp == 1)
                    {
                        vita = vita + 2;
                        Console.WriteLine("hai guadagnato 2 punti vita, adesso hai: " + vita + " punti vita totali");

                    }
                    else
                    {

                        Torta = Torta + 1;

                    }

                }
                else if (ev == 3) //trovi una spada
                {


                    Console.WriteLine("Hai trovato una Spada per terra");
                    Console.WriteLine("Questa ti conferisce un punto danno in piu");
                    

                    danno = danno + 1;

                }
                else if (ev == 4) { //ti cade in testa una roccia

                    Console.WriteLine("Mentre camminavi la montagna accanto a te si e un po rotta");
                    Console.WriteLine("ti e caduta in testa una roccia e ti ha tolto 4 punti vita");

                    vita = vita - 4;

                }


            }

        }

        static void Main(string[] args)
        {
            int pCura = 2, Torta = 1, Acqua = 1;

            Console.WriteLine("Benvenuto nel viaggio Verso la Terra di Mezzo");

            Console.WriteLine(" ");

            Console.WriteLine("Adesso la scelta sta a te, chi vuoi diventare in questo duro e avventuroso mondo?");
            Console.WriteLine("NOTA BENE, ogni personaggio ha diverse statistiche e capacita");

            Console.WriteLine(" ----------------------------------------------------------------");
            Console.WriteLine("| Nome  |             Descrizione                |    Capacita   |");
            Console.WriteLine(" ----------------------------------------------------------------|");
            Console.WriteLine("|       |  Un hobbit coraggioso e riluttante,    |               |");
            Console.WriteLine("| Frodo |  incaricato di portare l’Unico Anello  | +5 punti vita |");
            Console.WriteLine("|       |  fino a Mordor per distruggerlo.       |               |");
            Console.WriteLine(" ----------------------------------------------------------------");

            Console.WriteLine(" ---------------------------------------------------------------- ");
            Console.WriteLine("|       |  Il fedele amico e giardiniere di      |               |");
            Console.WriteLine("|  Sam  |  Frodo, dotato di grande lealtà e      | +1 punti danno|");
            Console.WriteLine("|       |  forza d’animo.                        |               |");
            Console.WriteLine(" ----------------------------------------------------------------");

            Console.WriteLine(" ----------------------------------------------------------------");
            Console.WriteLine("|       |  Un hobbit vivace e astuto, sempre     |+1 probabilita |");
            Console.WriteLine("| Merry |  pronto all’avventura e fondamentale   |   di fuga in  |");
            Console.WriteLine("|       |  nella lotta contro le forze di Sauron.|     futuro    |");
            Console.WriteLine(" ----------------------------------------------------------------");

            string personaggio = Console.ReadLine();

            int vita = 20, danno = 6, pFuga = 1, pos = 0;

            Console.WriteLine("");
            Console.WriteLine("---Statistiche iniziali---");

            //questo perche frodo ha 5 di vita in piu 
            if (personaggio == "Frodo") {

                vita = vita + 5;
                Console.WriteLine("Vita = " + vita);
            }
            else {

                Console.WriteLine("Vita = " + vita);

            }

            if (personaggio == "Sam") { //Sam ha piu danno

                danno = danno + 1;
                Console.WriteLine("Danno = " + danno);

            }
            else {

                Console.WriteLine("Danno = " + danno);

            }

            if (personaggio == "Merry") {//Mery a piu probab di fuga

                pFuga = pFuga + 1;
                Console.WriteLine("Probabilita di fuga = " + pFuga + " su 5");

            }
            else {

                Console.WriteLine("Probabilita di fuga = " + pFuga);

            }

            Console.WriteLine("Ti trovi nella posizione: " + pos); //dice la posizione

            //Introduzione
            Console.WriteLine("");
            Console.WriteLine("Bene, sei nella contea.");
            Console.WriteLine("La Contea è una terra verde, collinare e pacifica, fatta di campi coltivati, siepi ordinate e tane hobbit scavate nel terreno. È un luogo di festa, cibo abbondante e semplicità, apparentemente lontano dai pericoli del mondo. Ma sotto questa tranquillità si cela l’inizio di un destino enorme.");
            Console.WriteLine("Qui hai partecipato alla festa di Bilbo e hai ricevuto un Anello...");
            Console.WriteLine("Senza saperlo questo ti provochera molti pericoli e avventure");
        

            // mappa del gioco
            string[] mappa = {
            "Boschi di Bordacqua", "Brea", " Colle Vento", "Gran Burrone", "Montagne Nebbiose", "Le Miniere di Moria", "Lorien", " Il Grande Fiume Anduin", "Amon Hen", "Rohan",
            "Edoras", "Il fosso di Helm", "Isengard", "Dol Amroth" ,"Paludi Morte", "Gondor", "Cirith Ungol", "Colle dei Tumuli" , "Morannon", "Monte Fato"};

            while (vita > 0 && pos < mappa.Length - 1) {

                Console.WriteLine(" ");
                Console.WriteLine(" ");
                Console.WriteLine("Adesso cosa vuoi fare?");
                Console.WriteLine("1) tira il dado e avventurati il questo mondo");
                Console.WriteLine("2) mostra il tuo status attuale");
                Console.WriteLine("3) mostra inventario");
                Console.WriteLine("4) usa un oggetto nel tuo inventario");
                Console.WriteLine("5) esci");
                Console.WriteLine("");


                int scelta = Convert.ToInt32(Console.ReadLine());

                if (scelta == 1)
                {

                    Random rng = new Random();
                    int tiro = rng.Next(1, 5); //dado da 1 a 4
                    pos = pos + tiro;

                    if (pos >= mappa.Length) {//se con il dado superi il massimo di caselle vai all ultima
                        pos = mappa.Length - 1; }

                    Console.WriteLine("Adesso ti trovi a " + mappa[pos]);

                    DescrizionePosto(mappa, pos); //da una breve descrizione del posto

                    EventoCasuale(ref vita, ref danno, ref pFuga, ref pCura, ref Torta );
                }

                else if (scelta == 2) {// mostra statistiche

                    statistiche(ref vita, ref danno, ref pFuga);

                    }

                else if (scelta == 3) {// mostra inventario
                    

                    inventario(ref pCura, ref Acqua, ref Torta);


                    }

            }


        }
    }
}
