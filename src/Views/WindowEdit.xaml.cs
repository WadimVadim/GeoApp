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
using geoApp.UserControls;

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowEdit.xaml
    /// </summary>
    public partial class WindowEdit : Window
    {
        public WindowEdit(string nameTable, int id)
        {
            InitializeComponent();

            switch (nameTable)
            {
                case "Customer":
                    Content = new AddCustomer(id);
                    break;

                case "Project":
                    Content = new AddProject(id);
                    break;

                case "Area":
                    Content = new AddArea(id);
                    break;
                case "Employee":
                    Content = new AddEmployee(id);
                    break;
                case "Profile":
                    Content = new Profile(id);
                    break;
                case "Picket":
                    Content = new Picket(id);
                    break;
                case "MeasurementEF":
                    Content = new MeasurementEF(id);
                    break;
                case "MeasurementMF":
                    Content = new MeasurementMF(id);
                    break;
            }
        }
    }
}
