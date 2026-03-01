using geoApp.Model;
using geoApp.Services;
using geoApp.UserControls;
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

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowMeasurementList.xaml
    /// </summary>
    /// 
    public partial class WindowMeasurementList : Window
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();

        public ObservableCollection<Model.MeasurementEF> measurementsEF = dataBaseHelper.GetMeasurementsEF();
        public ObservableCollection<Model.MeasurementMF> measurementsMF = dataBaseHelper.GetMeasurementsMF();

        public int? Id;
        public WindowMeasurementList(int? id = null)
        {
            InitializeComponent();
            Id = id;
            MeasurementsEFListBox.ItemsSource = measurementsEF;
            MeasurementsMFListBox.ItemsSource = measurementsMF;
        }

        private void AddMeasurementEFClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("MeasurementEF");
            windowAdd.Show();
            this.Close();
        }

        private void EditMeasurementEFClick(object sender, RoutedEventArgs e)
        {
            if (MeasurementsEFListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("MeasurementEF", measurementsEF[MeasurementsEFListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteMeasurementEFClick(object sender, RoutedEventArgs e)
        {
            if (MeasurementsEFListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("MeasurementEF", measurementsEF[MeasurementsEFListBox.SelectedIndex].Id);
                measurementsEF.RemoveAt(MeasurementsEFListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }

        private void AddMeasurementMFClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("MeasurementMF");
            windowAdd.Show();
            this.Close();
        }

        private void EditMeasurementMFClick(object sender, RoutedEventArgs e)
        {
            if (MeasurementsMFListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("MeasurementMF", measurementsMF[MeasurementsMFListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteMeasurementMFClick(object sender, RoutedEventArgs e)
        {
            if (MeasurementsMFListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("MeasurementMF", measurementsMF[MeasurementsMFListBox.SelectedIndex].Id);
                measurementsMF.RemoveAt(MeasurementsMFListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }


        private void BackButtonClick(object sender, RoutedEventArgs e)
        {
            Content = new AddArea(Id);
        }
    }
}
