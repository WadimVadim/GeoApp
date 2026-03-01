using geoApp.Model;
using geoApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowEmployeeList.xaml
    /// </summary>
    public partial class WindowEmployeeList : Window
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public ObservableCollection<Employee> employees = dataBaseHelper.GetEmployees();
        public WindowEmployeeList()
        {
            InitializeComponent();
            EmployeesListBox.ItemsSource = employees;
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            PanelAdmin panelAdmin = new PanelAdmin();
            panelAdmin.Show();
            this.Close();
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Employee");
            windowAdd.Show();
            this.Close();
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            if (EmployeesListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Employee", employees[EmployeesListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteClick(object sender, RoutedEventArgs e)
        {
            if (EmployeesListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Employee", employees[EmployeesListBox.SelectedIndex].Id);
                employees.RemoveAt(EmployeesListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }
    }
}
