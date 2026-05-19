using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ARMDental.Models;

namespace ARMDental.Views
{
    public partial class DoctorsDialog : Page
    {
        private ObservableCollection<Doctor> _doctors = new ObservableCollection<Doctor>();

        public DoctorsDialog()
        {
            InitializeComponent();
            LoadDoctors();
        }

        private void LoadDoctors()
        {
            try
            {
                using var db = new AppDbContext();
                var doctors = db.Doctors.OrderBy(d => d.LastName).ToList();
                _doctors.Clear();
                foreach (var doctor in doctors)
                    _doctors.Add(doctor);

                dgDoctors.ItemsSource = _doctors;
                dgDoctors.Columns.Clear();
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("Id"), Width = 50 });
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "Фамилия", Binding = new System.Windows.Data.Binding("LastName"), Width = 120 });
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "Имя", Binding = new System.Windows.Data.Binding("FirstName"), Width = 100 });
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "Отчество", Binding = new System.Windows.Data.Binding("MiddleName"), Width = 120 });
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "Специализация", Binding = new System.Windows.Data.Binding("Specialization"), Width = 150 });
                dgDoctors.Columns.Add(new DataGridTextColumn { Header = "Телефон", Binding = new System.Windows.Data.Binding("Phone"), Width = 120 });
                
                // Колонка с датой приёма
                var dateColumn = new DataGridTextColumn 
                { 
                    Header = "Дата приёма", 
                    Binding = new System.Windows.Data.Binding("EmploymentDate") { StringFormat = "{0:dd.MM.yyyy}" }, 
                    Width = 100 
                };
                dgDoctors.Columns.Add(dateColumn);

                txtCount.Text = $"Всего врачей: {_doctors.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var form = new DoctorEditForm();
            //form.Owner = this;
            if (form.ShowDialog() == true)
            {
                LoadDoctors();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgDoctors.SelectedItem is Doctor doctor)
            {
                var form = new DoctorEditForm(doctor);
                //form.Owner = this;
                if (form.ShowDialog() == true)
                {
                    LoadDoctors();
                }
            }
            else
            {
                MessageBox.Show("Выберите врача для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgDoctors.SelectedItem is Doctor doctor)
            {
                var result = MessageBox.Show($"Удалить врача {doctor.LastName} {doctor.FirstName}?", 
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var db = new AppDbContext();
                        var dbDoctor = db.Doctors.Find(doctor.Id);
                        if (dbDoctor != null)
                        {
                            db.Doctors.Remove(dbDoctor);
                            db.SaveChanges();
                        }
                        LoadDoctors();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите врача для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctors();
        }
    }
}
