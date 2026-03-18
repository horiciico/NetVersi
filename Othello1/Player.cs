using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Othello1
{
    public abstract class Player
    {
        public string nume;
        public int scor;
        public int culoare;

        //pt clasa LocalPlayer
        public bool a_ales = false;
        public int rand_ales;
        public int coloana_aleasa;


        public Player(int color, string nume)
        {
            culoare =  color;
            this.nume = nume;
        }


        public abstract Task<(int row, int col)> GetMove();//metoda virtuala care va fi implementata in clasele derivate

        public string GetName() { return this.nume; }
    }



    public class NetworkPlayer : Player
    {
        
        private NetworkManager net_namager;
        public NetworkPlayer(int culoare, string nume, NetworkManager nm) : base(culoare, nume)
        {
            net_namager = nm;
        }

        public override async Task<(int row, int col)> GetMove()
        {
           
            string date_primite = await net_namager.ReceiveMove();

            //se transforma datele primite in coordonate
            string[] bucati = date_primite.Split(',');
            int r = int.Parse(bucati[0]);
            int c = int.Parse(bucati[1]);

            return (r, c);
        }
    }




    public class LocalPlayer : Player
    {
        
        public LocalPlayer(int culoare, string nume) : base(culoare, nume) { }

        public override async Task<(int row, int col)> GetMove()
        {
            a_ales = false;
           
            while (!a_ales)//cat timp LocaLPlayer nu a ales, nu se face nimic
            {
                await Task.Delay(100); // pauza ca sa nu se blocheze fereastra
            }
            return (rand_ales, coloana_aleasa);
        }



    }
}
