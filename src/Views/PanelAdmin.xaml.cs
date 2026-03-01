using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для PanelAdmin.xaml
    /// </summary>
    public partial class PanelAdmin : Window
    {
        public PanelAdmin()
        {
            InitializeComponent();
        }

        private void ProjectsClick(object sender, RoutedEventArgs e)
        {
            WindowProjectsList windowProjectsList = new WindowProjectsList();
            windowProjectsList.Show();
            this.Close();
        }

        private void CustomersClick(object sender, RoutedEventArgs e)
        {
            WindowCustomersList windowCustomersList = new WindowCustomersList();
            windowCustomersList.Show();
            this.Close();
        }

        private void AreaClick(object sender, RoutedEventArgs e)
        {
            WindowAreaList windowAreaList = new WindowAreaList();
            windowAreaList.Show();
            this.Close();
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void EmployeeClick(object sender, RoutedEventArgs e)
        {
            WindowEmployeeList windowEmployeeList = new WindowEmployeeList();
            windowEmployeeList.Show();
            this.Close();
        }
    }
}
