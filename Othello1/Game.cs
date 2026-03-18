using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Othello1
{
    public class Game
    {
        Board board;
        
        public Game(Board board)
        {
            this.board = board;
        }


       private void StergeMiscariValide()
        {
            for (int i = 0; i < board.GetSize(); i++)
            {
                for (int j = 0; j < board.GetSize(); j++)
                {
                    if (board.logic_board[i, j] == board.PiesaValida())
                        board.logic_board[i, j] = board.PiesaGoala();
                }
            }
        }

        public bool EsteTablaPlina()
        {
            for (int i = 0; i < board.GetSize(); i++)
            {
                for (int j = 0; j < board.GetSize(); j++)
                    if (board.logic_board[i, j] == board.PiesaGoala())
                        return false;
            }
            return true;
        }

        public bool MaiSuntMutari()
        {
            for (int i = 0; i < board.GetSize(); i++)
            {
                for (int j = 0; j < board.GetSize(); j++)
                {
                    if (board.logic_board[i, j] == board.PiesaValida()) return true;
                }
            }
            return false;
        }


        public Player SchimbaPlayer(Player curent, Player negru, Player alb)
        {
            if (curent == negru) return alb;
            else return negru;
        }


        private bool ECasutaValida(int start_r, int start_c, int dr, int dc, int culoare_player, int culoare_oponent)
        {
            int r = start_r + dr;
            int c = start_c + dc;
            bool oponent_gasit = false;


            while (r >= 0 && r < board.GetSize() && c >= 0 && c < board.GetSize())
            {
                int casuta_curenta = board.logic_board[r, c];

                if (casuta_curenta == culoare_oponent)
                {
                    oponent_gasit = true; //se gaseste o piesa a oponentului
                }
                else if (casuta_curenta == culoare_player)
                {
                    //daca s-a gasit o piesa a player curent dupa ce s0-a gasit o piesa a adevrsarului
                    return oponent_gasit;
                }
                else
                {
                    return false;//caseta goala
                }

                r += dr;
                c += dc;
            }
            return false; //se iese din tabla
        }


        public void ValidareMutari(Player player_curent)
        {
            StergeMiscariValide();

            int culoare_adversar;
            if (player_curent.culoare == board.PiesaNeagra()) culoare_adversar = board.PiesaAlba();
            else culoare_adversar = board.PiesaNeagra();

            //directile in care sa verifice
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

            //parcurgere tabla
            for (int r = 0; r < board.GetSize(); r++)
            {
                for (int c = 0; c < board.GetSize(); c++)
                {
                    if (board.logic_board[r, c] == board.PiesaGoala())
                    {
                        //pt ficeare celula goala se verifica in toate directile
                        for (int i = 0; i < 8; i++)
                        {
                            if (ECasutaValida(r, c, dr[i], dc[i], player_curent.culoare, culoare_adversar))
                            {
                                board.logic_board[r, c] = board.PiesaValida();
                                break;
                            }
                        }
                    }
                }
            }
        }

        
        public void Muta(int rand, int coloana, Player curent)
        {
            board.logic_board[rand, coloana] = (int)curent.culoare;

            int culoare_adversar;

            if (curent.culoare == board.PiesaNeagra()) culoare_adversar = board.PiesaAlba();
            else culoare_adversar = board.PiesaNeagra();

            //directil de scanare
            int[] dr = { -1, 1, 0, 0, -1, -1, 1, 1 };
            int[] dc = { 0, 0, -1, 1, -1, 1, -1, 1 };

            for (int i = 0; i < 8; i++)
            {
                List<Point> de_intors = new List<Point>();
                int r = rand + dr[i];
                int c = coloana + dc[i];

                //atata timp cat nu se iese din tabla, se merge in directia curentaa
                while (r >= 0 && r < board.GetSize() && c >= 0 && c < board.GetSize())
                {
                    if (board.logic_board[r, c] == culoare_adversar)
                    {
                        //se pune piesa adversarului in lista
                        de_intors.Add(new Point(r, c));
                    }
                    else if (board.logic_board[r, c] == (int)curent.culoare)
                    {
                        //se gaseste o piesa proprie
                        foreach (Point p in de_intors)
                        {
                            //se intorc piesele adversarului din lista
                            board.logic_board[p.X, p.Y] = (int)curent.culoare;
                        }
                        break;
                    }
                    else
                    {
                        //celula goala 
                        break;
                    }

                    //se cauta in urmatoarea directie
                    r += dr[i];
                    c += dc[i];
                }
            }
        }



        public void CalculeazaScor(ref int scor_negru, ref int scor_alb)
        {
            scor_alb = 0;
            scor_negru = 0;
            for (int i = 0; i < board.GetSize(); i++)
            {
                for (int j = 0; j < board.GetSize(); j++)
                {
                    if (board.logic_board[i, j] == board.PiesaNeagra()) scor_negru++;
                    if (board.logic_board[i, j] == board.PiesaAlba()) scor_alb++;
                }
            }
        }


        public void CineACastigat(Player player_local, Player player_net)
        {
            if(player_local.scor>player_net.scor)
            {
                int diff=player_local.scor-player_net.scor;

                MessageBox.Show("Felicitari!!!\n L-ai batut pe " + player_net.nume + "\n cu " + diff + " puncte");
                Application.Exit();
            }
            else if(player_net.scor>player_local.scor)
            {
                int diff = player_net.scor - player_local.scor;

                MessageBox.Show("Offf :(\n" + "Adversarul te-a batut cu " + diff + " puncte");
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Jocul s-a terminat\n Ambii ati castigat :)");
                Application.Exit();
            }   
               
        }

    }
}


   

