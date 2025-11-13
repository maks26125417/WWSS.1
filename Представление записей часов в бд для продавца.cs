using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql; // Добавлено для работы с PostgreSQL

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Form3 : Form
    {
        private string login;
        // Строка подключения к PostgreSQL 
        private string connectionString = "Host=localhost;Port=5432;Database=WWSS;Username=postgres;Password=111";

        public Form3(string login)
        {
            InitializeComponent();
            this.login = login;
            LoadWatchesData(); // Загрузка данных при инициализации формы
        }
        public Form3() : this("Пользователь") { }

        private void LoadWatchesData()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT \"watchid\", \"brand\", \"model\", \"price\", \"quantityinstock\", \"description\" FROM \"watches\"";
                    NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;

                    // Русские заголовки
                    dataGridView1.Columns["watchid"].HeaderText = "ID";
                    dataGridView1.Columns["brand"].HeaderText = "Бренд";
                    dataGridView1.Columns["model"].HeaderText = "Модель";
                    dataGridView1.Columns["price"].HeaderText = "Цена";
                    dataGridView1.Columns["quantityinstock"].HeaderText = "Остаток";
                    dataGridView1.Columns["description"].HeaderText = "Описание";

                    // Фиксированная ширина для описания и скроллинг
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    dataGridView1.Columns["watchid"].Width = 50;
                    dataGridView1.Columns["brand"].Width = 100;
                    dataGridView1.Columns["model"].Width = 100;
                    dataGridView1.Columns["price"].Width = 80;
                    dataGridView1.Columns["quantityinstock"].Width = 80;
                    dataGridView1.Columns["description"].Width = 320;
                    dataGridView1.ScrollBars = ScrollBars.Both;

                    // Многострочный текст для описания
                    dataGridView1.Columns["description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    // Tooltip для всех столбцов
                    dataGridView1.CellMouseEnter += dataGridView1_CellMouseEnter;
                    // Двойной клик для показа полного содержимого ячейки
                    dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string text = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                string header = dataGridView1.Columns[e.ColumnIndex].HeaderText;
                MessageBox.Show(text, $"Полное значение: {header}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string text = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = text;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Close();
            Form2 f2 = new Form2(login);
            f2.StartPosition = FormStartPosition.Manual;
            f2.Location = loc;
            f2.Show();
        }
    }
}
