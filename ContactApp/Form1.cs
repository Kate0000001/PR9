using System;
using System.Windows.Forms;

namespace ContactApp
{
    public partial class Form1 : Form
    {
        private ContactManager _contactManager;

        public Form1()
        {
            InitializeComponent();
            _contactManager = new ContactManager();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshContactList();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();

                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
                {
                    MessageBox.Show("Пожалуйста, введите имя и телефон.", "Ошибка");
                    return;
                }

                bool success = _contactManager.AddContact(name, phone);

                if (success)
                {
                    MessageBox.Show("Контакт добавлен!", "Успех");
                    txtName.Clear();
                    txtPhone.Clear();
                    txtName.Focus();
                    RefreshContactList();
                }
                else
                {
                    MessageBox.Show("Контакт с таким именем уже существует.", "Ошибка");
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstContacts.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите контакт для удаления.", "Ошибка");
                return;
            }

            var selectedContact = (Contact)lstContacts.SelectedItem;
            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить '" + selectedContact.Name + "'?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                _contactManager.RemoveContact(selectedContact.Name);
                MessageBox.Show("Контакт удален!", "Успех");
                RefreshContactList();
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введите текст для поиска.", "Ошибка");
                return;
            }

            var results = _contactManager.SearchContacts(query);

            if (results.Count == 0)
            {
                MessageBox.Show("Контактов не найдено.", "Результат");
                lstContacts.DataSource = null;
            }
            else
            {
                lstContacts.DataSource = results;
            }
        }

        private void BtnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RefreshContactList();
        }

        private void RefreshContactList()
        {
            lstContacts.DataSource = null;
            lstContacts.DataSource = _contactManager.Contacts;
        }
    }
}
