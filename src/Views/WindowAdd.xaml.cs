using geoApp.UserControls;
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

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowAdd.xaml
    /// </summary>
    public partial class WindowAdd : Window
    {
        public WindowAdd(string nameTable)
        {
            InitializeComponent();

            switch (nameTable)
            {
                case "Customer":
                    Content = new AddCustomer();
                    break;

                case "Project":
                    Content = new AddProject();
                    break;

                case "Area":
                    Content = new AddArea();
                    break;
                case "Employee":
                    Content = new AddEmployee();
                    break;
                case "Profile":
                    Content = new Profile();
                    break;
                case "Picket":
                    Content = new Picket();
                    break;
                case "MeasurementEF":
                    Content = new MeasurementEF();
                    break;
                case "MeasurementMF":
                    Content = new MeasurementMF();
                    break;
            }    
        }
    }
}
