using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class MainForm : Form
    {
        private readonly string _connectionString =
            "Data Source=WIN-E35DNA7AABF\\SQLEXPRESS;Initial Catalog=DEMO;Integrated Security=True";


        public MainForm()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            [Наименование партнера] as Наименование,
                            Руководитель,
                            [Электронная почта] as Email,
                            [Телефон партнера] as Телефон,
                            [Юридический адрес] as Адрес,
                            ИНН,
                            Рейтинг
                        FROM Partners";

                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewPartners.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке партнеров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnerHistory(string partnerName)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            Услуга,
                            [Количество услуг] as Количество,
                            [Дата выполнения] as Дата
                        FROM Partner_services 
                        WHERE [Наименование партнера] = @PartnerName
                        ORDER BY [Дата выполнения] DESC";

                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@PartnerName", partnerName);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewHistory.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ФУНКЦИЯ ДЛЯ КНОПКИ "ДОБАВИТЬ"
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new PartnerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var connection = new SqlConnection(_connectionString))
                        {
                            connection.Open();
                            string query = @"
                                INSERT INTO Partners 
                                ([Наименование партнера], Руководитель, [Электронная почта], 
                                 [Телефон партнера], [Юридический адрес], ИНН, Рейтинг) 
                                VALUES (@Name, @Director, @Email, @Phone, @Address, @INN, @Rating)";

                            using (var cmd = new SqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@Name", form.PartnerName);
                                cmd.Parameters.AddWithValue("@Director", form.Director);
                                cmd.Parameters.AddWithValue("@Email", form.Email ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Phone", form.Phone ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Address", form.LegalAddress ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@INN", form.INN ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Rating", form.Rating);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Партнер успешно добавлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при добавлении партнера: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ФУНКЦИЯ ДЛЯ КНОПКИ "РЕДАКТИРОВАТЬ"
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнера для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            string partnerName = row.Cells["Наименование"].Value?.ToString();

            if (string.IsNullOrEmpty(partnerName))
            {
                MessageBox.Show("Невозможно определить наименование партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var form = new PartnerForm())
            {
                form.PartnerName = partnerName;
                form.Director = row.Cells["Руководитель"].Value?.ToString() ?? "";
                form.Email = row.Cells["Email"].Value?.ToString() ?? "";
                form.Phone = row.Cells["Телефон"].Value?.ToString() ?? "";
                form.LegalAddress = row.Cells["Адрес"].Value?.ToString() ?? "";
                form.INN = row.Cells["ИНН"].Value?.ToString() ?? "";
                form.Rating = row.Cells["Рейтинг"].Value != null
                    ? Convert.ToDecimal(row.Cells["Рейтинг"].Value) : 0;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var connection = new SqlConnection(_connectionString))
                        {
                            connection.Open();
                            string query = @"
                                UPDATE Partners SET 
                                    Руководитель = @Director, 
                                    [Электронная почта] = @Email, 
                                    [Телефон партнера] = @Phone, 
                                    [Юридический адрес] = @Address, 
                                    ИНН = @INN, 
                                    Рейтинг = @Rating 
                                WHERE [Наименование партнера] = @Name";

                            using (var cmd = new SqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@Name", partnerName);
                                cmd.Parameters.AddWithValue("@Director", form.Director);
                                cmd.Parameters.AddWithValue("@Email", form.Email ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Phone", form.Phone ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Address", form.LegalAddress ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@INN", form.INN ?? (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@Rating", form.Rating);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    MessageBox.Show("Партнер не найден для обновления", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        MessageBox.Show("Данные партнера успешно обновлены!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении партнера: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ФУНКЦИЯ ДЛЯ КНОПКИ "ИСТОРИЯ УСЛУГ"
        private void BtnViewHistory_Click(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow == null)
            {
                MessageBox.Show("Выберите партнера для просмотра истории", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridViewPartners.CurrentRow;
            string partnerName = row.Cells["Наименование"].Value?.ToString();

            if (string.IsNullOrEmpty(partnerName))
            {
                MessageBox.Show("Невозможно определить наименование партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadPartnerHistory(partnerName);
            lblHistory.Text = $"История услуг для: {partnerName}";
        }

        // ФУНКЦИЯ ДЛЯ КНОПКИ "ОБНОВИТЬ"
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPartners();
            dataGridViewHistory.DataSource = null;
            lblHistory.Text = "История оказанных услуг:";
        }

        // АВТОМАТИЧЕСКАЯ ЗАГРУЗКА ИСТОРИИ ПРИ ВЫБОРЕ ПАРТНЕРА
        private void DataGridViewPartners_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewPartners.CurrentRow != null && dataGridViewPartners.CurrentRow.Cells["Наименование"].Value != null)
            {
                string partnerName = dataGridViewPartners.CurrentRow.Cells["Наименование"].Value.ToString();
                LoadPartnerHistory(partnerName);
                lblHistory.Text = $"История услуг для: {partnerName}";
            }
        }
    }
}