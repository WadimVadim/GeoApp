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
    /// Логика взаимодействия для MeasurementMF.xaml
    /// </summary>
    public partial class MeasurementMF : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;

        public MeasurementMF(int? id = null)
        {
            InitializeComponent();
            Id = id;

            PicketsCombobox.ItemsSource = dataBaseHelper.GetAreas();
            EmployeeCombobox.ItemsSource = dataBaseHelper.GetEmployees();

            if (id.HasValue)
            {
                ObservableCollection<Model.MeasurementMF> measurementsMF = dataBaseHelper.GetMeasurementsMF();
                var selectedMeasurement = measurementsMF.FirstOrDefault(x => x.Id == id.Value);

                if (selectedMeasurement != null)
                {
                    PicketsCombobox.SelectedItem = PicketsCombobox.Items.Cast<Area>().FirstOrDefault(a => a.Id == selectedMeasurement.PicketId);
                    EmployeeCombobox.SelectedItem = EmployeeCombobox.Items.Cast<Employee>().FirstOrDefault(e => e.Id == selectedMeasurement.EmployeeId);

                    MFBox.Text = selectedMeasurement.MagneticField.ToString();
                    FBox.Text = selectedMeasurement.Frequency.ToString();
                    PhaseBox.Text = selectedMeasurement.Phase.ToString();
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (PicketsCombobox.SelectedItem != null && EmployeeCombobox.SelectedItem != null &&
                MFBox.Text != "" && FBox.Text != "" && PhaseBox.Text != "")
            {
                var picketId = ((Picket)PicketsCombobox.SelectedItem).Id;
                var employeeId = ((Employee)EmployeeCombobox.SelectedItem).Id;
                double magneticField = double.Parse(MFBox.Text);
                double frequency = double.Parse(FBox.Text);
                int phase = int.Parse(PhaseBox.Text);

                if (Id.HasValue)
                {
                    dataBaseHelper.EditMeasurementMF(Id.Value, picketId.Value, magneticField, frequency, phase, employeeId);
                }
                else
                {
                    dataBaseHelper.AddMeasurementMF(picketId.Value, magneticField, frequency, phase, employeeId);
                }

                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowMeasurementList windowMeasurementsMFList = new WindowMeasurementList();
            windowMeasurementsMFList.Show();
            Window parentWindow = Window.GetWindow(this);
            parentWindow?.Close();
        }
    }
}
