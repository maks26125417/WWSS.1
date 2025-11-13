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
    public partial class Form6 : Form
    {
        private string _userFullName;

        public Form6(string userFullName)
        {
            InitializeComponent();
            _userFullName = userFullName;
        }

        // Старый конструктор для совместимости
        public Form6() : this("Администратор") { }

        private void button4_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Form7 form7 = new Form7();
            form7.StartPosition = FormStartPosition.Manual;
            form7.Location = loc;
            form7.Show(); 
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Form2 form2 = new Form2(_userFullName); // Передаем ФИО, а не "Администратор"
            form2.StartPosition = FormStartPosition.Manual;
            form2.Location = loc;
            form2.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Close();
            Авторизация f1 = new Авторизация();
            f1.StartPosition = FormStartPosition.Manual;
            f1.Location = loc;
            f1.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            bool Form11FormOpen = Application.OpenForms.OfType<Form11>().Any();
            if (!Form11FormOpen)
            {
                Form11 f11 = new Form11(_userFullName); // Передаём настоящее ФИО
                f11.StartPosition = FormStartPosition.Manual;
                f11.Location = this.Location;
                f11.ShowDialog();
            }   
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Фиксация_новых_поставок_часов form8 = new Фиксация_новых_поставок_часов();
            form8.StartPosition = FormStartPosition.Manual;
            form8.Location = loc;
            form8.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Создание_отчётов form9 = new Создание_отчётов();
            form9.StartPosition = FormStartPosition.Manual;
            form9.Location = loc;
            form9.Show();
        }
    }
}
