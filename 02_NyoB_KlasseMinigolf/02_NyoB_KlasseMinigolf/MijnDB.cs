using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;

namespace _02_NyoB_KlasseMinigolf
{
    public class MijnDB
    {
        // Velden
        static String _mijnPad = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\C:\\Users\\Gebruiker\\OneDrive - Oscar Romerocollege\\Bureaublad\\school 26-27\\Informatica\\Minigolf.accdb\";
        OleDbConnection _mijnConnectie = new OleDbConnection(_mijnPad);

        // Methode
        /// <summary>
        /// Stuurt list door met objecten van alle spelers uit databank
        /// </summary>
        /// <returns></returns>
        public List<Speler> HaalSpelersUitDB()
        {
            List<Speler> antwoord = new List<Speler>();

            //maak sql aan
            String sql = "SELECT SpelerID, Voornaam, Achternaam, TotaalSlagen FROM Speler";

            //maak commando
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            //maak datareader aan zonder initialisatie
            OleDbDataReader mijnReader;

            //open connectie
            _mijnConnectie.Open();

            //ik initialiseer mijn reader
            mijnReader = mijnComm.ExecuteReader();

            //kijk of reader nog of al bezig is
            while(mijnReader.Read())
            {
                //vang gegevens op uit database
                //converteer ze naar juiste datatype
                //sla ze op in een variabele
                int ontvId = Convert.ToInt32(mijnReader["SpelerID"]);
                string ontvVn = Convert.ToString(mijnReader["Voornaam"]);
                string ontvAn = Convert.ToString(mijnReader["Achternaam"]);
                int ontvSlg = Convert.ToInt32(mijnReader["TotaalSlagen"]);

                //maak object van type speler
                Speler nieuweSpeler = new Speler(ontvId, ontvVn, ontvAn, ontvSlg);

                //toevoegen aan lijst
                antwoord.Add(nieuweSpeler);
            }

            //sluit connectie
            _mijnConnectie.Close(); 

            return antwoord;
        }

        /// <summary>
        /// Voegt speler toe in databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void SpelerToevInDB(Speler ontvSpeler)
        {
            //haal gegevens uit object
            string voornaam = ontvSpeler._voornaam;
            string achternaam = ontvSpeler._achternaam;

            //maak de sql aan
            string sql = $"INSERT INTO Speler (Voornaam, Achternaam) VALUES ('{voornaam}', '{achternaam}')";

            //maak commando dat deze sql uitvoerd in onze database
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            //Open connectie met de DB
            _mijnConnectie.Open();

            //Het commando haalt niets uit de database
            //en moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            //Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        /// <summary>
        /// Update speler in databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void SpelerAanpInDB(Speler ontvSpeler)
        {
            //haal gegevens uit object
            int id = ontvSpeler._spelerID;
            string voornaam = ontvSpeler._voornaam;
            string achternaam = ontvSpeler._achternaam;
            int aantalSlagen = ontvSpeler._totaalSlagen;

            //maak de sql
            string sql = $"UPDATE Speler SET Voornaam = '{voornaam}', Achternaam = '{achternaam}', TotaalSlagen = {aantalSlagen} WHERE SpelerID = {id}";

            //maak commando dat deze sql uitvoerd in onze databank
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            //Open connectie met de DB
            _mijnConnectie.Open();

            //Het commando haalt niets uit de database
            //en moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            //Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        /// <summary>
        /// Verwijdert speler uit databank
        /// </summary>
        /// <param name="ontvSpeler"></param>
        public void SpelerVerwInDB(Speler ontvSpeler)
        {
            //haal gegevens uit object
            int id = ontvSpeler._spelerID;

            //maak de sql
            string sql = $"DELETE FROM Speler WHERE SpelerID = {id}";

            //maak commando dat deze sql uitvoerd in onze databank
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            //Open connectie met de DB
            _mijnConnectie.Open();

            //Het commando haalt niets uit de database
            //en moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            //Sluit connectie met de DB
            _mijnConnectie.Close();
        }

        public void ResetSpelInDB()
        {
            //maak de sql
            string sql = $"DELETE FROM Speler";

            //maak commando dat deze sql uitvoerd in onze databank
            OleDbCommand mijnComm = new OleDbCommand(sql, _mijnConnectie);

            //Open connectie met de DB
            _mijnConnectie.Open();

            //Het commando haalt niets uit de database
            //en moet dus enkel uitgevoerd worden.
            mijnComm.ExecuteNonQuery();

            //Sluit connectie met de DB
            _mijnConnectie.Close();
        }

    }
}
