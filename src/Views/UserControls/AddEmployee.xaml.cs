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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace geoApp.UserControls
{
    /// <summary>
    /// Логика взаимодействия для AddEmployee.xaml
    /// </summary>
    public partial class AddEmployee : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;
        public AddEmployee(int? id = null)
        {
            InitializeComponent();
            Id = id;

            if (id.HasValue)
            {
                ObservableCollection<Employee> employees = dataBaseHelper.GetEmployees();
                var selectedEmployee = employees.FirstOrDefault(x => x.Id == id.Value);

                if (selectedEmployee != null)
                {
                    NameBox.Text = selectedEmployee.Name;
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text != "")
            {
                if (Id.HasValue)
                {
                    dataBaseHelper.EditEmployee(Id.Value, NameBox.Text);
                }
                else
                {
                    dataBaseHelper.AddEmployee(NameBox.Text);
                }

                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowEmployeeList windowEmployeeList = new WindowEmployeeList();
            windowEmployeeList.Show();
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }
    }
}
