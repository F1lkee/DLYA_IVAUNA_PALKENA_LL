using ConstructionLib.Models;
using System.Windows;

namespace ConstructionWPF.Dialogs
{
    public partial class ClientEditDialog : Window
    {
        private readonly Client? _client;  // ✅ Добавлена точка с запятой

        public ClientEditDialog()
        {
            InitializeComponent();
            LoadTypes();
        }

        public ClientEditDialog(Client client) : this()
        {
            _client = client;
            DialogTitle.Text = "Редактирование клиента";
            FillForm();
        }

        private void LoadTypes()
        {
            TypeComboBox.ItemsSource = new[]
            {
                new { Value = ClientType.Individual, Name = "Физическое лицо" },
                new { Value = ClientType.LegalEntity, Name = "Юридическое лицо" },
                new { Value = ClientType.Government, Name = "Государственный заказчик" }
            };
            TypeComboBox.DisplayMemberPath = "Name";
            TypeComboBox.SelectedValuePath = "Value";
            TypeComboBox.SelectedIndex = 0;
        }

        private void FillForm()
        {
            if (_client == null) return;

            NameTextBox.Text = _client.Name;
            InnTextBox.Text = _client.Inn;
            KppTextBox.Text = _client.Kpp;
            LegalAddressTextBox.Text = _client.LegalAddress;
            ActualAddressTextBox.Text = _client.ActualAddress;
            ContactPersonTextBox.Text = _client.ContactPerson;
            PhoneTextBox.Text = _client.Phone;
            EmailTextBox.Text = _client.Email;
            NotesTextBox.Text = _client.Notes;
            TypeComboBox.SelectedValue = _client.Type;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название/ФИО клиента", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        // ✅ Метод называется GetClient() - используем его в ClientsView
        public Client GetClient()
        {
            var client = _client ?? new Client();

            client.Name = NameTextBox.Text.Trim();
            client.Inn = InnTextBox.Text?.Trim();
            client.Kpp = KppTextBox.Text?.Trim();
            client.LegalAddress = LegalAddressTextBox.Text?.Trim();
            client.ActualAddress = ActualAddressTextBox.Text?.Trim();
            client.ContactPerson = ContactPersonTextBox.Text?.Trim();
            client.Phone = PhoneTextBox.Text?.Trim();
            client.Email = EmailTextBox.Text?.Trim();
            client.Notes = NotesTextBox.Text?.Trim();
            client.Type = (ClientType)(TypeComboBox.SelectedValue ?? ClientType.Individual);

            return client;
        }
    }
}