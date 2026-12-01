
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Cakes
{
    public partial class Form1 : Form
    {

        private List<int> mennyisegek = new List<int>();

        private readonly List<Suti> sutikLista = new List<Suti>();

        public Form1()
        {
            InitializeComponent();

            button1.MouseClick += button1_MouseClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using StreamReader sr =
                new StreamReader("sutemenyek.txt", Encoding.UTF8);

            string? sor;

            while ((sor = sr.ReadLine()) != null)
            {
                Suti suti = new Suti(sor);
                sutikLista.Add(suti);
            }
        }

        public class Suti
        {
            public string Nev { get; set; }
            public int Ar { get; set; }

            public Suti(string sor)
            {
                string[] adatok = sor.Split(';');

                Nev = adatok[0];
                Ar = int.Parse(adatok[1]);
            }
        }


        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox1.Checked = true;
            }
            else
            {
                checkBox1.Checked = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox2.Checked = true;
            }
            else
            {
                checkBox2.Checked = false;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                checkBox3.Checked = true;
            }
            else
            {
                checkBox3.Checked = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                checkBox4.Checked = true;
            }
            else
            {
                checkBox4.Checked = false;
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                checkBox5.Checked = true;
            }
            else
            {
                checkBox5.Checked = false;
            }
        }

        int somloiOsszeg = 0;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked &&
                int.TryParse(textBox1.Text, out int somloi))
            {
                somloiOsszeg = somloi * 300;
            }
            else
            {
                somloiOsszeg = 0;
            }
        }

        int rakocziOsszeg = 0;
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked &&
                int.TryParse(textBox2.Text, out int rakoczi))
            {
                rakocziOsszeg = rakoczi * 280;
            }
            else
            {
                rakocziOsszeg = 0;
            }
        }

        int csokiOsszeg = 0;
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked &&
                int.TryParse(textBox3.Text, out int csoki))
            {
                csokiOsszeg = csoki * 350;
            }
            else
            {
                csokiOsszeg = 0;
            }
        }

        int marcipanOsszeg = 0;
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked &&
                int.TryParse(textBox4.Text, out int marcipan))
            {
                marcipanOsszeg = marcipan * 400;
            }
            else
            {
                marcipanOsszeg = 0;
            }
        }

        int eszterhazyOsszeg = 0;
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked &&
                int.TryParse(textBox5.Text, out int eszterhazy))
            {
                eszterhazyOsszeg = eszterhazy * 400;
            }
            else
            {
                eszterhazyOsszeg = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Áfás számla igénybe vétele");

            if (!checkBox1.Checked &&
                !checkBox2.Checked &&
                !checkBox3.Checked &&
                !checkBox4.Checked &&
                !checkBox5.Checked)
            {
                MessageBox.Show("Válasszon ki egy süteményt a rendelés leadásához!");
            }
            else
            {
                if (checkBox1.Checked)
                {
                    MessageBox.Show($"A végösszeg: {somloiOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked)
                {
                    MessageBox.Show($"A végösszeg: {rakocziOsszeg} Forint.");
                    return;
                }
                if (checkBox3.Checked)
                {
                    MessageBox.Show($"A végösszeg: {csokiOsszeg} Forint.");
                    return;
                }
                if (checkBox4.Checked)
                {
                    MessageBox.Show($"A végösszeg: {marcipanOsszeg} Forint.");
                    return;
                }
                if (checkBox5.Checked)
                {
                    MessageBox.Show($"A végösszeg:  {eszterhazyOsszeg} Forint.");
                    return;
                }

                int vegOsszeg = 0;


                // 2-es tagok
                if (checkBox1.Checked && checkBox2.Checked)
                {
                    somloiOsszeg += rakocziOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox3.Checked)
                {
                    somloiOsszeg += csokiOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox4.Checked)
                {
                    somloiOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox3.Checked)
                {
                    rakocziOsszeg += csokiOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox4.Checked)
                {
                    rakocziOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox5.Checked)
                {
                    rakocziOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox3.Checked && checkBox4.Checked)
                {
                    csokiOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox3.Checked && checkBox5.Checked)
                {
                    csokiOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox4.Checked && checkBox5.Checked)
                {
                    marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }

                // 3-as tagok
                if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += csokiOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox2.Checked && checkBox4.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox2.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox3.Checked && checkBox4.Checked)
                {
                    somloiOsszeg += csokiOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox3.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += csokiOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox3.Checked && checkBox4.Checked)
                {
                    rakocziOsszeg += csokiOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox3.Checked && checkBox5.Checked)
                {
                    rakocziOsszeg += csokiOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    rakocziOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox3.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    csokiOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }

                // 4-es tagok
                if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked && checkBox4.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += csokiOsszeg += marcipanOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += csokiOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox2.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox1.Checked && checkBox3.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += csokiOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
                if (checkBox2.Checked && checkBox3.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    rakocziOsszeg += csokiOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }

                if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked && checkBox4.Checked && checkBox5.Checked)
                {
                    somloiOsszeg += rakocziOsszeg += csokiOsszeg += marcipanOsszeg += eszterhazyOsszeg = vegOsszeg;
                    MessageBox.Show($"A végösszeg: {vegOsszeg} Forint.");
                    return;
                }
            }
        }

    }

    public class Suti
    {
        public string Adatok { get; }

        public Suti(string sor)
        {
            Adatok = sor;
        }
    }
}
