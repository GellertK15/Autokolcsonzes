using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Auto_GUI
{
    public partial class Adatok_megadasa : Form
    {
        public Adatok_megadasa()
        {
            InitializeComponent();
            button1.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ujSor =
                    textBox5.Text + ";" +                      
                    "\"" + textBox1.Text.Replace("\"", "\"\"") + "\";" + 
                    "\"" + textBox6.Text.Replace("\"", "\"\"") + "\";" + 
                    "\"" + textBox2.Text.Replace("\"", "\"\"") + "\";" + 
                    "\"" + textBox3.Text.Replace("\"", "\"\"") + "\";" + 
                    textBox4.Text + ";" +                       
                    dateTimePicker1.Value.ToString("yyyy-MM-dd") + ";" + 
                    dateTimePicker2.Value.ToString("yyyy-MM-dd");        

                File.AppendAllText("kolcsonzesek.csv", Environment.NewLine + ujSor, Encoding.UTF8);

                MessageBox.Show("Sikeres mentés!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a mentés során: " + ex.Message);
            }
        }
    }
}
