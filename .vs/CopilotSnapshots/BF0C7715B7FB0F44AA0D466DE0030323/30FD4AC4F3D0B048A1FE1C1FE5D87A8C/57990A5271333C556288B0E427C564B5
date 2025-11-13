using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Авторизация : Form
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=WWSS;Username=postgres;Password=111";

        public Авторизация()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            listBox1.Items.Clear();
            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "SELECT \"fullname\" FROM \"employees\" ORDER BY \"fullname\";";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            if (!reader.IsDBNull(0))
                                listBox1.Items.Add(reader.GetString(0).Trim());
                        }
                    }
                }

                if (listBox1.Items.Count > 0)
                    listBox1.SelectedIndex = 0;
                else
                    listBox1.Items.Add("Сотрудники не найдены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников из БД:\n{ex.Message}\n\nСтрока подключения: {_connectionString}\n\nSQL-запрос: SELECT \"FullName\" FROM \"Employees\" ORDER BY \"FullName\";", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите себя в списке сотрудников!");
                return;
            }

            string login = listBox1.SelectedItem.ToString();
            string password = textBox1.Text?.Trim();

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "SELECT \"password\", \"role\" FROM \"employees\" WHERE \"fullname\" = @name;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", login);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                string storedPassword = reader.GetString(0);
                                string role = reader.GetString(1);

                                if (password == storedPassword) // В реальном приложении используйте хэширование
                                {
                                    var loc = this.Location;
                                    this.Hide();

                                    if (role.Equals("Администратор", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Form6 adminForm = new Form6(login); // login — ФИО из listBox
                                        adminForm.StartPosition = FormStartPosition.Manual;
                                        adminForm.Location = loc;
                                        adminForm.Show();
                                    }
                                    else if (role.Equals("Продавец", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Form2 sellerForm = new Form2(login);
                                        sellerForm.StartPosition = FormStartPosition.Manual;
                                        sellerForm.Location = loc;
                                        sellerForm.Show();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Неизвестная роль пользователя.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Неправильный пароль!");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь не найден.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки данных:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
