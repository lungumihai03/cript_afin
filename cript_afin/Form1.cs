using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace cript_afin
{
    public partial class Form1 : Form
    {
        char[] alfabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private int n;
        int alfa = 0;
        public Form1()
        {
            InitializeComponent();
            n = alfabet.Length;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private int InversModular(int a, int n)
        {
            int t = 0, newT = 1;
            int r = n, newR = a;

            while (newR != 0)
            {
                int quotient = r / newR;
                (t, newT) = (newT, t - quotient * newT);
                (r, newR) = (newR, r - quotient * newR);
            }

            if (r > 1) throw new Exception($"{a} nu are invers modular.");
            if (t < 0) t = t + n;

            return t;
        }
        private string Criptare(string text, int a, int b)
        {
            text = text.ToUpper();
            string rezultat = "";

            foreach (char c in text)
            {
                int poz = Array.IndexOf(alfabet, c);
                if (poz >= 0)
                {
                    int criptat = (a * poz + b) % n;
                    rezultat += alfabet[criptat];
                }
                else
                {
                    rezultat += c; 
                }
            }

            return rezultat;
        }
        private string Decriptare(string text, int a, int b)
        {
            text = text.ToUpper();
            string rezultat = "";
            int inversA = InversModular(a, n);

            foreach (char c in text)
            {
                int poz = Array.IndexOf(alfabet, c);
                if (poz >= 0)
                {
                    int decriptat = (inversA * (poz - b + n)) % n;
                    rezultat += alfabet[decriptat];
                }
                else
                {
                    rezultat += c;
                }
            }

            return rezultat;
        }
        private void btnCriptare_Click(object sender, EventArgs e)
        {
            if (alfa == 1)
            {
                int nr = txtAlfa.Text.Length;
                if (nr == 0)
                {
                    MessageBox.Show("Introduceti ceva in alfabet");
                    return;
                }
                alfabet = txtAlfa.Text.ToUpper().ToCharArray();
            }
            label4.Text = "Textul criptat este:";
            try
            {
                int a = int.Parse(txtA.Text);
                int b = int.Parse(txtB.Text);
                string textClar = txtInput.Text;

                string textCriptat = Criptare(textClar, a, b);
                txtOutput.Text = textCriptat;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnDecriptare_Click(object sender, EventArgs e)
        {
            if (alfa == 1)
            {
               int nr = txtAlfa.Text.Length;
                if (nr == 0)
                {
                    MessageBox.Show("Introduceti ceva in alfabet");
                    return;
                }
                alfabet = txtAlfa.Text.ToUpper().ToCharArray();
            }
            label4.Text = "Textul decriptat este:";
            try
            {
                int a = int.Parse(txtA.Text);
                int b = int.Parse(txtB.Text);
                string textCriptat = txtInput.Text;

                string textDecriptat = Decriptare(textCriptat, a, b);
                txtOutput.Text = textDecriptat;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtAlfa.Visible = true;
                alfa = 1;
                txtAlfa.Text = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            }
            else
            {
                alfa = 0;
                txtAlfa.Visible = false;
            }
        }
    }
}
