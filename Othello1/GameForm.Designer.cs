namespace Othello1
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rand = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.culoare_label = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.scorLocal = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.scorNet = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rand
            // 
            this.rand.AutoSize = true;
            this.rand.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rand.Location = new System.Drawing.Point(23, 9);
            this.rand.Name = "rand";
            this.rand.Size = new System.Drawing.Size(64, 23);
            this.rand.TabIndex = 0;
            this.rand.Text = "Rand:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(93, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(265, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Culoarea ta:";
            // 
            // culoare_label
            // 
            this.culoare_label.AutoSize = true;
            this.culoare_label.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.culoare_label.Location = new System.Drawing.Point(399, 11);
            this.culoare_label.Name = "culoare_label";
            this.culoare_label.Size = new System.Drawing.Size(66, 23);
            this.culoare_label.TabIndex = 3;
            this.culoare_label.Text = "label3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(23, 667);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Scorul tau:";
            // 
            // scorLocal
            // 
            this.scorLocal.AutoSize = true;
            this.scorLocal.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scorLocal.Location = new System.Drawing.Point(145, 667);
            this.scorLocal.Name = "scorLocal";
            this.scorLocal.Size = new System.Drawing.Size(66, 23);
            this.scorLocal.TabIndex = 5;
            this.scorLocal.Text = "label4";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(343, 667);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Scor Adversar: ";
            // 
            // scorNet
            // 
            this.scorNet.AutoSize = true;
            this.scorNet.Font = new System.Drawing.Font("MV Boli", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scorNet.Location = new System.Drawing.Point(508, 667);
            this.scorNet.Name = "scorNet";
            this.scorNet.Size = new System.Drawing.Size(66, 23);
            this.scorNet.TabIndex = 7;
            this.scorNet.Text = "label5";
            // 
            // GameForm
            // 
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(804, 716);
            this.Controls.Add(this.scorNet);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.scorLocal);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.culoare_label);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rand);
            this.Name = "GameForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GameForm_FormClosing);
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }



        #endregion

        private System.Windows.Forms.Label rand;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label culoare_label;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label scorLocal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label scorNet;
    }
}

