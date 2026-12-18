using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DotNet_Squad
{
    public partial class frmCalculatrice : Form
    {
        double nombre1 = 0;
        double nombre2 = 0;
        double resultat = 0;
        double memoire = 0;

        string operation = "";
        bool nouveauNombre = true;
        public frmCalculatrice()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnMMoins_Click(object sender, EventArgs e)
        {

            memoire -= Convert.ToDouble(txtAffichage.Text);
        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void txtAffichage_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblHistorique_Click(object sender, EventArgs e)
        {

        }

        private void frmCalculatrice_Load(object sender, EventArgs e)
        {


        }

        private void Chiffre_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (txtAffichage.Text == "0" || nouveauNombre)
            {
                txtAffichage.Text = btn.Text;
                nouveauNombre = false;
            }
            else
            {
                txtAffichage.Text = btn.Text;
            }
        }

        private void Operateur_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            nombre1 = Convert.ToDouble(txtAffichage.Text);

            operation = btn.Text;

            nouveauNombre = true;

        }

        private void btnEgal_Click(object sender, EventArgs e)
        {
            nombre2 = Convert.ToDouble(txtAffichage.Text);

            switch (operation)
            {
                case "+":
                    resultat = nombre1 + nombre2;
                    break;
                case "-":
                    resultat = nombre1 - nombre2;
                    break;
                case "x":
                    resultat = nombre1 * nombre2;
                    break;

                case "÷":
                    if (nombre2 == 0)
                    {
                        MessageBox.Show("Division par zéro impossible");
                        return;
                    }

                    resultat = nombre1 / nombre2;
                    break;
                default:
                    return;

            }
            txtAffichage.Text = resultat.ToString();

            nouveauNombre = true;
            operation = "";

        }

        private void btnRacine_Click(object sender, EventArgs e)
        {
            double nombre = Convert.ToDouble(txtAffichage.Text);

            if (nombre >= 0)
            {
                resultat = Math.Sqrt(nombre);

                txtAffichage.Text = resultat.ToString();
                nouveauNombre = true;
            }
            else
            {
                MessageBox.Show("Racine carrée impossible");
            }
        }

        private void btnCarre_Click(object sender, EventArgs e)
        {
            double nombre = Convert.ToDouble(txtAffichage.Text);

            resultat = nombre * nombre;

            txtAffichage.Text = resultat.ToString();
            nouveauNombre = true;
        }

        private void btnInverse_Click(object sender, EventArgs e)
        {
            double nombre = Convert.ToDouble(txtAffichage.Text);

            if (nombre != 0)
            {
                resultat = 1 / nombre;

                txtAffichage.Text = resultat.ToString();
                nouveauNombre = true;
            }
            else
            {
                MessageBox.Show("Division par zéro impossible");
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtAffichage.Text = "0";

            nombre1 = 0;
            nombre2 = 0;
            resultat = 0;

            operation = "";
            nouveauNombre = true;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtAffichage.Text = "0";
            nouveauNombre = true;
        }

        private void btnSigne_Click(object sender, EventArgs e)
        {
            double nombre = Convert.ToDouble(txtAffichage.Text);

            nombre = -nombre;

            txtAffichage.Text = nombre.ToString();
        }

        private void btnVirgule_Click(object sender, EventArgs e)
        {
            string separateur =
      System.Globalization.CultureInfo.CurrentCulture
      .NumberFormat.NumberDecimalSeparator;

            if (nouveauNombre)
            {
                txtAffichage.Text = "0" + separateur;
                nouveauNombre = false;
            }
            else if (!txtAffichage.Text.Contains(separateur))
            {
                txtAffichage.Text += separateur;
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (nouveauNombre)
                return;

            if (txtAffichage.Text.Length > 1)
            {
                txtAffichage.Text =
                    txtAffichage.Text.Substring(
                        0, txtAffichage.Text.Length - 1);
            }
            else
            {
                txtAffichage.Text = "0";
            }
        }

        private void btnMS_Click(object sender, EventArgs e)
        {

            memoire = Convert.ToDouble(txtAffichage.Text);
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            txtAffichage.Text = memoire.ToString();
            nouveauNombre = false;
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memoire = 0;
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {

            memoire += Convert.ToDouble(txtAffichage.Text);
        }
        double Lire()
        {
            double v; return double.TryParse(txtAffichage.Text, out v) ? v : 0;
        }
        void Afficher(double v)
        {
            txtAffichage.Text = v.ToString("G15");
        }

        private void btnPourcent_Click(object sender, EventArgs e)
        {
            // 200 + 10 % -> 20(10 % de 200)
            double v = (operation == "") ? 0 : nombre1 * Lire() / 100;
            Afficher(v);
            nouveauNombre = false;
        }
    }
}
