using geoApp.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace geoApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginClick(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text != "" && PasswordBox.Text != "")
            {
                DataBaseHelper dataBaseHelper = new DataBaseHelper();
                var user = dataBaseHelper.GetUser(LoginBox.Text);

                if (user.Item1 != null && PasswordBox.Text == user.Item1) 
                {
                    if (user.Item2 == "Admin")
                    {
                        MessageBox.Show("Успешный вход администратора.");

                        PanelAdmin panelAdmin = new PanelAdmin();
                        panelAdmin.Show();
                        this.Close();
                    }
                    else if (user.Item2 == "Operator")
                    {
                        MessageBox.Show("Успешный вход оператор.");

                        PanelEmployee panelEmployee = new PanelEmployee();
                        panelEmployee.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
            }
            else
            {
                MessageBox.Show("Введите логин или пароль.");
            }
        }

        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}
