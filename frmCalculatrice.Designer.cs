namespace DotNet_Squad
{
    partial class frmCalculatrice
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
            lblHistorique = new Label();
            txtAffichage = new TextBox();
            btnMC = new Button();
            btnMR = new Button();
            btnMPlus = new Button();
            btnMMoins = new Button();
            btnMS = new Button();
            btnInverse = new Button();
            btnCarre = new Button();
            btnRacine = new Button();
            btnPourcentage = new Button();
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
            lblHistorique.Location = new Point(277, 21);
            lblHistorique.Name = "lblHistorique";
            lblHistorique.Size = new Size(38, 15);
            lblHistorique.TabIndex = 0;
            lblHistorique.Text = "label1";
            lblHistorique.Click += lblHistorique_Click;
            // 
            // txtAffichage
            // 
            txtAffichage.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAffichage.Location = new Point(30, 49);
            txtAffichage.Name = "txtAffichage";
            txtAffichage.ReadOnly = true;
            txtAffichage.Size = new Size(285, 29);
            txtAffichage.TabIndex = 1;
            txtAffichage.Text = "0";
            txtAffichage.TextAlign = HorizontalAlignment.Right;
            txtAffichage.TextChanged += txtAffichage_TextChanged;
            // 
            // btnMC
            // 
            btnMC.Location = new Point(30, 84);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(59, 34);
            btnMC.TabIndex = 2;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = true;
            btnMC.Click += btnMC_Click;
            // 
            // btnMR
            // 
            btnMR.Location = new Point(95, 84);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(49, 34);
            btnMR.TabIndex = 3;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = true;
            btnMR.Click += btnMR_Click;
            // 
            // btnMPlus
            // 
            btnMPlus.Location = new Point(150, 84);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(52, 34);
            btnMPlus.TabIndex = 4;
            btnMPlus.Text = "M+";
            btnMPlus.UseVisualStyleBackColor = true;
            btnMPlus.Click += btnMPlus_Click;
            // 
            // btnMMoins
            // 
            btnMMoins.Location = new Point(207, 84);
            btnMMoins.Name = "btnMMoins";
            btnMMoins.Size = new Size(53, 34);
            btnMMoins.TabIndex = 5;
            btnMMoins.Text = "M-";
            btnMMoins.UseVisualStyleBackColor = true;
            btnMMoins.Click += btnMMoins_Click;
            // 
            // btnMS
            // 
            btnMS.Location = new Point(266, 84);
            btnMS.Name = "btnMS";
            btnMS.Size = new Size(49, 34);
            btnMS.TabIndex = 6;
            btnMS.Text = "MS";
            btnMS.UseVisualStyleBackColor = true;
            btnMS.Click += btnMS_Click;
            // 
            // btnInverse
            // 
            btnInverse.Location = new Point(254, 124);
            btnInverse.Name = "btnInverse";
            btnInverse.Size = new Size(61, 34);
            btnInverse.TabIndex = 7;
            btnInverse.Text = "1/x";
            btnInverse.UseVisualStyleBackColor = true;
            btnInverse.Click += btnInverse_Click;
            // 
            // btnCarre
            // 
            btnCarre.Location = new Point(180, 124);
            btnCarre.Name = "btnCarre";
            btnCarre.Size = new Size(68, 34);
            btnCarre.TabIndex = 8;
            btnCarre.Text = "x²";
            btnCarre.UseVisualStyleBackColor = true;
            btnCarre.Click += btnCarre_Click;
            // 
            // btnRacine
            // 
            btnRacine.Location = new Point(107, 124);
            btnRacine.Name = "btnRacine";
            btnRacine.Size = new Size(71, 34);
            btnRacine.TabIndex = 9;
            btnRacine.Text = "√";
            btnRacine.UseVisualStyleBackColor = true;
            btnRacine.Click += btnRacine_Click;
            // 
            // btnPourcentage
            // 
            btnPourcentage.Location = new Point(30, 124);
            btnPourcentage.Name = "btnPourcentage";
            btnPourcentage.Size = new Size(71, 34);
            btnPourcentage.TabIndex = 10;
            btnPourcentage.Text = "%";
            btnPourcentage.UseVisualStyleBackColor = true;
            btnPourcentage.Click += btnPourcent_Click;
            // 
            // btnCE
            // 
            btnCE.Location = new Point(30, 164);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(71, 34);
            btnCE.TabIndex = 11;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += btnCE_Click;
            // 
            // btnC
            // 
            btnC.Location = new Point(107, 164);
            btnC.Name = "btnC";
            btnC.Size = new Size(71, 34);
            btnC.TabIndex = 12;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btnRetour
            // 
            btnRetour.Location = new Point(180, 164);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(68, 34);
            btnRetour.TabIndex = 13;
            btnRetour.Text = "⌫";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnSupprimer_Click;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(254, 164);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(61, 34);
            btnDiv.TabIndex = 14;
            btnDiv.Text = "÷";
            btnDiv.UseVisualStyleBackColor = true;
            btnDiv.Click += Operateur_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(30, 204);
            btn7.Name = "btn7";
            btn7.Size = new Size(71, 34);
            btn7.TabIndex = 15;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Chiffre_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(107, 204);
            btn8.Name = "btn8";
            btn8.Size = new Size(71, 34);
            btn8.TabIndex = 16;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Chiffre_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(180, 204);
            btn9.Name = "btn9";
            btn9.Size = new Size(68, 34);
            btn9.TabIndex = 17;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Chiffre_Click;
            // 
            // btnMul
            // 
            btnMul.Location = new Point(254, 204);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(61, 34);
            btnMul.TabIndex = 18;
            btnMul.Text = "x";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += Operateur_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(30, 244);
            btn4.Name = "btn4";
            btn4.Size = new Size(71, 34);
            btn4.TabIndex = 19;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Chiffre_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(107, 244);
            btn5.Name = "btn5";
            btn5.Size = new Size(71, 34);
            btn5.TabIndex = 20;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Chiffre_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(180, 244);
            btn6.Name = "btn6";
            btn6.Size = new Size(68, 34);
            btn6.TabIndex = 21;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Chiffre_Click;
            // 
            // btnSous
            // 
            btnSous.Location = new Point(254, 244);
            btnSous.Name = "btnSous";
            btnSous.Size = new Size(61, 34);
            btnSous.TabIndex = 22;
            btnSous.Text = "-";
            btnSous.UseVisualStyleBackColor = true;
            btnSous.Click += Operateur_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(30, 284);
            btn1.Name = "btn1";
            btn1.Size = new Size(71, 34);
            btn1.TabIndex = 23;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Chiffre_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(107, 284);
            btn2.Name = "btn2";
            btn2.Size = new Size(71, 34);
            btn2.TabIndex = 24;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Chiffre_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(180, 284);
            btn3.Name = "btn3";
            btn3.Size = new Size(68, 34);
            btn3.TabIndex = 25;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Chiffre_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(254, 284);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(61, 34);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += Operateur_Click;
            // 
            // btnSigne
            // 
            btnSigne.Location = new Point(30, 324);
            btnSigne.Name = "btnSigne";
            btnSigne.Size = new Size(71, 34);
            btnSigne.TabIndex = 27;
            btnSigne.Text = "±";
            btnSigne.UseVisualStyleBackColor = true;
            btnSigne.Click += btnSigne_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(107, 324);
            btn0.Name = "btn0";
            btn0.Size = new Size(71, 34);
            btn0.TabIndex = 28;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Chiffre_Click;
            // 
            // btnVirgule
            // 
            btnVirgule.Location = new Point(180, 324);
            btnVirgule.Name = "btnVirgule";
            btnVirgule.Size = new Size(68, 34);
            btnVirgule.TabIndex = 29;
            btnVirgule.Text = ",";
            btnVirgule.UseVisualStyleBackColor = true;
            btnVirgule.Click += btnVirgule_Click;
            // 
            // btnEgal
            // 
            btnEgal.Location = new Point(254, 324);
            btnEgal.Name = "btnEgal";
            btnEgal.Size = new Size(61, 34);
            btnEgal.TabIndex = 30;
            btnEgal.Text = "=";
            btnEgal.UseVisualStyleBackColor = true;
            btnEgal.Click += btnEgal_Click;
            // 
            // frmCalculatrice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(333, 380);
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
            Controls.Add(btnPourcentage);
            Controls.Add(btnRacine);
            Controls.Add(btnCarre);
            Controls.Add(btnInverse);
            Controls.Add(btnMS);
            Controls.Add(btnMMoins);
            Controls.Add(btnMPlus);
            Controls.Add(btnMR);
            Controls.Add(btnMC);
            Controls.Add(txtAffichage);
            Controls.Add(lblHistorique);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "frmCalculatrice";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculatrice";
            Load += frmCalculatrice_Load;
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
        private Button btnInverse;
        private Button btnCarre;
        private Button btnRacine;
        private Button btnPourcentage;
        private Button btnCE;
        private Button btnC;
        private Button btnRetour;
        private Button btnDiv;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button button5;
        private Button btnMul;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnSous;
        private Button btn1;
        private Button btn2;
        private Button button1;
        private Button button2;
        private Button btn3;
        private Button btnAdd;
        private Button btnSigne;
        private Button btn0;
        private Button btnVirgule;
        private Button btnEgal;
    }
}