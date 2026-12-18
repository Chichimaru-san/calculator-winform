using System;
using System.Globalization;
using System.Windows.Forms;

namespace calculatrice
{
    public partial class frmCalculatrice : Form
    {
        double val1 = 0;
        string operateur = "";
        bool nouvelleSaisie = true;
        double memoire = 0;
        readonly string sep = ",";

        public frmCalculatrice()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void frmCalculatrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            Button? boutonCible = e.KeyChar switch
            {
                '0' => btn0,
                '1' => btn1,
                '2' => btn2,
                '3' => btn3,
                '4' => btn4,
                '5' => btn5,
                '6' => btn6,
                '7' => btn7,
                '8' => btn8,
                '9' => btn9,
                ',' => btnVirgule,
                _ => null
            };

            if (boutonCible != null)
            {
                e.Handled = true;
                EntreeNumerique_Click(boutonCible, EventArgs.Empty);
            }
        }

        //      calculatrice

        private void EntreeNumerique_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            string chiffre = b.Text;

            if (chiffre == sep)
            {
                if (txtAffichage.Text == "0")
                    txtAffichage.Text = "0" + sep;
                else if (!txtAffichage.Text.Contains(sep))
                    txtAffichage.Text += sep;
                return;
            }

            if (nouvelleSaisie || txtAffichage.Text == "0")
                txtAffichage.Text = chiffre;
            else
                txtAffichage.Text += chiffre;
            nouvelleSaisie = false;
        }



        private void Operateur_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            double.TryParse(txtAffichage.Text, out double valAffichee);
            if (operateur != "" && !nouvelleSaisie)
            {
                double? resultat = Calculer(val1, valAffichee, operateur);
                if (resultat == null) Erreur("Division impossible");
                val1 = resultat.Value;
                Afficher(val1);

            }
            else
            {
                val1 = Evaluer();
            }
            operateur = b.Text;
            lblHistorique.Text = b.Text == "=" ?
                "" :
                val1.ToString("G15") + " " + operateur;
            nouvelleSaisie = true;
        }

        //              UTILS
        double? Calculer(double a, double b, string op) {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "×": return a * b;
                case "÷": return (b == 0) ? (double?)null : a / b;
            }
            return b;
        }

        void Afficher(double val)
        {
            txtAffichage.Text = val.ToString();
        }
        void Erreur(string message) {
            txtAffichage.Text = message;
            lblHistorique.Text = "";
            operateur = "";
            val1 = 0; nouvelleSaisie = true;
        }
        double Evaluer()
        {
            double val;
            return double.TryParse(txtAffichage.Text, out val) ? val : 0;
        }

        //      Suppression
        private void btnCE_Click(object sender, EventArgs e) { // del valAffichee
            txtAffichage.Text = "0";
            nouvelleSaisie = true;
        }

        private void btnC_Click(object sender, EventArgs e) // del all
        {
            txtAffichage.Text = "0";
            lblHistorique.Text = "";
            val1 = 0;
            operateur = "";
            nouvelleSaisie = true;
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (nouvelleSaisie) return;
            string t = txtAffichage.Text;
            t = t.Substring(0, t.Length - 1);
            if (t == "" || t == "-")
            {
                t = "0";
                nouvelleSaisie = true;
            }
            txtAffichage.Text = t;
        }

        private void btnSigne_Click(object sender, EventArgs e)
        {
            double v = Evaluer();
            if (v != 0) Afficher(-v);
        }

        private void btnPourcent_Click(object sender, EventArgs e)
        {
            double v = (operateur == "") ? 0 : val1 * Evaluer() / 100;
            Afficher(v);
            nouvelleSaisie = false;
        }

        private void btnRacine_Click(object sender, EventArgs e)
        {
            double v = Evaluer();
            if (v < 0) Erreur("Calcul impossible");
            Afficher(Math.Sqrt(v));
            nouvelleSaisie = true;
        }

        private void btnCarre_Click(object sender, EventArgs e) {
            double v = Evaluer();
            Afficher(v * v);
            nouvelleSaisie = true;
        }

        private void btnInverse_Click(object sender, EventArgs e)
        {
            double v = Evaluer();
            if (v == 0) { Erreur("Division impossible");
                return;
            }
            Afficher(1 / v);
            nouvelleSaisie = true;
        }

    


    //      Memoire
        private void btnMC_Click(object sender, EventArgs e)
        {
            memoire = 0;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            Afficher(memoire);
            nouvelleSaisie = true;
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {
            memoire += Evaluer();
            nouvelleSaisie = true;
        }

        private void btnMMoins_Click(object sender, EventArgs e)
        {
            memoire -= Evaluer();
            nouvelleSaisie = true;
        }

        private void btnMS_Click(object sender, EventArgs e) 
        {
            memoire = Evaluer();
            nouvelleSaisie = true; 
        }
    }

}
