using System.Net;

namespace calculatrice
{
    partial class frmCalculatrice
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCalculatrice));
            lblHistorique = new Label();
            txtAffichage = new TextBox();
            btnMC = new Button();
            btnMR = new Button();
            btnMPlus = new Button();
            btnMMoins = new Button();
            btnMS = new Button();
            btnPourcent = new Button();
            btnRacine = new Button();
            btnCarre = new Button();
            btnInverse = new Button();
            btnCE = new Button();
            btnC = new Button();
            btnRetour = new Button();
            btnDiv = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMul = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnSous = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnAdd = new Button();
            btnSigne = new Button();
            btn0 = new Button();
            btnVirgule = new Button();
            btnEgal = new Button();
            SuspendLayout();
            // 
            // lblHistorique
            // 
            lblHistorique.AutoSize = true;
            lblHistorique.Location = new Point(430, 9);
            lblHistorique.Name = "lblHistorique";
            lblHistorique.Size = new Size(0, 20);
            lblHistorique.TabIndex = 0;
            // 
            // txtAffichage
            // 
            txtAffichage.BackColor = SystemColors.ActiveCaption;
            txtAffichage.BorderStyle = BorderStyle.None;
            txtAffichage.Cursor = Cursors.IBeam;
            txtAffichage.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAffichage.ForeColor = SystemColors.HotTrack;
            txtAffichage.Location = new Point(34, 32);
            txtAffichage.Name = "txtAffichage";
            txtAffichage.ReadOnly = true;
            txtAffichage.Size = new Size(446, 46);
            txtAffichage.TabIndex = 1;
            txtAffichage.Text = "0";
            txtAffichage.TextAlign = HorizontalAlignment.Right;
            // 
            // btnMC
            // 
            btnMC.BackColor = SystemColors.GradientActiveCaption;
            btnMC.ForeColor = SystemColors.HotTrack;
            btnMC.Location = new Point(34, 105);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(82, 37);
            btnMC.TabIndex = 2;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = false;
            btnMC.Click += btnMC_Click;
            // 
            // btnMR
            // 
            btnMR.BackColor = SystemColors.GradientActiveCaption;
            btnMR.ForeColor = SystemColors.HotTrack;
            btnMR.Location = new Point(125, 105);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(82, 37);
            btnMR.TabIndex = 3;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = false;
            btnMR.Click += btnMR_Click;
            // 
            // btnMPlus
            // 
            btnMPlus.BackColor = SystemColors.GradientActiveCaption;
            btnMPlus.ForeColor = SystemColors.HotTrack;
            btnMPlus.Location = new Point(216, 105);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(82, 37);
            btnMPlus.TabIndex = 4;
            btnMPlus.Text = "M+";
            btnMPlus.UseVisualStyleBackColor = false;
            btnMPlus.Click += btnMPlus_Click;
            // 
            // btnMMoins
            // 
            btnMMoins.BackColor = SystemColors.GradientActiveCaption;
            btnMMoins.ForeColor = SystemColors.HotTrack;
            btnMMoins.Location = new Point(307, 105);
            btnMMoins.Name = "btnMMoins";
            btnMMoins.Size = new Size(82, 37);
            btnMMoins.TabIndex = 5;
            btnMMoins.Text = "M-";
            btnMMoins.UseVisualStyleBackColor = false;
            btnMMoins.Click += btnMMoins_Click;
            // 
            // btnMS
            // 
            btnMS.BackColor = SystemColors.GradientActiveCaption;
            btnMS.ForeColor = SystemColors.HotTrack;
            btnMS.Location = new Point(398, 105);
            btnMS.Name = "btnMS";
            btnMS.Size = new Size(82, 37);
            btnMS.TabIndex = 6;
            btnMS.Text = "MS";
            btnMS.UseVisualStyleBackColor = false;
            btnMS.Click += btnMS_Click;
            // 
            // btnPourcent
            // 
            btnPourcent.BackColor = SystemColors.GradientActiveCaption;
            btnPourcent.ForeColor = SystemColors.HotTrack;
            btnPourcent.Location = new Point(34, 155);
            btnPourcent.Name = "btnPourcent";
            btnPourcent.Size = new Size(105, 45);
            btnPourcent.TabIndex = 7;
            btnPourcent.Text = "%";
            btnPourcent.UseVisualStyleBackColor = false;
            btnPourcent.Click += btnPourcent_Click;
            // 
            // btnRacine
            // 
            btnRacine.BackColor = SystemColors.GradientActiveCaption;
            btnRacine.ForeColor = SystemColors.HotTrack;
            btnRacine.Location = new Point(147, 155);
            btnRacine.Name = "btnRacine";
            btnRacine.Size = new Size(105, 45);
            btnRacine.TabIndex = 8;
            btnRacine.Text = "√";
            btnRacine.UseVisualStyleBackColor = false;
            btnRacine.Click += btnRacine_Click;
            // 
            // btnCarre
            // 
            btnCarre.BackColor = SystemColors.GradientActiveCaption;
            btnCarre.ForeColor = SystemColors.HotTrack;
            btnCarre.Location = new Point(260, 155);
            btnCarre.Name = "btnCarre";
            btnCarre.Size = new Size(105, 45);
            btnCarre.TabIndex = 9;
            btnCarre.Text = "x²";
            btnCarre.UseVisualStyleBackColor = false;
            btnCarre.Click += btnCarre_Click;
            // 
            // btnInverse
            // 
            btnInverse.BackColor = SystemColors.GradientActiveCaption;
            btnInverse.ForeColor = SystemColors.HotTrack;
            btnInverse.Location = new Point(373, 155);
            btnInverse.Name = "btnInverse";
            btnInverse.Size = new Size(107, 45);
            btnInverse.TabIndex = 10;
            btnInverse.Text = "1/x";
            btnInverse.UseVisualStyleBackColor = false;
            btnInverse.Click += btnInverse_Click;
            // 
            // btnCE
            // 
            btnCE.BackColor = SystemColors.GradientActiveCaption;
            btnCE.ForeColor = SystemColors.HotTrack;
            btnCE.Location = new Point(34, 208);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(105, 45);
            btnCE.TabIndex = 11;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = false;
            btnCE.Click += btnCE_Click;
            // 
            // btnC
            // 
            btnC.BackColor = SystemColors.GradientActiveCaption;
            btnC.ForeColor = SystemColors.HotTrack;
            btnC.Location = new Point(147, 208);
            btnC.Name = "btnC";
            btnC.Size = new Size(105, 45);
            btnC.TabIndex = 12;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += btnC_Click;
            // 
            // btnRetour
            // 
            btnRetour.BackColor = SystemColors.GradientActiveCaption;
            btnRetour.ForeColor = SystemColors.HotTrack;
            btnRetour.Location = new Point(260, 208);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(105, 45);
            btnRetour.TabIndex = 13;
            btnRetour.Text = "⌫";
            btnRetour.UseVisualStyleBackColor = false;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = SystemColors.GradientActiveCaption;
            btnDiv.ForeColor = SystemColors.HotTrack;
            btnDiv.Location = new Point(373, 208);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(107, 45);
            btnDiv.TabIndex = 14;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += Operateur_Click;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.GradientActiveCaption;
            btn7.ForeColor = SystemColors.HotTrack;
            btn7.Location = new Point(34, 261);
            btn7.Name = "btn7";
            btn7.Size = new Size(105, 45);
            btn7.TabIndex = 15;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += EntreeNumerique_Click;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.GradientActiveCaption;
            btn8.ForeColor = SystemColors.HotTrack;
            btn8.Location = new Point(147, 261);
            btn8.Name = "btn8";
            btn8.Size = new Size(105, 45);
            btn8.TabIndex = 16;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += EntreeNumerique_Click;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.GradientActiveCaption;
            btn9.ForeColor = SystemColors.HotTrack;
            btn9.Location = new Point(260, 261);
            btn9.Name = "btn9";
            btn9.Size = new Size(105, 45);
            btn9.TabIndex = 17;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += EntreeNumerique_Click;
            // 
            // btnMul
            // 
            btnMul.BackColor = SystemColors.GradientActiveCaption;
            btnMul.ForeColor = SystemColors.HotTrack;
            btnMul.Location = new Point(373, 261);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(107, 45);
            btnMul.TabIndex = 18;
            btnMul.Text = "×";
            btnMul.UseVisualStyleBackColor = false;
            btnMul.Click += Operateur_Click;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.GradientActiveCaption;
            btn4.ForeColor = SystemColors.HotTrack;
            btn4.Location = new Point(34, 314);
            btn4.Name = "btn4";
            btn4.Size = new Size(105, 45);
            btn4.TabIndex = 19;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += EntreeNumerique_Click;
            // 
            // btn5
            // 
            btn5.BackColor = SystemColors.GradientActiveCaption;
            btn5.ForeColor = SystemColors.HotTrack;
            btn5.Location = new Point(147, 314);
            btn5.Name = "btn5";
            btn5.Size = new Size(105, 45);
            btn5.TabIndex = 20;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += EntreeNumerique_Click;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.GradientActiveCaption;
            btn6.ForeColor = SystemColors.HotTrack;
            btn6.Location = new Point(260, 314);
            btn6.Name = "btn6";
            btn6.Size = new Size(105, 45);
            btn6.TabIndex = 21;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += EntreeNumerique_Click;
            // 
            // btnSous
            // 
            btnSous.BackColor = SystemColors.GradientActiveCaption;
            btnSous.ForeColor = SystemColors.HotTrack;
            btnSous.Location = new Point(373, 314);
            btnSous.Name = "btnSous";
            btnSous.Size = new Size(107, 45);
            btnSous.TabIndex = 22;
            btnSous.Text = "-";
            btnSous.UseVisualStyleBackColor = false;
            btnSous.Click += Operateur_Click;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.GradientActiveCaption;
            btn1.ForeColor = SystemColors.HotTrack;
            btn1.Location = new Point(34, 367);
            btn1.Name = "btn1";
            btn1.Size = new Size(105, 45);
            btn1.TabIndex = 23;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += EntreeNumerique_Click;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.GradientActiveCaption;
            btn2.ForeColor = SystemColors.HotTrack;
            btn2.Location = new Point(147, 367);
            btn2.Name = "btn2";
            btn2.Size = new Size(105, 45);
            btn2.TabIndex = 24;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += EntreeNumerique_Click;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.GradientActiveCaption;
            btn3.ForeColor = SystemColors.HotTrack;
            btn3.Location = new Point(260, 367);
            btn3.Name = "btn3";
            btn3.Size = new Size(105, 45);
            btn3.TabIndex = 25;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += EntreeNumerique_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.GradientActiveCaption;
            btnAdd.ForeColor = SystemColors.HotTrack;
            btnAdd.Location = new Point(373, 367);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(107, 45);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += Operateur_Click;
            // 
            // btnSigne
            // 
            btnSigne.BackColor = SystemColors.GradientActiveCaption;
            btnSigne.ForeColor = SystemColors.HotTrack;
            btnSigne.Location = new Point(34, 420);
            btnSigne.Name = "btnSigne";
            btnSigne.Size = new Size(105, 45);
            btnSigne.TabIndex = 27;
            btnSigne.Text = "±";
            btnSigne.UseVisualStyleBackColor = false;
            btnSigne.Click += btnSigne_Click;
            // 
            // btn0
            // 
            btn0.BackColor = SystemColors.GradientActiveCaption;
            btn0.ForeColor = SystemColors.HotTrack;
            btn0.Location = new Point(147, 420);
            btn0.Name = "btn0";
            btn0.Size = new Size(105, 45);
            btn0.TabIndex = 28;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += EntreeNumerique_Click;
            // 
            // btnVirgule
            // 
            btnVirgule.BackColor = SystemColors.GradientActiveCaption;
            btnVirgule.ForeColor = SystemColors.HotTrack;
            btnVirgule.Location = new Point(260, 420);
            btnVirgule.Name = "btnVirgule";
            btnVirgule.Size = new Size(105, 45);
            btnVirgule.TabIndex = 29;
            btnVirgule.Text = ",";
            btnVirgule.UseVisualStyleBackColor = false;
            btnVirgule.Click += EntreeNumerique_Click;
            // 
            // btnEgal
            // 
            btnEgal.BackColor = SystemColors.InactiveCaption;
            btnEgal.ForeColor = SystemColors.HotTrack;
            btnEgal.Location = new Point(373, 420);
            btnEgal.Name = "btnEgal";
            btnEgal.Size = new Size(107, 45);
            btnEgal.TabIndex = 30;
            btnEgal.Text = "=";
            btnEgal.UseVisualStyleBackColor = false;
            btnEgal.Click += Operateur_Click;
            // 
            // frmCalculatrice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(517, 495);
            Controls.Add(btnEgal);
            Controls.Add(btnVirgule);
            Controls.Add(btn0);
            Controls.Add(btnSigne);
            Controls.Add(btnAdd);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnSous);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnMul);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btnDiv);
            Controls.Add(btnRetour);
            Controls.Add(btnC);
            Controls.Add(btnCE);
            Controls.Add(btnInverse);
            Controls.Add(btnCarre);
            Controls.Add(btnRacine);
            Controls.Add(btnPourcent);
            Controls.Add(btnMS);
            Controls.Add(btnMMoins);
            Controls.Add(btnMPlus);
            Controls.Add(btnMR);
            Controls.Add(btnMC);
            Controls.Add(txtAffichage);
            Controls.Add(lblHistorique);
            ForeColor = SystemColors.HotTrack;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MaximizeBox = false;
            Name = "frmCalculatrice";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculatrice";
            KeyDown += frmCalculatrice_KeyDown;
            KeyPress += frmCalculatrice_KeyPress;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHistorique;
        private TextBox txtAffichage;

        private Button btnMC;
        private Button btnMR;
        private Button btnMPlus;
        private Button btnMMoins;
        private Button btnMS;

        private Button btnPourcent;
        private Button btnRacine;
        private Button btnCarre;
        private Button btnInverse;

        private Button btnCE;
        private Button btnC;
        private Button btnRetour;
        private Button btnDiv;

        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnMul;

        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnSous;

        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnAdd;

        private Button btnSigne;
        private Button btn0;
        private Button btnVirgule;
        private Button btnEgal;
    }
}
