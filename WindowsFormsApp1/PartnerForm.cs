using System;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class PartnerForm : Form
    {
        public PartnerForm()
        {
            InitializeComponent();
        }

        // Свойства для доступа к данным (соответствуют вашей структуре БД)
        public string PartnerName
        {
            get => txtName.Text;
            set => txtName.Text = value ?? string.Empty;
        }

        public string Director
        {
            get => txtDirector.Text;
            set => txtDirector.Text = value ?? string.Empty;
        }

        public string Email
        {
            get => txtEmail.Text;
            set => txtEmail.Text = value ?? string.Empty;
        }

        public string Phone
        {
            get => txtPhone.Text;
            set => txtPhone.Text = value ?? string.Empty;
        }

        public string LegalAddress
        {
            get => txtAddress.Text;
            set => txtAddress.Text = value ?? string.Empty;
        }

        public string INN
        {
            get => txtINN.Text;
            set => txtINN.Text = value ?? string.Empty;
        }

        public decimal Rating
        {
            get => numRating.Value;
            set => numRating.Value = Math.Max(numRating.Minimum, Math.Min(numRating.Maximum, value));
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDirector.Text))
            {
                MessageBox.Show("Введите ФИО руководителя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDirector.Focus();
                return;
            }

            // Валидация ИНН (10 или 12 цифр)
            if (!string.IsNullOrWhiteSpace(txtINN.Text))
            {
                string inn = txtINN.Text.Trim();
                if (!System.Text.RegularExpressions.Regex.IsMatch(inn, @"^\d{10}$|^\d{12}$"))
                {
                    MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtINN.Focus();
                    return;
                }
            }

            // Валидация email (если указан)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Автозаполнение формата телефона
        private void TxtPhone_Enter(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                txtPhone.Text = "+7";
            }
        }

        private void TxtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры, Backspace и +
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '+')
            {
                e.Handled = true;
            }

            // + только в начале
            if (e.KeyChar == '+' && txtPhone.SelectionStart > 0)
            {
                e.Handled = true;
            }
        }

        // Валидация ИНН - только цифры
        private void TxtINN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Ограничение длины ИНН
        private void TxtINN_TextChanged(object sender, EventArgs e)
        {
            if (txtINN.Text.Length > 12)
            {
                txtINN.Text = txtINN.Text.Substring(0, 12);
                txtINN.SelectionStart = 12;
            }
        }

        // Подсказки при наведении
        private void PartnerForm_Load(object sender, EventArgs e)
        {
            // Создаем ToolTip для подсказок
            ToolTip toolTip = new ToolTip();

            toolTip.SetToolTip(txtName, "Обязательное поле. Наименование организации");
            toolTip.SetToolTip(txtDirector, "Обязательное поле. ФИО руководителя");
            toolTip.SetToolTip(txtINN, "10 цифр для юрлиц, 12 цифр для ИП");
            toolTip.SetToolTip(numRating, "Рейтинг партнера от 0 до 10");
        }
    }
}