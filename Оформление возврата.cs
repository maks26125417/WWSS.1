using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Form5 : Form
    {
        private string login1;
        private readonly string _connectionString = "Host=localhost;Port=5432;Database=WWSS;Username=postgres;Password=111";
        private Dictionary<int, (string BrandModel, int Quantity)> availableWatches = new Dictionary<int, (string, int)>();
        private Dictionary<int, int> cart = new Dictionary<int, int>();

        public Form5(string login)
        {
            InitializeComponent();
            login1 = login;
        }

        private async void Form5_Load(object sender, EventArgs e)
        {
            await LoadAvailableWatchesAsync();
        }

        private async Task LoadAvailableWatchesAsync()
        {
            listBox1.Items.Clear();
            availableWatches.Clear();
            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    string sql = "SELECT \"watchid\", \"brand\", \"model\", \"quantityinstock\" FROM \"watches\";";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(0);
                            string brand = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                            string model = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                            string brandModel = (brand + " " + model).Trim();
                            int quantity = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                            availableWatches[id] = (brandModel, quantity);
                            listBox1.Items.Add(brandModel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите часы из списка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox1.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int selectedId = availableWatches.ElementAt(listBox1.SelectedIndex).Key;
            if (cart.ContainsKey(selectedId))
                cart[selectedId] += quantity;
            else
                cart[selectedId] = quantity;
            UpdateCartDisplay();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите элемент из корзины.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(textBox1.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int selectedId = cart.ElementAt(listBox2.SelectedIndex).Key;
            if (quantity >= cart[selectedId])
                cart.Remove(selectedId);
            else
                cart[selectedId] -= quantity;
            UpdateCartDisplay();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cart.Clear();
            UpdateCartDisplay();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары для возврата.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();
                    using (var transaction = conn.BeginTransaction())
                    {
                        foreach (var item in cart)
                        {
                            string updateStockSql = "UPDATE \"watches\" SET \"quantityinstock\" = \"quantityinstock\" + @quantity WHERE \"watchid\" = @watchId;";
                            using (var cmd = new NpgsqlCommand(updateStockSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@quantity", item.Value);
                                cmd.Parameters.AddWithValue("@watchId", item.Key);
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        await transaction.CommitAsync();
                    }
                }
                cart.Clear();
                UpdateCartDisplay();
                MessageBox.Show("Возврат оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var loc = this.Location;
                this.Close();
                Form2 f2 = new Form2(login1);
                f2.StartPosition = FormStartPosition.Manual;
                f2.Location = loc;
                f2.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления возврата: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var loc = this.Location;
            this.Close();
            Form2 f2 = new Form2(login1);
            f2.StartPosition = FormStartPosition.Manual;
            f2.Location = loc;
            f2.Show();
        }

        private void UpdateCartDisplay()
        {
            listBox2.Items.Clear();
            foreach (var item in cart)
            {
                var watch = availableWatches[item.Key];
                listBox2.Items.Add($"{watch.BrandModel} - Количество: {item.Value}");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Не используется, но требуется для компиляции
        }
    }
}
