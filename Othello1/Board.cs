using Othello1;
using System;
using System.Drawing;
using System.Windows.Forms;


 

public class Board
{

    private GameForm gameform;
    public int[,] logic_board;
    Button[,] button_board;
     enum piece_type
    {
        gol = 0,
        negru = 1,
        alb = 2,
        valid = 3
    }

    public int PiesaNeagra()
    {
        return (int)piece_type.negru;
    }

    public int PiesaGoala()
    { return (int)piece_type.gol; }

    public int PiesaAlba()
    { return(int)piece_type.alb; }

    public int PiesaValida()
    { return (int)piece_type.valid; }

    

    public Board(Form f, EventHandler click_event)
    {
        gameform = (GameForm)f;
        logic_board = new int[GetSize(), GetSize()];
        button_board = new Button[gameform.GetSize(), gameform.GetSize()];
        DeseneazaButoane(gameform, click_event);
        PieseInitiale();
    }

    private void DeseneazaButoane(GameForm gameform, EventHandler click_event)
    {
        int cell_size = 50;
        int start_x = 50;
        int start_y = 50;

        for (int rand = 0; rand < this.gameform.GetSize(); rand++)
        {
            for (int col = 0; col < this.gameform.GetSize(); col++)
            {
                logic_board[rand, col] = (int)piece_type.gol;//nitializarea matricei logice 

                //initializarea matricei grafice
                Button btn = new Button();
                btn.Size = new Size(cell_size, cell_size);
                btn.Location = new Point(start_x + col * cell_size, start_y + rand * cell_size);
                btn.BackColor = Color.Green;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.Black;
                btn.FlatAppearance.BorderSize = 2;
                btn.Tag = new Point(rand, col); // salveaza pozitia
                btn.Click += click_event; //se adauga eventul de click
                button_board[rand, col] = btn;
                gameform.Controls.Add(btn);
            }
        }
    }


    public void DezactiveazaButoane()
    {
        for(int i=0; i<gameform.GetSize(); i++)
        {
            for(int j=0; j<gameform.GetSize(); j++)
            {
                button_board[i,j].Enabled = false;
            }
        }
    }

    
    public int GetSize()
    { return gameform.GetSize(); }


    private void PieseInitiale()
    {
        int centru = gameform.GetSize() / 2;
        logic_board[centru - 1, centru - 1] = (int)piece_type.alb;
        logic_board[centru - 1, centru] = (int)piece_type.negru;
        logic_board[centru, centru - 1] = (int)piece_type.negru;
        logic_board[centru, centru] = (int)piece_type.alb;
    }




    public void ActualizeazaTabla(Player curent, Player local)
    {
        for (int rand = 0; rand < gameform.GetSize(); rand++)
        {
            for (int col = 0; col < gameform.GetSize(); col++)
            {
                button_board[rand, col].BackColor = Color.Green;//default
                button_board[rand, col].Enabled = false;

                if (logic_board[rand, col] == (int)piece_type.alb || logic_board[rand, col] == (int)piece_type.negru)
                {
                    DeseneazaPiesa(button_board[rand, col], logic_board[rand, col]);//deseneaza piesele
                    button_board[rand, col].Enabled = false;
                }
                else if (logic_board[rand, col] == (int)piece_type.valid)
                {
                    if (curent == local)//face patratele galbene doar pe ecranul meu
                    {
                        button_board[rand, col].BackColor = Color.Yellow;
                        button_board[rand, col].Enabled = true;
                    }
                }
                else if (logic_board[rand, col] == (int)piece_type.gol)
                {
                    if (button_board[rand, col].BackgroundImage != null)
                    {
                        button_board[rand, col].BackgroundImage.Dispose();//se curata imaginea
                        button_board[rand, col].BackgroundImage = null;
                    }
                }
            }
        }
    }


    // deseneaza piesa pe buton
    private void DeseneazaPiesa(Button btn, int piece)
    {
        Bitmap bmp = new Bitmap(btn.Width, btn.Height);
        Graphics g = Graphics.FromImage(bmp);

        
        g.Clear(Color.Green);

        // Deseneaza piesa daca exista
        if (piece != (int)piece_type.gol)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int margin = 5;
            Rectangle circleRect = new Rectangle(margin, margin,
                                                btn.Width - 2 * margin,
                                                btn.Height - 2 * margin);

            Color pieceColor;
            if (piece == (int)piece_type.negru) pieceColor = Color.Black;
            else pieceColor = Color.White;

            using (SolidBrush brush = new SolidBrush(pieceColor))
            {
                g.FillEllipse(brush, circleRect);
            }

            // Contur pentru piesa alba
            if (piece == (int)piece_type.alb)
            {
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    g.DrawEllipse(pen, circleRect);
                }
            }
        }
        else btn.BackColor = Color.Green;

        g.Dispose();

        btn.BackgroundImage = bmp;
        btn.BackgroundImageLayout = ImageLayout.Stretch;
    }

  
}
