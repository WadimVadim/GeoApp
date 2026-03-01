using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using geoApp.Model;
using geoApp.Services;

namespace geoApp.UserControls
{
    /// <summary>
    /// Логика взаимодействия для AddProject.xaml
    /// </summary>
    public partial class AddProject : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        List<BaseEntity> customers = dataBaseHelper.GetListEntitys("Customer");
        List<BaseEntity> areas = dataBaseHelper.GetListEntitys("Area");
        public int? Id;
        public AddProject(int? id = null)
        {
            InitializeComponent();

            Id = id;
            CustomersCombobox.ItemsSource = customers;
            AreaCombobox.ItemsSource = areas;

            if (id.HasValue)
            {
                ObservableCollection<Project> projects = dataBaseHelper.GetProjects();
                var SelectedProject = projects.FirstOrDefault(x => x.Id == id.Value);

                if (SelectedProject != null)
                {
                    NameBox.Text = SelectedProject.Name;
                    DescriptionBox.Text = SelectedProject.Description;

                    var selectedArea = areas.FirstOrDefault(a => a.Name == SelectedProject.Location);
                    var selectedCustomer = customers.FirstOrDefault(c => c.Name == SelectedProject.NameCustomer);

                    AreaCombobox.SelectedItem = selectedArea;
                    CustomersCombobox.SelectedItem = selectedCustomer;
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text != "" && DescriptionBox.Text != "" &&  CustomersCombobox.SelectedIndex != -1 && AreaCombobox.SelectedIndex != -1)
            {
                if (Id.HasValue)
                {
                    dataBaseHelper.EditProject(Id.Value, NameBox.Text, customers[CustomersCombobox.SelectedIndex].Id, DescriptionBox.Text, areas[AreaCombobox.SelectedIndex].Id);
                }
                else
                {
                    dataBaseHelper.AddProject(NameBox.Text, customers[CustomersCombobox.SelectedIndex].Id, DescriptionBox.Text, areas[AreaCombobox.SelectedIndex].Id);
                }
                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowProjectsList windowProjectsList = new WindowProjectsList();
            windowProjectsList.Show();
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }
    }
}
