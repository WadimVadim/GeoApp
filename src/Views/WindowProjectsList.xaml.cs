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
using System.Xml;
using geoApp.Model;
using geoApp.Services;

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowProjectsList.xaml
    /// </summary>
    public partial class WindowProjectsList : Window
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public ObservableCollection<Project> projects = dataBaseHelper.GetProjects();
        public WindowProjectsList()
        {
            InitializeComponent();
            ProjectsListBox.ItemsSource = projects;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Project");
            windowAdd.Show();
            this.Close();
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            if (ProjectsListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Project", projects[ProjectsListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteClick(object sender, RoutedEventArgs e)
        {
            if (ProjectsListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Project", projects[ProjectsListBox.SelectedIndex].Id);
                projects.RemoveAt(ProjectsListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            PanelAdmin panelAdmin = new PanelAdmin();
            panelAdmin.Show();
            this.Close();
        }
    }
}
