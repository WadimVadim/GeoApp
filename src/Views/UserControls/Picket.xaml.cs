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
    /// Логика взаимодействия для Picket.xaml
    /// </summary>
    public partial class Picket : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;
        public Picket(int? id = null)
        {
            InitializeComponent();
            Id = id;

            AreaCombobox.ItemsSource = dataBaseHelper.GetAreas();

            if (id.HasValue)
            {
                ObservableCollection<Model.Picket> pickets = dataBaseHelper.GetPickets(id.Value);
                var selectedPicket = pickets.FirstOrDefault(x => x.Id == id.Value);

                if (selectedPicket != null)
                {
                    AreaCombobox.SelectedItem = AreaCombobox.Items.Cast<Area>().FirstOrDefault(a => a.Id == selectedPicket.AreaId);

                    XBox.Text = selectedPicket.X.ToString();
                    YBox.Text = selectedPicket.Y.ToString();
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (AreaCombobox.SelectedItem != null && XBox.Text != "" && YBox.Text != "")
            {
                var areaId = ((Area)AreaCombobox.SelectedItem).Id;
                int x = int.Parse(XBox.Text);
                int y = int.Parse(YBox.Text);

                if (Id.HasValue)
                {
                    dataBaseHelper.EditPicket(Id.Value, areaId, x, y);
                }
                else
                {
                    dataBaseHelper.AddPicket(areaId, x, y);
                }

                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Area");
            windowAdd.Show();
            Window.GetWindow(this)?.Close();
        }
    }
}
