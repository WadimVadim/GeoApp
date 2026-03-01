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
using geoApp.Model;
using geoApp.Services;

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowAreaList.xaml
    /// </summary>
    public partial class WindowAreaList : Window
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public ObservableCollection<Area> areas = dataBaseHelper.GetAreas();
        public WindowAreaList()
        {
            InitializeComponent();

            AreaListBox.ItemsSource = areas;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Area");
            windowAdd.Show();
            this.Close();
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            if (AreaListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Area", areas[AreaListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteClick(object sender, RoutedEventArgs e)
        {
            if (AreaListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Area", areas[AreaListBox.SelectedIndex].Id);
                areas.RemoveAt(AreaListBox.SelectedIndex);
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
