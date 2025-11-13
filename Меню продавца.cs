using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Form2 : Form
    {
        public string login1 { get; set; }
        string login2;

        // Новый конструктор
        public Form2(string login)
        {
            InitializeComponent();
            login1 = login;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Form5 f5 = new Form5(login1);
            f5.StartPosition = FormStartPosition.Manual;
            f5.Location = loc;
            f5.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Form4 f4 = new Form4(login1);
            f4.StartPosition = FormStartPosition.Manual;
            f4.Location = loc;
            f4.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            login2 = login1;
            if (login2 == "Администратор")
            {
                button4.Text = "Выйти";
            }
            else
            {
                button4.Text = "Выйти из учётной записи";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Hide();
            Form3 f3 = new Form3();
            f3.StartPosition = FormStartPosition.Manual;
            f3.Location = loc;
            f3.Show();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (login2 == "Администратор")
            {
                var loc = this.Location;
                this.Close();
                Form6 form6 = new Form6();
                form6.StartPosition = FormStartPosition.Manual;
                form6.Location = loc;
                form6.Show();
            }
            else
            {
                var loc = this.Location;
                this.Close();
                Авторизация f1 = new Авторизация();
                f1.StartPosition = FormStartPosition.Manual;
                f1.Location = loc;
                f1.Show();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            bool Form11FormOpen = Application.OpenForms.OfType<Form11>().Any();
            if (!Form11FormOpen)
            {
                Form11 f11 = new Form11(login1); // Передаем имя пользователя
                f11.StartPosition = FormStartPosition.Manual;
                f11.Location = this.Location;
                f11.ShowDialog();   
            }
        }
    }
}
