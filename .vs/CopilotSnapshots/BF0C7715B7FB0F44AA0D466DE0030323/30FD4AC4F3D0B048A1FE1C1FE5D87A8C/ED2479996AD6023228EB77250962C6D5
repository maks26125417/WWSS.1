using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace WFA_for_WristWatchesSellingShop
{
    public partial class Form4 : Form
    {
        // Добавьте поле для хранения логина пользователя
        private string login1;

        private readonly string _connectionString = "Host=localhost;Port=5432;Database=WWSS;Username=postgres;Password=111";
        private Dictionary<int, (string BrandModel, int Quantity, decimal Price)> availableWatches = new Dictionary<int, (string, int, decimal)>();
        private Dictionary<int, int> cart = new Dictionary<int, int>();

        public Form4(string login)
        {
            InitializeComponent();
            login1 = login;
        }

        private async void Form4_Load(object sender, EventArgs e)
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

                    string sql = "SELECT \"watchid\", \"brand\", \"model\", \"quantityinstock\", \"price\" FROM \"watches\";";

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
                            decimal price = reader.IsDBNull(4) ? 0m : reader.GetDecimal(4);

                            availableWatches[id] = (brandModel, quantity, price);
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
            var watch = availableWatches[selectedId];

            int alreadyInCart = cart.ContainsKey(selectedId) ? cart[selectedId] : 0;
            int availableQuantity = watch.Quantity - alreadyInCart;

            if (quantity > availableQuantity)
            {
                MessageBox.Show($"Недостаточно товара. В наличии: {availableQuantity} шт.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.ContainsKey(selectedId))
            {
                cart[selectedId] += quantity;
            }
            else
            {
                cart[selectedId] = quantity;
            }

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
            {
                cart.Remove(selectedId);
            }
            else
            {
                cart[selectedId] -= quantity;
            }

            UpdateCartDisplay();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары перед завершением покупки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (var transaction = conn.BeginTransaction())
                    {
                        // Добавить запись в таблицу Sales
                        string insertSaleSql = "INSERT INTO \"Sales\" (\"EmployeeID\", \"SaleDate\", \"TotalAmount\") VALUES (@employeeId, @saleDate, @totalAmount) RETURNING \"SaleID\";";
                        int saleId;

                        using (var cmd = new NpgsqlCommand(insertSaleSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@employeeId", login1); // Предполагается, что login1 - это ID сотрудника
                            cmd.Parameters.AddWithValue("@saleDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@totalAmount", cart.Sum(item => availableWatches[item.Key].Price * item.Value));

                            saleId = (int)await cmd.ExecuteScalarAsync();
                        }

                        // Добавить записи в таблицу SaleDetails и обновить остатки
                        foreach (var item in cart)
                        {
                            var watch = availableWatches[item.Key];

                            // Проверить доступное количество
                            string checkStockSql = "SELECT \"QuantityInStock\" FROM \"Watches\" WHERE \"WatchID\" = @watchId;";
                            int currentStock;

                            using (var cmd = new NpgsqlCommand(checkStockSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@watchId", item.Key);
                                currentStock = (int)await cmd.ExecuteScalarAsync();
                            }

                            if (item.Value > currentStock)
                            {
                                throw new Exception($"Недостаточно товара \"{watch.BrandModel}\". В наличии: {currentStock} шт.");
                            }

                            // Добавить запись в SaleDetails
                            string insertDetailSql = "INSERT INTO \"SaleDetails\" (\"SaleID\", \"WatchID\", \"Quantity\", \"UnitPrice\") VALUES (@saleId, @watchId, @quantity, @unitPrice);";

                            using (var cmd = new NpgsqlCommand(insertDetailSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@saleId", saleId);
                                cmd.Parameters.AddWithValue("@watchId", item.Key);
                                cmd.Parameters.AddWithValue("@quantity", item.Value);
                                cmd.Parameters.AddWithValue("@unitPrice", watch.Price);

                                await cmd.ExecuteNonQueryAsync();
                            }

                            // Обновить остатки
                            string updateStockSql = "UPDATE \"Watches\" SET \"QuantityInStock\" = \"QuantityInStock\" - @quantity WHERE \"WatchID\" = @watchId;";

                            using (var cmd = new NpgsqlCommand(updateStockSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@quantity", item.Value);
                                cmd.Parameters.AddWithValue("@watchId", item.Key);

                                await cmd.ExecuteNonQueryAsync();
                            }
                        }

                        // Завершить транзакцию
                        await transaction.CommitAsync();
                    }
                }

                // Очистить корзину и интерфейс
                cart.Clear();
                UpdateCartDisplay();
                textBox2.Text = string.Empty;

                MessageBox.Show("Покупка успешно завершена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка завершения покупки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cart.Clear();
            UpdateCartDisplay();
            textBox2.Text = string.Empty; // Clear the total amount textbox
        }

        private void button5_Click(object sender, EventArgs e)
        {
            decimal totalAmount = 0;

            foreach (var item in cart)
            {
                var watch = availableWatches[item.Key];
                totalAmount += watch.Price * item.Value;
            }

            textBox2.Text = totalAmount.ToString("C");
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

        private void label2_Click(object sender, EventArgs e)
        {
            // intentionally left blank
        }
    }
}
