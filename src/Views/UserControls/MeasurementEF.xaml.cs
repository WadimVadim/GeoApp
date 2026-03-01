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
    /// Логика взаимодействия для MeasurementEF.xaml
    /// </summary>
    public partial class MeasurementEF : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;

        public MeasurementEF(int? id = null)
        {
            InitializeComponent();
            Id = id;

            PicketsCombobox.ItemsSource = dataBaseHelper.GetAreas();
            EmployeeCombobox.ItemsSource = dataBaseHelper.GetEmployees();

            if (id.HasValue)
            {
                ObservableCollection<Model.MeasurementEF> measurementsEF = dataBaseHelper.GetMeasurementsEF();
                var selectedMeasurement = measurementsEF.FirstOrDefault(x => x.Id == id.Value);

                if (selectedMeasurement != null)
                {
                    PicketsCombobox.SelectedItem = PicketsCombobox.Items.Cast<Area>().FirstOrDefault(a => a.Id == selectedMeasurement.PicketId);
                    EmployeeCombobox.SelectedItem = EmployeeCombobox.Items.Cast<Employee>().FirstOrDefault(e => e.Id == selectedMeasurement.EmployeeId);

                    EFBox.Text = selectedMeasurement.ElectricField.ToString();
                    FBox.Text = selectedMeasurement.Frequency.ToString();
                    PhaseBox.Text = selectedMeasurement.Phase.ToString();
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (PicketsCombobox.SelectedItem != null && EmployeeCombobox.SelectedItem != null &&
                EFBox.Text != "" && FBox.Text != "" && PhaseBox.Text != "")
            {
                var picketId = ((Picket)PicketsCombobox.SelectedItem).Id;
                var employeeId = ((Employee)EmployeeCombobox.SelectedItem).Id;
                double electricField = double.Parse(EFBox.Text);
                double frequency = double.Parse(FBox.Text);
                int phase = int.Parse(PhaseBox.Text);

                if (Id.HasValue)
                {
                    dataBaseHelper.EditMeasurementEF(Id.Value, picketId.Value, electricField, frequency, phase, employeeId);
                }
                else
                {
                    dataBaseHelper.AddMeasurementEF(picketId.Value, electricField, frequency, phase, employeeId);
                }

                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowMeasurementList windowMeasurementsEFList = new WindowMeasurementList();
            windowMeasurementsEFList.Show();
            Window parentWindow = Window.GetWindow(this);
            parentWindow?.Close();
        }
    }
}
