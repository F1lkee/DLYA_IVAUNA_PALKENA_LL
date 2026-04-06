using ConstructionLib.Models;
using System;
using System.Windows;

namespace ConstructionWPF.Dialogs
{
    public partial class EmployeeEditDialog : Window
    {
        private readonly Employee? _employee;

        public EmployeeEditDialog()
        {
            InitializeComponent();
            LoadPositions();
            LoadStatuses();
        }

        public EmployeeEditDialog(Employee employee) : this()
        {
            _employee = employee;
            DialogTitle.Text = "Редактирование сотрудника";
            FillForm();
        }

        // ✅ Загрузка должностей (тестовые данные)
        private void LoadPositions()
        {
            PositionComboBox.ItemsSource = new[]
            {
                new { Id = 1, Name = "Руководитель проекта" },
                new { Id = 2, Name = "Инженер ПТО" },
                new { Id = 3, Name = "Прораб" },
                new { Id = 4, Name = "Сметчик" },
                new { Id = 5, Name = "Бухгалтер" },
                new { Id = 6, Name = "Кладовщик" },
                new { Id = 7, Name = "Мастер" },
                new { Id = 8, Name = "Геодезист" }
            };
            PositionComboBox.DisplayMemberPath = "Name";
            PositionComboBox.SelectedValuePath = "Id";
            PositionComboBox.SelectedIndex = 0;
        }

        // ✅ Загрузка статусов (правильные значения из enum)
        private void LoadStatuses()
        {
            StatusComboBox.ItemsSource = new[]
            {
                new { Value = EmployeeStatus.Active, Name = "✓ Активен" },
                new { Value = EmployeeStatus.OnVacation, Name = "☀ В отпуске" },
                new { Value = EmployeeStatus.OnSickLeave, Name = "🤒 На больничном" },
                new { Value = EmployeeStatus.Terminated, Name = "✗ Уволен" }
            };
            StatusComboBox.DisplayMemberPath = "Name";
            StatusComboBox.SelectedValuePath = "Value";
            StatusComboBox.SelectedIndex = 0;
        }

        private void FillForm()
        {
            if (_employee == null) return;

            FirstNameTextBox.Text = _employee.FirstName;
            LastNameTextBox.Text = _employee.LastName;
            MiddleNameTextBox.Text = _employee.MiddleName;
            PhoneTextBox.Text = _employee.Phone;
            EmailTextBox.Text = _employee.Email;

            // ✅ Устанавливаем HireDate
            HireDatePicker.SelectedDate = _employee.HireDate.Date;

            // ✅ Устанавливаем TerminationDate (если есть)
            if (_employee.TerminationDate.HasValue)
            {
                TerminationDatePicker.SelectedDate = _employee.TerminationDate.Value.Date;
            }
            else
            {
                TerminationDatePicker.SelectedDate = null;
            }

            if (_employee.PositionId > 0)
            {
                PositionComboBox.SelectedValue = _employee.PositionId;
            }

            // ✅ Устанавливаем статус
            StatusComboBox.SelectedValue = _employee.Status;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Фамилия обязательна", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PositionComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        public Employee GetEmployee()
        {
            var employee = _employee ?? new Employee();

            employee.FirstName = FirstNameTextBox.Text.Trim();
            employee.LastName = LastNameTextBox.Text.Trim();
            employee.MiddleName = MiddleNameTextBox.Text?.Trim();
            employee.Phone = PhoneTextBox.Text.Trim();
            employee.Email = EmailTextBox.Text?.Trim();

            // ✅ HireDate - ТОЛЬКО UTC
            if (HireDatePicker.SelectedDate.HasValue)
            {
                var date = HireDatePicker.SelectedDate.Value;
                employee.HireDate = DateTime.SpecifyKind(
                    new DateTime(date.Year, date.Month, date.Day, 0, 0, 0),
                    DateTimeKind.Utc
                );
            }

            // ✅ TerminationDate - ТОЛЬКО UTC (если выбран)
            if (TerminationDatePicker.SelectedDate.HasValue)
            {
                var date = TerminationDatePicker.SelectedDate.Value;
                employee.TerminationDate = DateTime.SpecifyKind(
                    new DateTime(date.Year, date.Month, date.Day, 0, 0, 0),
                    DateTimeKind.Utc
                );
            }
            else
            {
                employee.TerminationDate = null;
            }

            employee.PositionId = PositionComboBox.SelectedValue != null
                ? (int)PositionComboBox.SelectedValue
                : 1;

            // ✅ Статус (правильные значения из enum)
            employee.Status = StatusComboBox.SelectedValue != null
                ? (EmployeeStatus)StatusComboBox.SelectedValue
                : EmployeeStatus.Active;

            return employee;
        }
    }
}