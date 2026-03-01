using geoApp.Model;
using geoApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
    /// Логика взаимодействия для AddArea.xaml
    /// </summary>
    public partial class AddArea : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;
        public ObservableCollection<Model.Picket> pickets;
        public ObservableCollection<Model.Profile> profiles;
        public AddArea(int? id = null)
        {
            InitializeComponent();
            
            Id = id;

            if (id.HasValue)
            {
                ObservableCollection<Area> areas = dataBaseHelper.GetAreas();
                var SelectedArea = areas.FirstOrDefault(x => x.Id == id.Value);

                if (SelectedArea != null)
                {
                    NameBox.Text = SelectedArea.Name;
                    X1Box.Text = Convert.ToString(SelectedArea.X1);
                    X2Box.Text = Convert.ToString(SelectedArea.X2);
                    X3Box.Text = Convert.ToString(SelectedArea.X3);
                    X4Box.Text = Convert.ToString(SelectedArea.X4);
                    Y1Box.Text = Convert.ToString(SelectedArea.Y1);
                    Y2Box.Text = Convert.ToString(SelectedArea.Y2);
                    Y3Box.Text = Convert.ToString(SelectedArea.Y3);
                    Y4Box.Text = Convert.ToString(SelectedArea.Y4);
                    DescriptionBox.Text = SelectedArea.Description;

                    /*
                    List<double> xCoords = new List<double> { 10, 10, 10, 10, 10 };
                    List<double> yCoords = new List<double> { 10, 20, 30, 40, 50 };
                    List<Point> points = new List<Point>
                    {
                        new Point(80, 80),
                        new Point(110, 110),
                        new Point(140, 140)
                    };
                    */

                    var (xCoords, yCoords) = dataBaseHelper.GetProfile(SelectedArea.Id);
                    var picket = dataBaseHelper.GetPicket(SelectedArea.Id);

                    profiles = dataBaseHelper.GetProfiles(SelectedArea.Id);
                    pickets = dataBaseHelper.GetPickets(SelectedArea.Id);

                    ProfilesListBox.ItemsSource = profiles;
                    PicketsListBox.ItemsSource = pickets;

                    var magneticFields = new List<double>();
                    var electricFields = new List<double>();

                    foreach (Model.Picket p in pickets)
                    {
                        magneticFields.Add(dataBaseHelper.GetElectricFieldByPicketId(p.Id));
                        electricFields.Add(dataBaseHelper.GetMagneticFieldByPicketId(p.Id));
                    }

                    DrawRectangle(SelectedArea.X1, SelectedArea.X2, SelectedArea.X3, SelectedArea.X4, SelectedArea.Y1, SelectedArea.Y2, SelectedArea.Y3, SelectedArea.Y4, xCoords, yCoords, picket, electricFields, magneticFields);
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            List<double> xCoords = new List<double> { 10, 10 };
            List<double> yCoords = new List<double> { 10, 10 };
            List<Point> points = new List<Point>
            {
                new Point(80, 80),
                new Point(110, 110),
                new Point(140, 140)
            };

            /*
            var ElectricFields = dataBaseHelper.GetElectricFieldByAreaId(Id.Value);
            var MagneticFields = dataBaseHelper.GetMagneticFieldByAreaId(Id.Value);

            DrawRectangle(Convert.ToInt32(X1Box.Text), Convert.ToInt32(X2Box.Text), Convert.ToInt32(X3Box.Text), Convert.ToInt32(X4Box.Text), Convert.ToInt32(Y1Box.Text), Convert.ToInt32(Y2Box.Text), Convert.ToInt32(Y3Box.Text), Convert.ToInt32(Y4Box.Text), xCoords, yCoords, points, ElectricFields, MagneticFields);
            if (NameBox.Text != "")
            {
                if (Id.HasValue)
                {
                    dataBaseHelper.EditArea(Id.Value, NameBox.Text, Convert.ToInt32(X1Box.Text), Convert.ToInt32(X2Box.Text), Convert.ToInt32(X3Box.Text), Convert.ToInt32(X4Box.Text),  Convert.ToInt32(Y1Box.Text), Convert.ToInt32(Y2Box.Text), Convert.ToInt32(Y3Box.Text), Convert.ToInt32(Y4Box.Text), DescriptionBox.Text);
                }
                else
                {
                    dataBaseHelper.AddArea(NameBox.Text, Convert.ToInt32(X1Box.Text), Convert.ToInt32(X2Box.Text), Convert.ToInt32(X3Box.Text), Convert.ToInt32(X4Box.Text), Convert.ToInt32(Y1Box.Text), Convert.ToInt32(Y2Box.Text), Convert.ToInt32(Y3Box.Text), Convert.ToInt32(Y4Box.Text), DescriptionBox.Text);
                }
                MessageBox.Show("Успешно сохранено.");
            }
            */
        }

        private void DrawRectangle(
    double x1, double x2, double x3, double x4,
    double y1, double y2, double y3, double y4,
    List<double> xs, List<double> ys,
    List<Point> points,
    List<double> electricFields,
    List<double> magneticFields)
        {
            DrawingCanvas.Children.Clear();

            // Нарисовать прямоугольник
            Polygon polygon = new Polygon
            {
                Stroke = Brushes.DarkBlue,
                Fill = Brushes.SkyBlue,
                StrokeThickness = 5, // Увеличил толщину
                Points = new PointCollection
        {
            new Point(x1, y1),
            new Point(x2, y2),
            new Point(x3, y3),
            new Point(x4, y4)
        }
            };

            DrawingCanvas.Children.Add(polygon);

            // Горизонтальные линии слева направо
            for (int i = 0; i < xs.Count && i < ys.Count; i++)
            {
                Line line = new Line
                {
                    Stroke = Brushes.MidnightBlue,
                    StrokeThickness = 3, // Увеличил толщину линии
                    X1 = xs[i],
                    Y1 = ys[i],
                    X2 = xs[i] + 150, // Увеличил длину линии
                    Y2 = ys[i]
                };

                DrawingCanvas.Children.Add(line);
            }

            // Рисование точек
            foreach (var pt in points)
            {
                Ellipse dot = new Ellipse
                {
                    Width = 12, // Больше точка
                    Height = 12,
                    Fill = Brushes.Red,
                    Stroke = Brushes.Black,
                    StrokeThickness = 2 // Толще обводка точки
                };

                Canvas.SetLeft(dot, pt.X - 6); // Центрирование по новой ширине
                Canvas.SetTop(dot, pt.Y - 6);
                DrawingCanvas.Children.Add(dot);
            }

            // Настройки графика
            double startX = 100;
            double startY = 400;
            double stepX = 150;  // Расстояние между точками увеличено
            double scaleY = 6;   // Увеличен масштаб высоты графиков

            // Нарисовать вертикальные линии от пикетов для электрического и магнитного полей
            for (int i = 0; i < points.Count; i++)
            {
                // Получаем значения для электрического и магнитного поля
                double electricFieldValue = electricFields[i];
                double magneticFieldValue = magneticFields[i];

                // Преобразуем значения в координаты для отображения на графике
                double electricLineHeight = electricFieldValue * scaleY; // Высота линии для электрического поля
                double magneticLineHeight = magneticFieldValue * scaleY; // Высота линии для магнитного поля

                // Текущая точка (пикет)
                double pointX = points[i].X;
                double pointY = points[i].Y;

                // Электрическое поле (вертикальная линия вверх/вниз от пикета)
                Line electricLine = new Line
                {
                    Stroke = Brushes.Green, // Цвет для электрического поля
                    StrokeThickness = 2,
                    X1 = pointX, // Начало линии от пикета
                    Y1 = pointY, // Начало линии от пикета
                    X2 = pointX, // Конец линии по X остается тем же
                    Y2 = pointY - (electricLineHeight*3) // Высота зависит от значения поля
                };
                DrawingCanvas.Children.Add(electricLine);

                // Магнитное поле (вертикальная линия вверх/вниз от пикета)
                Line magneticLine = new Line
                {
                    Stroke = Brushes.Blue, // Цвет для магнитного поля
                    StrokeThickness = 2,
                    X1 = pointX+2, // Начало линии от пикета
                    Y1 = pointY, // Начало линии от пикета
                    X2 = pointX+2, // Конец линии по X остается тем же
                    Y2 = pointY - (magneticLineHeight*0.3) // Высота зависит от значения поля
                };
                DrawingCanvas.Children.Add(magneticLine);
            }
        }



        private void MeasurementClick(object sender, RoutedEventArgs e)
        {
            WindowMeasurementList windowMeasurementList = new WindowMeasurementList(Id);
            windowMeasurementList.Show();
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }

        private void AddPicketClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Picket");
            windowAdd.Show();
            Window.GetWindow(this)?.Close();
        }

        private void EditPicketClick(object sender, RoutedEventArgs e)
        {
            if (PicketsListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Picket", pickets[PicketsListBox.SelectedIndex].Id);
                windowEdit.Show();
                Window.GetWindow(this)?.Close();
            }
        }

        private void DeletePicketClick(object sender, RoutedEventArgs e)
        {
            if (PicketsListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Picket", pickets[PicketsListBox.SelectedIndex].Id);
                pickets.RemoveAt(PicketsListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }

        private void AddProfileClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Profile");
            windowAdd.Show();
            Window.GetWindow(this)?.Close();
        }

        private void EditProfileClick(object sender, RoutedEventArgs e)
        {
            if (ProfilesListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Profile", profiles[ProfilesListBox.SelectedIndex].Id);
                windowEdit.Show();
                Window.GetWindow(this)?.Close();
            }
        }

        private void DeleteProfileClick(object sender, RoutedEventArgs e)
        {
            if (ProfilesListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Profile", profiles[ProfilesListBox.SelectedIndex].Id);
                profiles.RemoveAt(ProfilesListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            PanelAdmin panelAdmin = new PanelAdmin();
            panelAdmin.Show();
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }
    }
}
