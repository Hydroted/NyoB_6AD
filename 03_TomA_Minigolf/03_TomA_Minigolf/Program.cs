using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;
using _02_NyoB_KlasseMinigolf;

namespace _03_TomA_Minigolf
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SpelFormulier());
        }

        // Velden
        static List<Speler> _spelers = new List<Speler>();
        static MijnDB _database = new MijnDB();

        // Functies
        /// <summary>
        /// spel wordt gereset, gegevens in database worden verwijdert
        /// </summary>
        static public void ResetSpel()
        {
            //roep reset functie op uit onze persistent laag
            _database.ResetSpelInDB();

            //vul lijst opnieuw zodat spelers uit de lijst zijn
            VulLijst();
        }

        /// <summary>
        /// haalt gegevens uit databank
        /// </summary>
        static public void VulLijst()
        {
            _spelers = _database.HaalSpelersUitDB();
        }

        /// <summary>
        /// ontvangt gegevens van gebruiker
        /// maakt er object van
        /// stuurt dit door naar database
        /// </summary>
        /// <param name="ontvVn">voornaam van de speler</param>
        /// <param name="ontvAn">achternaam van de speler</param>
        static public void SpelerToevoegen(String ontvVn, String ontvAn)
        {
            //nieuw object maken 
            Speler nieuweSpeler = new Speler(ontvVn, ontvAn);

            //stuur dit door naar persistent
            _database.SpelerToevInDB(nieuweSpeler);

            //pas lijst met spelers aan 
            VulLijst();
        }

        /// <summary>
        /// stuurt lijst door met volledige naam van alle gebruikers
        /// </summary>
        /// <returns></returns>
        static public List<String> LijstMetNamen()
        {
            List<string> antwoord = new List<string>();

            //zorg dat lijst gevuld is met nieuwste gegevens uit de database
            VulLijst();

            //overloop lijst met spelers en voeg naam toe aan nieuwe lijst
            foreach(Speler s in _spelers)
            {
                //neem naam van speler en voeg toe aan lijst
                antwoord.Add(s.VolledigeNaam());
            }

            //stuur antwoord door
            return antwoord;
        }

        /// <summary>
        /// ontvangt gegevens van gebruiker
        /// maakt er juist object van
        /// stuurt door naar database
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <param name="ontvVn"></param>
        /// <param name="ontvAN"></param>
        static public void SpelerAanpassen(int ontvIndex, String ontvVn, String ontvAn)
        {
            //maak nieuw object
            Speler nieuweSpeler = new Speler(_spelers[ontvIndex]._spelerID, ontvVn, ontvAn, _spelers[ontvIndex]._totaalSlagen);

            //doorsturen naar database
            _database.SpelerAanpInDB(nieuweSpeler);

            //Zorg dat lijst met spelers aangepast wordt
            VulLijst();

            /*
                //andere methode
                _spelers[ontvIndex]._voornaam = ontvVn;
                _spelers[ontvIndex]._achternaam = ontvAn;

                //andere methode doorsturen
                _database.SpelerAanpInDB(_spelers[ontvIndex]);
            */
        }

        /// <summary>
        /// verwijder gekozen speler uit database
        /// update lijst met spelers
        /// </summary>
        /// <param name="ontvIndex"></param>
        static public void SpelerVerwijderen(int ontvIndex)
        {
            //verwijderen uit database
            _database.SpelerVerwInDB(_spelers[ontvIndex]);

            //update lijst met spelers
            VulLijst();
        }

        /// <summary>
        /// ontvangt extra slagen voor gebruiker en past aan in database
        /// </summary>
        /// <param name="ontvIndex"></param>
        /// <param name="aantalSlagen"></param>
        static public void VoegSlagenToe(int ontvIndex, int aantalSlagen)
        {
            //voeg slagen toe bij juiste speler
            _spelers[ontvIndex].SlagenToevoegen(aantalSlagen);

            //update deze speler in database
            _database.SpelerAanpInDB(_spelers[ontvIndex]);
        }

        /// <summary>
        /// overloop lijst met spelers en voeg hun volledige gegevens toe aan de string
        /// </summary>
        /// <returns></returns>
        static public String ToonGegevens()
        {
            //maak de return value
            String antwoord = "";

            //overloop lijst
            foreach (Speler s in _spelers)
            {
                //neem alle gegevens van speler en voeg toe aan
                //antwoordstring zonder hem volledig over te schrijven
                antwoord += s.Allegegevens();
            }

            //stuur antwoord door
            return antwoord;
        }

    }
}
