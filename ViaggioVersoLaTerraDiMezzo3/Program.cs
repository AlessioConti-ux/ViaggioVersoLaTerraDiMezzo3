using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;

namespace ViaggioVersoLaTerraDiMezzo
{
    internal class Program
    {

        static void usaInventario(string[] inv, int[] quantInv, int[] statistiche)
        { //usa un oggetto dell inventario

            string scelta;

            Console.WriteLine("Bene guerriero,");
            Console.WriteLine("questo e il tuo inventario attuale,");
            Console.WriteLine("");

            inventario(inv, quantInv);

            Console.WriteLine("");
            Console.WriteLine("che oggetto vuoi utilizzare?");
            Console.WriteLine("");
            scelta = Console.ReadLine();


            if (scelta == "pCura")
            { //la vita sale di 5

                if (quantInv[0] > 0)
                {//la usa solo se la ha nell inv

                    Console.WriteLine("Grazie a questa magnifica pozine la tua vita e salita di 5 punti");
                    statistiche[0] = statistiche[0] + 5;
                    Console.WriteLine("Adesso ammonta a: " + statistiche[0]);
                    quantInv[0] = quantInv[0] - 1;

                }
                else
                {//non hai pozioni di cura

                    Console.WriteLine("Non possiedi pozioni di cura");

                }


            }
            else if (scelta == "Torta")
            { //la vita sale di 2

                if (quantInv[1] > 0)//la usa solo se la ha nell inv
                {

                    Console.WriteLine("Grazie a questo invitante pezzo di torta la tua vita e salita di 2 punti");
                    statistiche[0] = statistiche[0] + 2;
                    Console.WriteLine("Adesso ammonta a: " + statistiche[0]);
                    quantInv[1] = quantInv[1] - 1;

                }
                else//non hai torta
                {

                    Console.WriteLine("Non possiedi nessun pezzo di torta");

                }



            }
            else if (scelta == "Armat")
            { //la vita sale di 3

                if (quantInv[2] > 0)
                { //la usa solo se la ha nell inv

                    Console.WriteLine("Grazie a questa vecchia e rugginosa armatura la tua vita sale di 3");
                    statistiche[0] = statistiche[0] + 3;
                    Console.WriteLine("Adesso ammonta a: " + statistiche[0]);
                    quantInv[2] = quantInv[2] - 1;

                }
                else//non hai armature
                {

                    Console.WriteLine("Non possiedi nessun pezzo di armatura");

                }



            }
            else if (scelta == "pForz")
            { //il danno aumenta di 1

                if (quantInv[3] > 0)
                { //la usa solo se la ha nell inv

                    Console.WriteLine("Grazie a questa pozione di forza il tuo danno sale di un punto");
                    statistiche[1] = statistiche[1] + 1;
                    Console.WriteLine("Adesso ammonta a: " + statistiche[1]);
                    quantInv[3] = quantInv[3] - 1;

                }
                else //non hai pozioni di forza
                {

                    Console.WriteLine("Hai finito le pozioni di forza disponibili");

                }

            }




        } //fine usaInventario

        static void inventario(string[] inv, int[] quantInv)
        { //mostra inventario 
            Console.WriteLine(" ------------------------------------------");
            for (int i = 0; i < inv.Length; i++)
            { //scorre e stampa i nomi degli oggetti


                Console.Write("|  " + inv[i] + "  |");



            }
            Console.WriteLine("");
            Console.WriteLine(" ------------------------------------------");


            for (int i = 0; i < quantInv.Length; i++) //scorre e stampa le quantita degli oggetti
            {


                Console.Write("|    " + quantInv[i] + "    |");



            }
            Console.WriteLine("");
            Console.WriteLine(" ------------------------------------------");

        } //fine mostra inventario

        static void stats(int[] statistiche)
        { //mostra statistiche

            Console.WriteLine(" -----------------------------");
            Console.WriteLine("|  Vita  ||  danno  ||  pFuga |");
            Console.WriteLine(" -----------------------------");

            for (int i = 0; i < statistiche.Length; i++)
            { //scorre e stampa le quantita delle statistiche

                Console.Write("|   " + statistiche[i] + "    |");

            }
            Console.WriteLine("");
            Console.WriteLine(" -----------------------------");
            Console.WriteLine("");
            Console.WriteLine("");

        }//fine mostra statistiche


