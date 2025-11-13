using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Фиксация_новых_поставок_часов : Form
    {
        public Фиксация_новых_поставок_часов()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Close();
            Form2 f2 = new Form2("Администратор");
            f2.StartPosition = FormStartPosition.Manual;
            f2.Location = loc;
            f2.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Close();
            Form6 form6 = new Form6();
            form6.StartPosition = FormStartPosition.Manual;
            form6.Location = loc;
            form6.Show();
        }
    }
}
