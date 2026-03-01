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
    /// Логика взаимодействия для Profile.xaml
    /// </summary>
    public partial class Profile : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;
        public Profile(int? id = null)
        {
            InitializeComponent();
            Id = id;

            AreaCombobox.ItemsSource = dataBaseHelper.GetAreas();

            if (id.HasValue)
            {
                ObservableCollection<Model.Profile> profiles = dataBaseHelper.GetProfiles(id.Value);
                var selectedProfile = profiles.FirstOrDefault(x => x.Id == id.Value);

                if (selectedProfile != null)
                {
                    AreaCombobox.SelectedItem = AreaCombobox.Items.Cast<Area>().FirstOrDefault(a => a.Id == selectedProfile.AreaId);

                    XBox.Text = selectedProfile.X.ToString();
                    YBox.Text = selectedProfile.Y.ToString();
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
                    dataBaseHelper.EditProfile(Id.Value, areaId, x, y);
                }
                else
                {
                    dataBaseHelper.AddProfile(areaId, x, y);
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