        static string DescrizionePosto(string[] mappa, int pos)
        { //descrizione posto

            string des;

            if (mappa[pos] == "Boschi di Bordacqua")
            {

                des = "Un bosco fitto e inquietante dove i sentieri si perdono facilmente. L’atmosfera cambia: il mondo sicuro degli hobbit inizia a lasciare spazio al pericolo. Gli alberi sembrano osservare i viaggiatori.";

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


            Console.WriteLine(des);

            return des;
        } //fine descrizione posto

        ///
        ///evento casuale
        ///
        static void EventoCasuale(int[] statistiche, string[] inv, int[] quantInv, ref int pos)
        { //inizio evento



            int vMostro = 0, dMostro = 0, tiroDanno = 0;

            Random rng = new Random();
            int evento = rng.Next(1, 3);//combattimento, altri eventi

            if (evento == 1)
            {//combattimento

                string[] listaMostri = { "Balrog", "Nazgul", "Shelob", "Troll", "Warg", "Spettro", "Drago", "Ragni", "Uruk-hai" };

                string mostro = listaMostri[rng.Next(0, listaMostri.Length)];// sceglie il mostro

                Console.WriteLine("ATTENZIONE!");
                Console.WriteLine("Un " + mostro + " ti ha appena sbarrato la strada");
                Console.WriteLine("");

                Console.WriteLine("           .-\"\"\"\"-.");
                Console.WriteLine("          / _/_/_/_\\");
                Console.WriteLine("         | | O   O | |");
                Console.WriteLine("         | |   ^   | |");
                Console.WriteLine("         | |  ___  | |");
                Console.WriteLine("         | | |___| | |");
                Console.WriteLine("         | |_________|");
                Console.WriteLine("        /|   || ||   |\\");
                Console.WriteLine("       / |   || ||   | \\");
                Console.WriteLine("      |  |===|| ||===|  |");
                Console.WriteLine("      |  |   || ||   |  |");
                Console.WriteLine("      |  |   || ||   |  |");
                Console.WriteLine("      |  |   || ||   |  |");
                Console.WriteLine("      |  |   || ||   |  |");
                Console.WriteLine("      |  |   || ||   |  |");
                Console.WriteLine("      |  |___||_||___|  |");
                Console.WriteLine("       \\                /");
                Console.WriteLine("        \\____      ____/");
                Console.WriteLine("             \\____/");

                vMostro = rng.Next(6, 13);
                Console.WriteLine("");
                Console.WriteLine("----Statistiche mostro----");
                Console.WriteLine("vita:  " + vMostro);
                Console.WriteLine("");

                //Combattimento


                while (statistiche[0] > 0 && vMostro > 0)
                { //continua il ciclo finche la vita del giocatore e del mostro sono sopra lo 0

                    tiroDanno = rng.Next(1, 7);
                    dMostro = rng.Next(1, 7);

                    if (tiroDanno > dMostro) //chi fa il tiro maggiore attacca
                    {

                        if (tiroDanno >= 4)//scritte battaglia
                        {

                            Console.WriteLine("Bel Tiro");

                        }
                        else
                        {

                            Console.WriteLine("Continua Cosi, non demordere");

                        }
                        Console.WriteLine("");
                        Console.WriteLine("Con questo attacco hai totalizzato un totale di: " + statistiche[1] + " danni al mostro");
                        vMostro = vMostro - statistiche[1];
                    }
                    else
                    {

                        Console.WriteLine("Attento, il mostro ti sta attaccando!");
                        Console.WriteLine("Ti ha colpito e ti ha causato " + dMostro + " punti danno");
                        statistiche[0] = statistiche[0] - dMostro;

                    }

                    if (vMostro > 0)
                    { // se la vita del mostro e piu di 0 e la tua vita e sotto 15 ce la possibilita di fuga
                        if (statistiche[0] < 15)
                        {

                            string risposta;
                            int fuga = 0;

                            Console.WriteLine("Stai attento,");
                            Console.WriteLine("La tua vita e scesa sotto a 15");
                            Console.WriteLine("vuoi provare a fuggire? (Si o No)");
                            risposta = Console.ReadLine();

                            if (risposta == "Si")
                            {

                                if (statistiche[2] == 1) //se sei Frodo o Sam hai 1 di possibilita
                                {

                                    Console.WriteLine("Bene,");
                                    Console.WriteLine("La tua probabilita di fuga e di: " + statistiche[2] + " su 4");

                                    fuga = rng.Next(1, 5);

                                    if (fuga == statistiche[2])
                                    {
                                        Console.WriteLine("Bene, sei riuscito a fuggire");

                                        vMostro = 0;

                                    }
                                    else//non sei riuscito a fuggire
                                    {
                                        Console.WriteLine("");
                                        Console.WriteLine("Mi dispiace questa volta non ci sei riuscito e il mostro ti ha causato altri " + dMostro + " Danni");
                                        statistiche[0] = statistiche[0] - dMostro;
                                    }
                                }
                                else if (statistiche[2] == 2)
                                { //se sei merry hai 2 

                                    Console.WriteLine("Bene,");
                                    Console.WriteLine("La tua probabilita di fuga e di: " + statistiche[2] + " su 4");

                                    fuga = rng.Next(1, 3);

                                    if (fuga == statistiche[2])
                                    {
                                        Console.WriteLine("Bene, sei riuscito a fuggire");

                                        vMostro = 0;
                                    }
                                    else
                                    {

                                        Console.WriteLine("Mi dispiace questa volta non ci sei riuscito e il mostro ti ha causato altri " + dMostro + " Danni");
                                        statistiche[0] = statistiche[0] - dMostro;
                                    }

                                }

                            }

                        }
                    }

                }
                if (statistiche[0] <= 0) //hai perso
                {
                    Console.WriteLine("Mi dispiace guerriero...");
                    Console.WriteLine("Purtroppo sei stato sconfitto e il tuo viaggio finisce qui");
                    Console.WriteLine("Ritenta e sarai piu fortunato");
                    Console.WriteLine("Riprova quanto voi...");
                    Console.WriteLine("il gioco e sempore qui ad aspettarti");


                    return;
                }

                Console.WriteLine("Complimenti Guerriero");
                Console.WriteLine("Sei riuscito a vincere o scampare questo combattimento...");
                Console.WriteLine("Ma non rilassarti, ti aspettano altre sfide...");
            }

            else
            {// altri eventi
                int ev = 0;

                ev = rng.Next(1, 6);

                if (ev == 1)
                { //trovi una pozione di cura

                    int risp;


                    Console.WriteLine("            ____");
                    Console.WriteLine("           |    |");
                    Console.WriteLine("           |____|");
                    Console.WriteLine("              ||");
                    Console.WriteLine("              ||");
                    Console.WriteLine("           .-\"\"\"\"-.");
                    Console.WriteLine("         .'  ~  ~   '.");
                    Console.WriteLine("        /   ~   ~      \\");
                    Console.WriteLine("       |  ~   POZIONE   |");
                    Console.WriteLine("       |   ~    ♥    ~  |");
                    Console.WriteLine("        \\      ~      /");
                    Console.WriteLine("         '.          .'");
                    Console.WriteLine("           '-.____.-'");
                    Console.WriteLine("");
                    Console.WriteLine("Hai trovato una pozione di cura in un chiosco abbandonato li vicino");
                    Console.WriteLine("Vuoi utilizzarla(1) o metterla nell inventario(2)?");
                    Console.WriteLine("");
                    risp = Convert.ToInt32(Console.ReadLine());

                    if (risp == 1)
                    {
                        statistiche[0] = statistiche[0] + 5;
                        Console.WriteLine("hai guadagnato 5 punti vita, adesso hai: " + statistiche[0] + " punti vita totali");

                    }
                    else
                    {

                        quantInv[0] = quantInv[0] + 1;

                    }

                }
                else if (ev == 2)
                { //trovi una torta

                    int risp = 0;
                    Console.WriteLine("");
                    Console.WriteLine("               _____________");
                    Console.WriteLine("              |\\            \\");
                    Console.WriteLine("              | \\            \\");
                    Console.WriteLine("              |  \\            \\");
                    Console.WriteLine("              |   \\            \\");
                    Console.WriteLine("              |    \\            \\");
                    Console.WriteLine("              |     \\____________\\");
                    Console.WriteLine("              |     |~~~~~~~~~~~~|");
                    Console.WriteLine("              |     |============|");
                    Console.WriteLine("              |     |~~~~~~~~~~~~|");
                    Console.WriteLine("              |     |============|");
                    Console.WriteLine("              |     |~~~~~~~~~~~~|");
                    Console.WriteLine("              |_____|============|");
                    Console.WriteLine("                     \\__________/");
                    Console.WriteLine("");
                    Console.WriteLine("Mercante: Ah, giovane viaggiatore!");
                    Console.WriteLine("Mercante: Il tuo cammino sembra lungo e faticoso...");
                    Console.WriteLine("Mercante: Non temere, oggi ti offro un dono speciale.");
                    Console.WriteLine("Mercante: Una fetta della mia torta più prelibata!");
                    Console.WriteLine("Mercante: Mangiala con gioia, ti darà energia e coraggio!");
                    Console.WriteLine("Vuoi utilizzarla(1) o metterla nell inventario(2)?");
                    Console.WriteLine("");
                    risp = Convert.ToInt32(Console.ReadLine());

                    if (risp == 1)//la usi 
                    {
                        statistiche[0] = statistiche[0] + 2;
                        Console.WriteLine("");
                        Console.WriteLine("hai guadagnato 2 punti vita, adesso hai: " + statistiche[0] + " punti vita totali");
                        Console.WriteLine("");

                    }
                    else//la metti nell inv
                    {

                        quantInv[2] = quantInv[2] + 1;

                    }

                }
                else if (ev == 3) //trovi una spada
                {

                    Console.WriteLine("           /\\");
                    Console.WriteLine("          /  \\");
                    Console.WriteLine("         /    \\");
                    Console.WriteLine("        /      \\");
                    Console.WriteLine("       /        \\");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");

                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("       |        |");
                    Console.WriteLine("      /|________|\\");
                    Console.WriteLine("     /_/|______|_\\_\\");
                    Console.WriteLine("       ||      ||");
                    Console.WriteLine("       ||      ||");
                    Console.WriteLine("       ||      ||");
                    Console.WriteLine("       ||      ||");
                    Console.WriteLine("       \\/      \\/");
                    Console.WriteLine("");
                    Console.WriteLine("Il viaggiatore si muove con cautela lungo il sentiero oscuro.");
                    Console.WriteLine("I suoi occhi si posano su una figura immobile distesa a terra.");
                    Console.WriteLine("Un cadavere, vestito di stracci e polvere, giace tra le foglie morte.");
                    Console.WriteLine("Con mani tremanti, il viaggiatore si avvicina e nota un oggetto brillante accanto al corpo.");
                    Console.WriteLine("È una spada, lucida nonostante il tempo, con rune incise lungo la lama.");
                    Console.WriteLine("Il viaggiatore la raccoglie, sentendo il peso e il potere della nuova arma tra le mani.");
                    Console.WriteLine("Grazie a questa hai ottenuto un punto danno in piu");
                    Console.WriteLine("");


                    statistiche[1] = statistiche[1] + 1;//piu uno di danno

                }
                else if (ev == 4)
                { //ti cade in testa una roccia

                    Console.WriteLine("Mentre camminavi la montagna accanto a te si inizia a sgretolare..");
                    Console.WriteLine("all improvviso inizi a vedere che le rocce stavano iniziando a cadere");
                    Console.WriteLine("ad un certo punto BOOM");
                    Console.WriteLine("Una roccia ti cade in testa e ti stordisce..");
                    Console.WriteLine("Ti risvegli con una ferita e con 4 punti vita in meno");


                    statistiche[0] = statistiche[0] - 4;//ti toglie 4 di vita

                }
                else if (ev == 5)
                { //vai 2 caselle indietro

                    Console.WriteLine("Il viaggiatore, con passo deciso, inizia a salire la vecchia scala di pietra.");
                    Console.WriteLine("Ogni gradino scricchiola sotto il suo peso, e l'aria è carica di tensione.");
                    Console.WriteLine("All'improvviso, un gradino cede con un tonfo sordo!");
                    Console.WriteLine("Il viaggiatore perde l'equilibrio e scivola all'indietro, ritrovandosi due caselle più in basso.");
                    Console.WriteLine("Con un sospiro, si rialza e si prepara a riprendere il cammino, più cauto di prima.");

                    pos = pos - 2;//scala 2 posizioni

                }


            }

        }//fine evento casuale


        /// 
        ///MAIN
        ///
        static void Main(string[] args)
        { //inizio main


            //array inventario
            string[] inv = { "pCura", "Torta", "Armat", "pForz" };

            //array quantita inventario
            int[] quantInv = { 1, 2, 1, 2 };

            int[] statistiche = { 20, 5, 1 };//quantita statistiche

            int pos = 0;//posizione iniziale


            Console.WriteLine("Nelle antiche terre della Terra di Mezzo, quando le ombre si allungano e il destino del mondo è ancora incerto, un nuovo viaggio ha inizio.");
            Console.WriteLine("Davanti a te si apre un cammino di 20 caselle, ognuna carica di misteri, pericoli e scelte cruciali.");
            Console.WriteLine();

            Console.WriteLine("Il tuo obiettivo, come quello degli altri viaggiatori, è raggiungere il Monte Fato, il cuore oscuro di Mordor.");
            Console.WriteLine("Ma questo non è un semplice viaggio: lungo il percorso incontrerai creature ostili e prove che metteranno alla prova il tuo coraggio e la tua saggezza.");
            Console.WriteLine();

            Console.WriteLine("Si dice che dietro le fiamme del Monte Fato si celi un segreto antico, capace di cambiare il destino della Terra di Mezzo.");
            Console.WriteLine("Solo chi riuscirà ad arrivare fino alla fine del cammino potrà scoprire cosa si nasconde davvero oltre il fuoco e l’ombra.");
            Console.WriteLine();

            Console.WriteLine("Prepara il tuo spirito, affila i tuoi sensi e muovi il primo passo:");
            Console.WriteLine("il destino del viaggio è nelle tue mani.");

            Console.WriteLine(" ");
            Console.WriteLine(" ");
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



            Console.WriteLine("");
            Console.WriteLine("---Statistiche iniziali---");

            //questo perche frodo ha 5 di vita in piu 
            if (personaggio == "Frodo")
            {

                statistiche[0] = statistiche[0] + 5;
                Console.WriteLine("Vita = " + statistiche[0]);
            }
            else
            {

                Console.WriteLine("Vita = " + statistiche[0]);

            }

            if (personaggio == "Sam")
            { //Sam ha piu danno

                statistiche[1] = statistiche[1] + 1;
                Console.WriteLine("Danno = " + statistiche[1]);

            }
            else
            {

                Console.WriteLine("Danno = " + statistiche[1]);

            }

            if (personaggio == "Merry")
            {//Mery a piu probab di fuga

                statistiche[2] = statistiche[2] + 1;
                Console.WriteLine("Probabilita di fuga = " + statistiche[2] + " su 5");

            }
            else
            {

                Console.WriteLine("Probabilita di fuga = " + statistiche[2]);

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

            while (statistiche[0] > 0 && pos < mappa.Length - 1)
            {//continua fino alla morte o all arrivo al monte fato

                Console.WriteLine(" ");
                Console.WriteLine(" ---------------------------------------------");
                Console.WriteLine("|Adesso cosa vuoi fare?                       |");
                Console.WriteLine("|1) tira il dado e avventurati il questo mondo|");
                Console.WriteLine("|2) mostra il tuo status attuale              |");
                Console.WriteLine("|3) mostra inventario                         |");
                Console.WriteLine("|4) usa un oggetto nel tuo inventario         |");
                Console.WriteLine("|5)Vedere la tua posizione                    |");
                Console.WriteLine("|6) esci                                      |");
                Console.WriteLine(" ---------------------------------------------");


                int scelta = Convert.ToInt32(Console.ReadLine());

                if (scelta == 1)//tiri il dado e avanzi
                {

                    Random rng = new Random();
                    int tiro = rng.Next(1, 5); //dado da 1 a 4
                    pos = pos + tiro;

                    Console.WriteLine("Con questo tiro hai fatto: " + tiro);

                    if (pos >= mappa.Length)
                    {//se con il dado superi il massimo di caselle vai all ultima
                        pos = mappa.Length - 1;
                    }

                    Console.WriteLine("Adesso ti trovi a " + mappa[pos]);

                    DescrizionePosto(mappa, pos); //da una breve descrizione del posto

                    EventoCasuale(statistiche, inv, quantInv, ref pos); //eventi come combattimento e altri casuali
                }

                else if (scelta == 2)
                {// mostra statistiche

                    stats(statistiche);

                }

                else if (scelta == 3)
                {// mostra inventario


                    inventario(inv, quantInv);


                }

                else if (scelta == 4)
                { //usa oggetto inventario

                    usaInventario(inv, quantInv, statistiche);

                }
                else if (scelta == 5)
                {//dice la posizione attuale

                    Console.WriteLine("Questa e la tua posizione attuale:");
                    Console.WriteLine("");
                    Console.WriteLine("posizione: " + pos + "(" + mappa[pos] + ")");

                }

                else if (scelta == 6)
                { //esce dal gioco

                    Console.WriteLine("Peccato...");
                    Console.WriteLine("Sei uscito dal gioco");
                    Console.WriteLine("Per questa volta la tua avventura finisce qui");
                    Console.WriteLine("Ma stai tranquillo, puoi riprovare quando vuoi!!");
                    return;

                }

            }

            if (statistiche[0] > 0)
            { //solo se e vivo entra nell if

                int scelta;

                Console.WriteLine("Complimenti...");
                Console.WriteLine("Non e da tutti riuscire ad arrivare al Monte Fato");
                Console.WriteLine("La meta sognata da tutti i giocatori");
                Console.WriteLine("Ma solo una piccolissima percentuale riesce ad arrivarci...");
                Console.WriteLine("");
                Console.WriteLine("Adesso sta a te decidere...");
                Console.WriteLine("1) Vuoi semplicemente completare il gioco oppure...");
                Console.WriteLine("2) Cedere al potere dell anello e diventare il nuovo Signore Oscuro?");
                scelta = Convert.ToInt32(Console.ReadLine());

                if (scelta == 1)//vinci
                {

                    Console.WriteLine("██╗   ██╗██╗████████╗████████╗ ██████╗ ██████╗ ██╗ █████╗ ");
                    Console.WriteLine("██║   ██║██║╚══██╔══╝╚══██╔══╝██╔═══██╗██╔══██╗██║██╔══██╗");
                    Console.WriteLine("██║   ██║██║   ██║      ██║   ██║   ██║██████╔╝██║███████║");
                    Console.WriteLine("╚██╗ ██╔╝██║   ██║      ██║   ██║   ██║██╔══██╗██║██╔══██║");
                    Console.WriteLine(" ╚████╔╝ ██║   ██║      ██║   ╚██████╔╝██║  ██║██║██║  ██║");
                    Console.WriteLine("  ╚═══╝  ╚═╝   ╚═╝      ╚═╝    ╚═════╝ ╚═╝  ╚═╝╚═╝╚═╝  ╚═╝");

                }
                else
                {//fondi con l anello

                    Console.WriteLine("Bene...");
                    Console.WriteLine("adesso che sei diventato il nuovo Signore Oscuro");
                    Console.WriteLine("lotta con tutte le tue forze per sconfiggere gli altri giocatori ");
                    Console.WriteLine("Non pensare sia una passeggiata perche tutti possono vincere...");

                    Console.WriteLine("    .       ..       .");
                    Console.WriteLine("    |\\      ||      /|");
                    Console.WriteLine("    | \\     ||     / |");
                    Console.WriteLine("    |  \\    ||    /  |");
                    Console.WriteLine("    |  :\\___JL___/   |");
                    Console.WriteLine("    |  :|##XLJ: :|   |");
                    Console.WriteLine("    '\\ :|###||: X|  /'");
                    Console.WriteLine("      \\:|###||:X#| /");
                    Console.WriteLine("       |==========|");
                    Console.WriteLine("        |###XXX;;|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##Xn:: :|");
                    Console.WriteLine("        |##XU:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: n|");
                    Console.WriteLine("        |##XX:: U|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##Xn:: :|");
                    Console.WriteLine("        |##XU:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: n|");
                    Console.WriteLine("        |##XX:: U|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##XX:: :|");
                    Console.WriteLine("        |##,_,: :|");
                    Console.WriteLine("        |./ T \\.|");
                    Console.WriteLine("        || o|o |:|");
                    Console.WriteLine("        ||  |  |:|");
                    Console.WriteLine("      .============.");
                    Console.WriteLine("     .==============.");
                    Console.WriteLine("    .================.");

                    Console.WriteLine("");
                    Console.WriteLine("Questa e la tua nuova dimora,");
                    Console.WriteLine("Governa i tuoi soldati e fai in modo di non farti spodestare mai");
                    Console.WriteLine("");
                    Console.WriteLine("BUONA FORTUNA!!");




                }

            }


        }
    }
}
