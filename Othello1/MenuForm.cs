using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Othello1
{
    public partial class MenuForm : Form
    {
        bool sunt_host;
        string ip;
        string nume;



        public MenuForm()
        {
            InitializeComponent();
        }

        
        public bool ReturnHost() { return  sunt_host; }

        public string ReturnName() { return nume; }

        public string ReturnIP() { return ip; }
        

        private bool NumeValid()
        {
            if(string.IsNullOrWhiteSpace(name_box.Text))
            {
                MessageBox.Show("Hai totusi, spune-mi cum te numesti. Promit sa nu zic nimanui :~/");
                name_box.Focus();
                return false;
            }
            return true;
        }


        //pt jucatorul care se conecteaza
        private void join_btn_Click(object sender, EventArgs e)
        {
            if (!NumeValid()) return;

            sunt_host = false;
            nume= name_box.Text;

            ip = Interaction.InputBox("Introdu IP-ul:", " ","192.168.1.8");
            if (string.IsNullOrWhiteSpace(ip)) return;

            this.DialogResult = DialogResult.OK;
        }


        //pt host
        private void host_btn_Click(object sender, EventArgs e)
        {
            if (!NumeValid()) return;

            ip = NetworkManager.AflaIp();

            nume=name_box.Text;
            sunt_host = true;

            MessageBox.Show("Salut  " + nume + "!\n"
                + "Transmite partenerului acest IP: \n"
                + ip);

            
             this.DialogResult = DialogResult.OK;
        }
    }
}
