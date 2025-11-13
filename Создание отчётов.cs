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
    public partial class Создание_отчётов : Form
    {
        public Создание_отчётов()
        {
            InitializeComponent();
        }

        private void Создание_отчётов_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
            Form6 form6 = new Form6();
            form6.Show();
        }
    }
}
