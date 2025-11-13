using System;
using System.Windows.Forms;
using Npgsql;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Form11 : Form
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=WWSS;Username=postgres;Password=111";
        private readonly string _userFullName; // Имя пользователя, переданное из авторизации

        public Form11()
        {
            InitializeComponent();
            _userFullName = null;
        }

        public Form11(string userFullName) : this()
        {
            _userFullName = userFullName;
        }

        private void Form11_Load(object sender, EventArgs e)
        {
            // Можно отобразить текущего пользователя в заголовке формы
            if (!string.IsNullOrEmpty(_userFullName))
                this.Text = $"Изменение пароля - {_userFullName}";
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string newPassword = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Введите новый пароль");
                return;
            }

            if (string.IsNullOrEmpty(_userFullName))
            {
                MessageBox.Show("Не удалось определить пользователя. Перезапустите приложение и войдите снова.");
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    // Для отладки: покажем, что реально ищется
                    string selectSql = "SELECT \"fullname\" FROM employees WHERE TRIM(\"fullname\") ILIKE TRIM(@fullname);";
                    using (var selectCmd = new NpgsqlCommand(selectSql, conn))
                    {
                        selectCmd.Parameters.AddWithValue("@fullname", _userFullName);
                        var found = await selectCmd.ExecuteScalarAsync();
                        if (found == null)
                        {
                            MessageBox.Show($"Пользователь не найден в базе.\nИскомое имя: '{_userFullName}'\nПроверьте регистр, пробелы и точное совпадение в базе.");
                            return;
                        }
                    }

                    string sql = "UPDATE employees SET \"password\" = @password WHERE TRIM(\"fullname\") ILIKE TRIM(@fullname);";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@password", newPassword);
                        cmd.Parameters.AddWithValue("@fullname", _userFullName);
                        int updated = await cmd.ExecuteNonQueryAsync();
                        if (updated > 0)
                        {
                            MessageBox.Show("Новый пароль сохранён!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка: пользователь не найден.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при изменении пароля: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
