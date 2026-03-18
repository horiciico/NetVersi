using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Othello1
{

    public partial class GameForm : Form
    {
        int board_size = 8;
        Board board;
        Game game;
        Player player_local;
        Player player_net;
        Player player_curent;
        NetworkManager netmanager = new NetworkManager();
        private bool conexiune_sabilita = false;
        private string save_name;
        private bool save_host;
        private string save_ip;

        public GameForm(string name, bool host, string ip)
        {
            InitializeComponent();

            this.save_name = name;
            this.save_host = host;
            this.save_ip = ip;
        }

        private async void ConfigureazaJucatori(bool host, string nume, string ip)
        {
            try
            {
                conexiune_sabilita = false;

                if (host)
                {
                    ShowBoardSizeDialog();//gazda alege dimensiunea

                    await netmanager.StartServer(8888);
                    await netmanager.TrimiteDimensiune(board_size.ToString());//se trimite dimensiunea tablei

                    player_local = new LocalPlayer(1, nume);
                    player_net = new NetworkPlayer(2, "Adversar", netmanager);
                    player_curent = player_local;
                    culoare_label.Text = " negru";
                }
                else
                { 
                    if(!await netmanager.ConnectWithTimeoutAsync(ip, 8888, 60))
                        Application.Exit();
                    string dim = await netmanager.PrimesteDimensiune();
                    board_size = int.Parse(dim);
                    
                    player_net = new NetworkPlayer(1, "Adversar", netmanager);
                    player_local = new LocalPlayer(2, nume);
                    player_curent = player_net;
                    culoare_label.Text = " alb";
                }

                conexiune_sabilita = true;//s-a stabilit conexiunea

                board = new Board(this, GestionareClick);
                game = new Game(board);

                board.DezactiveazaButoane();
                game.ValidareMutari(player_curent);
                board.ActualizeazaTabla(player_curent, player_local);

                GameLoop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
                this.Close();
            }
        }

       
        private void GestionareClick(object sender, EventArgs e)
        {
            if (!conexiune_sabilita) return;

            if (player_curent == player_local)
            {
                Button btn = (Button)sender;
                Point pos = (Point)btn.Tag;

                player_local.rand_ales = pos.X;
                player_local.coloana_aleasa = pos.Y;
                player_local.a_ales = true;
            }
        }


        public async Task GameLoop()
        {
            while (!game.EsteTablaPlina())
            {
                game.ValidareMutari(player_curent);
                board.ActualizeazaTabla(player_curent, player_local);
               
                if(!game.MaiSuntMutari()) 
                {
                    break;
                }


                //asteapta mutarea de la playerul curent, indiferent daca e local sau network
                var (r, c) = await player_curent.GetMove();

                game.Muta(r, c, player_curent);
                board.ActualizeazaTabla(player_curent, player_local);
                board.DezactiveazaButoane();

                if (player_curent is LocalPlayer)
                {
                    await netmanager.SendMove(r, c);//trimite mutarea prin net
                }


                if (player_local.culoare == board.PiesaNeagra())
                    game.CalculeazaScor(ref player_local.scor, ref player_net.scor);
                else game.CalculeazaScor(ref player_net.scor, ref player_local.scor);

                scorLocal.Text = player_local.scor.ToString();
                scorNet.Text = player_net.scor.ToString();

                player_curent = game.SchimbaPlayer(player_curent, player_net, player_local);
                label1.Text = player_curent.GetName();
            }

            game.CineACastigat(player_local, player_net);
            Application.Exit();
        }


        private void ShowBoardSizeDialog()
        {
            //se creaza un dialogbxo
            Form popUp = new Form();
            popUp.Text = "Seteaza dimensiunea tablei:";
            popUp.Size = new Size(350, 175);
            popUp.StartPosition = FormStartPosition.CenterScreen;
            popUp.FormBorderStyle = FormBorderStyle.FixedDialog;
            popUp.MaximizeBox = false;
            popUp.MinimizeBox = false;

            // labelul
            Label label = new Label();
            label.Text = "Alege dimensiune:";
            label.Location = new Point(20, 20);
            label.AutoSize = true;
            popUp.Controls.Add(label);

            // dropdown
            ComboBox optiuni = new ComboBox();
            optiuni.Location = new Point(20, 50);
            optiuni.Width = 150;
            optiuni.DropDownStyle = ComboBoxStyle.DropDownList; // Nu permite editare manuală

            // adauga optiunile
            optiuni.Items.Add("8 x 8");
            optiuni.Items.Add("10 x 10");
            optiuni.Items.Add("12 x 12");
            optiuni.SelectedIndex = 0; // Selectează implicit 8x8
            popUp.Controls.Add(optiuni);

            // buton ok
            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Location = new Point(180, 50);
            btnOK.DialogResult = DialogResult.OK;
            popUp.Controls.Add(btnOK);
            popUp.AcceptButton = btnOK;  

            //afisaza dialogbox
            if (popUp.ShowDialog() == DialogResult.OK)
            {
                string selected = optiuni.SelectedItem.ToString();
                board_size = int.Parse(selected.Split('x')[0]);
            }
        }

        public int GetSize() { return board_size; }

        private void GameForm_Load(object sender, EventArgs e)
        {
            ConfigureazaJucatori(save_host, save_name, save_ip);
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            netmanager.ElibereazaResurse();
        }
    }
}
