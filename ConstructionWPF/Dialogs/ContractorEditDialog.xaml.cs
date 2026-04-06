using ConstructionLib.Models;
using System.Windows;

namespace ConstructionWPF.Dialogs
{
    public partial class ContractorEditDialog : Window
    {
        private readonly Contractor? _contractor;

        public ContractorEditDialog()
        {
            InitializeComponent();
            LoadRatings();
        }

        public ContractorEditDialog(Contractor contractor) : this()
        {
            _contractor = contractor;
            DialogTitle.Text = "Редактирование подрядчика";
            FillForm();
        }

        private void LoadRatings()
        {
            RatingComboBox.ItemsSource = new[]
            {
                new { Value = 1, Name = "1 ⭐" },
                new { Value = 2, Name = "2 ⭐⭐" },
                new { Value = 3, Name = "3 ⭐⭐⭐" },
                new { Value = 4, Name = "4 ⭐⭐⭐⭐" },
                new { Value = 5, Name = "5 ⭐⭐⭐⭐⭐" }
            };
            RatingComboBox.DisplayMemberPath = "Name";
            RatingComboBox.SelectedValuePath = "Value";
            RatingComboBox.SelectedIndex = 2;
        }

        private void FillForm()
        {
            if (_contractor == null) return;

            NameTextBox.Text = _contractor.Name;
            InnTextBox.Text = _contractor.Inn;
            KppTextBox.Text = _contractor.Kpp;
            OgrnTextBox.Text = _contractor.Ogrn;
            LegalAddressTextBox.Text = _contractor.LegalAddress;
            SpecializationTextBox.Text = _contractor.Specialization;
            ContactPersonTextBox.Text = _contractor.ContactPerson;
            PhoneTextBox.Text = _contractor.Phone;
            EmailTextBox.Text = _contractor.Email;
            NotesTextBox.Text = _contractor.Notes;
            RatingComboBox.SelectedValue = _contractor.Rating;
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
                MessageBox.Show("Введите название подрядчика", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        public Contractor GetContractor()
        {
            var contractor = _contractor ?? new Contractor();

            contractor.Name = NameTextBox.Text.Trim();
            contractor.Inn = InnTextBox.Text?.Trim();
            contractor.Kpp = KppTextBox.Text?.Trim();
            contractor.Ogrn = OgrnTextBox.Text?.Trim();
            contractor.LegalAddress = LegalAddressTextBox.Text?.Trim();
            contractor.Specialization = SpecializationTextBox.Text?.Trim();
            contractor.ContactPerson = ContactPersonTextBox.Text?.Trim();
            contractor.Phone = PhoneTextBox.Text?.Trim();
            contractor.Email = EmailTextBox.Text?.Trim();
            contractor.Notes = NotesTextBox.Text?.Trim();
            contractor.Rating = (int)(RatingComboBox.SelectedValue ?? 3);

            return contractor;
        }
    }
}
