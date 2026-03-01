using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Resources;
using System.Collections.ObjectModel;
using geoApp.Model;
using System.Xml;
using System.Net.Sockets;
using System.Windows;
using geoApp.UserControls;

namespace geoApp.Services
{
    public class DataBaseHelper
    {
        private string _connectionString;

        public DataBaseHelper()
        {
            this._connectionString = "Server=(local)\\SQLEXPRESS;Database=GeoApp;Trusted_Connection=true;TrustServerCertificate=true;";
        }

        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value);
                    }
                }

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }

                catch (Exception ex)
                {
                    Debug.WriteLine(ex.ToString());
                }

            }

            return dataTable;
        }

        public (string, string) GetUser(string login)
        {
            string query = "SELECT Password, Role FROM Users WHERE Login = @login";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@login", login }
            };

            DataTable result = ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
                return (result.Rows[0]["Password"].ToString(), result.Rows[0]["Role"].ToString());
            else
                return (null, null);
        }

        public ObservableCollection<Customer> GetCustomers()
        {
            string query = "SELECT ID, Name, NumberPhone, Email FROM Customer";

            DataTable result = ExecuteQuery(query);

            var customers = new ObservableCollection<Customer>();

            if (result == null || result.Rows.Count == 0)
            {
                return customers;
            }

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string name = Convert.ToString(row["Name"]) ?? "Неизвестен";
                string numberPhone = Convert.ToString(row["NumberPhone"]) ?? "Неизвестен";
                string email = Convert.ToString(row["Email"]) ?? "Неизвестен";

                var customer = new Customer(id, name, numberPhone, email);

                customers.Add(customer);
            }

            return customers;
        }

        public List<BaseEntity> GetListEntitys(string nameTable)
        {
            string query = $"SELECT ID, Name FROM {nameTable}";

            DataTable result = ExecuteQuery(query);

            List<BaseEntity> customers = new List<BaseEntity>();

            if (result == null || result.Rows.Count == 0)
            {
                return customers;
            }

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string name = Convert.ToString(row["Name"]) ?? "Неизвестен";

                var customer = new BaseEntity(id, name);

                customers.Add(customer);
            }

            return customers;
        }

        public string GetName(string nameTable, int id)
        {
            string query = $"SELECT Name FROM {nameTable} WHERE ID = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
                return result.Rows[0]["Name"].ToString();
            else
                return null;
        }

        public string GetIdContract(int id)
        {
            string query = $"SELECT Id FROM Contract WHERE CustomerId = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);

            if (result.Rows.Count > 0)
                return result.Rows[0]["Id"].ToString();
            else
                return null;
        }

        public void DeleteValue(string nameTable, int id)
        {
            string query = $"DELETE FROM {nameTable} WHERE @id = id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public ObservableCollection<Contract> GetContracts()
        {
            string query = "SELECT ID, CustomerId, Name, DateStart, DateFinish FROM Contract";

            DataTable result = ExecuteQuery(query);

            var contracts = new ObservableCollection<Contract>();

            if (result == null || result.Rows.Count == 0)
            {
                return contracts;
            }

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string nameCustomer = GetName("Customer", Convert.ToInt32(row["CustomerId"])) ?? "Неизвестно";
                string name = Convert.ToString(row["Name"]) ?? "Неизвестен";
                string dateStart = Convert.ToString(row["DateStart"]) ?? "Неизвестен";
                string dateFinish = Convert.ToString(row["DateFinish"]) ?? "Неизвестен";

                var contract = new Contract(id, nameCustomer, name, dateStart, dateFinish);

                contracts.Add(contract);
            }

            return contracts;
        }

        public ObservableCollection<Project> GetProjects()
        {
            string query = "SELECT ID, CustomerId, Name, Description, AreaId FROM Project";

            DataTable result = ExecuteQuery(query);

            var projects = new ObservableCollection<Project>();

            Debug.WriteLine($"resultCount: {result.Rows.Count}");

            if (result == null || result.Rows.Count == 0)
            {
                return projects;
            }

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["ID"]);
                string nameCustomer = GetName("Customer", Convert.ToInt32(row["CustomerId"])) ?? "Неизвестно";
                // string nameCustomer = GetName("Customer", Convert.ToInt32(row["CustomerId"])) ?? "Неизвестно";
                string name = Convert.ToString(row["Name"]) ?? "Неизвестен";
                string description = Convert.ToString(row["Description"]) ?? "Неизвестно";
                string location = GetName("Area", Convert.ToInt32(row["AreaId"])) ?? "Неизвестно";

                var project = new Project(id, name, nameCustomer, description, location);

                projects.Add(project);
            }

            return projects;
        }

        public void AddCustomer(string name, string phoneNumber, string email)
        {
            string query = "INSERT INTO Customer(Name, NumberPhone, Email) VALUES (@name, @phoneNumber, @email)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@phoneNumber", phoneNumber },
                { "@email", email }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditCustomer(int id, string name, string phoneNumber, string email)
        {
            string query = "UPDATE Customer SET name = @name, NumberPhone = @phoneNumber, Email = @email WHERE id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@name", name },
                { "@phoneNumber", phoneNumber },
                { "@email", email }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddProject(string name, int idCustomer, string description, int idArea)
        {
            Debug.WriteLine(idCustomer);
            Debug.WriteLine(idArea);

            string query = "INSERT INTO Project(Name, CustomerId, Description, AreaId) VALUES (@name, @idCustomer, @description, @idArea)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@idCustomer", idCustomer },
                { "@description", description },
                { "@idArea", idArea }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddArea(string name, int x1, int x2, int x3, int x4, int y1, int y2, int y3, int y4, string description)
        {

            string query = "INSERT INTO Area(Name, X1, X2, X3, X4, Y1, Y2, Y3, Y4, Description) VALUES (@name, @x1, @x2, @x3, @x4, @y1, @y2, @y3, @y4, @description)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@name", name },
                { "@x1", x1 },
                { "@x2", x2 },
                { "@x3", x3 },
                { "@x4", x4 },
                { "@y1", y1 },
                { "@y2", y2 },
                { "@y3", y3 },
                { "@y4", y4 },
                { "@description", description }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public ObservableCollection<Area> GetAreas()
        {
            string query = "SELECT ID, Name, X1, X2, X3, X4, Y1, Y2, Y3, Y4, Description FROM Area";

            DataTable result = ExecuteQuery(query);

            var areas = new ObservableCollection<Area>();

            if (result == null || result.Rows.Count == 0)
            {
                return areas;
            }

            foreach (DataRow row in result.Rows)
            {
                int iD = Convert.ToInt32(row["ID"]);
                string name = Convert.ToString(row["Name"]) ?? "Неизвестно";
                int X1 = Convert.ToInt32(row["X1"]);
                int X2 = Convert.ToInt32(row["X2"]);
                int X3 = Convert.ToInt32(row["X3"]);
                int X4 = Convert.ToInt32(row["X4"]);
                int Y1 = Convert.ToInt32(row["Y1"]);
                int Y2 = Convert.ToInt32(row["Y2"]);
                int Y3 = Convert.ToInt32(row["Y3"]);
                int Y4 = Convert.ToInt32(row["Y4"]);
                string description = Convert.ToString(row["Description"]) ?? "Неизвестно";

                Debug.WriteLine(Convert.ToString(iD), name);

                var area = new Area(iD, name, X1, X2, X3, X4, Y1, Y2, Y3, Y4, description);

                areas.Add(area);
            }

            return areas;
        }

        public (List<double> xCoords, List<double>  yCoords) GetProfile(int areaId)
        {
            string query = "SELECT X, Y FROM Profile WHERE AreaId = @areaId";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId }
            };

            DataTable result = ExecuteQuery(query, parameters);

            List<double> xCoords = new List<double>();
            List<double> yCoords = new List<double>();

            if (result == null || result.Rows.Count == 0)
            {
                return (xCoords, yCoords);
            }

            foreach (DataRow row in result.Rows)
            {
                int X = Convert.ToInt32(row["X"]);
                int Y = Convert.ToInt32(row["Y"]);

                Debug.WriteLine($"X: {X}");
                Debug.WriteLine($"Y: {Y}");

                xCoords.Add(X);
                yCoords.Add(Y);
            }

            return (xCoords, yCoords);
        }

        public List<Point> GetPicket(int areaId)
        {
            string query = "SELECT X, Y FROM Picket WHERE AreaId = @areaId";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId }
            };

            DataTable result = ExecuteQuery(query, parameters);

            List<Point> points = new List<Point>();

            if (result == null || result.Rows.Count == 0)
            {
                return points;
            }

            foreach (DataRow row in result.Rows)
            {
                int X = Convert.ToInt32(row["X"]);
                int Y = Convert.ToInt32(row["Y"]);

                points.Add(new Point(X, Y));
            }

            return points;
        }

        public void EditArea(int id, string name, int x1, int x2, int x3, int x4, int y1, int y2, int y3, int y4, string description)
        {
            string query = "UPDATE Area SET Name = @name, X1 = @x1, X2 = @x2, X3 = @x3, X4 = @x4, Y1 = @y1, Y2 = @y2, Y3 = @y3, Y4 = @y4, Description = @description WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@name", name },
                { "@x1", x1 },
                { "@x2", x2 },
                { "@x3", x3 },
                { "@x4", x4 },
                { "@y1", y1 },
                { "@y2", y2 },
                { "@y3", y3 },
                { "@y4", y4 },
                { "@description", description }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditProject(int id, string name, int idCustomer, string description, int idArea)
        {
            string query = "UPDATE Project SET Name = @name, CustomerId = @idCustomer, Description = @description, AreaId = @idArea WHERE id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@name", name },
                { "@idCustomer", idCustomer },
                { "@description", description },
                { "@idArea", idArea }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddEmployee(string name)
        {
            string query = "INSERT INTO Employee (Name) VALUES (@name)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@name", name }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditEmployee(int id, string name)
        {
            string query = "UPDATE Employee SET Name = @name WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@name", name }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void DeleteEmployee(int id)
        {
            string query = "DELETE FROM Employee WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddMeasurementEF(int areaId, double electricField, double frequency, int phase, int employeeId)
        {
            string query = "INSERT INTO MeasurementEF (AreaId, ElectricField, Frequency, Phase, EmployeeId) VALUES (@areaId, @electricField, @frequency, @phase, @employeeId)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId },
                { "@electricField", electricField },
                { "@frequency", frequency },
                { "@phase", phase },
                { "@employeeId", employeeId }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditMeasurementEF(int id, int areaId, double electricField, double frequency, int phase, int employeeId)
        {
            string query = "UPDATE MeasurementEF SET AreaId = @areaId, ElectricField = @electricField, Frequency = @frequency, Phase = @phase, EmployeeId = @employeeId WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@areaId", areaId },
                { "@electricField", electricField },
                { "@frequency", frequency },
                { "@phase", phase },
                { "@employeeId", employeeId }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void DeleteMeasurementEF(int id)
        {
            string query = "DELETE FROM MeasurementEF WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddMeasurementMF(int areaId, double magneticField, double frequency, int phase, int employeeId)
        {
            string query = "INSERT INTO MeasurementMF (AreaId, MagneticField, Frequency, Phase, EmployeeId) VALUES (@areaId, @magneticField, @frequency, @phase, @employeeId)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId },
                { "@magneticField", magneticField },
                { "@frequency", frequency },
                { "@phase", phase },
                { "@employeeId", employeeId }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditMeasurementMF(int id, int areaId, double magneticField, double frequency, int phase, int employeeId)
        {
            string query = "UPDATE MeasurementMF SET AreaId = @areaId, MagneticField = @magneticField, Frequency = @frequency, Phase = @phase, EmployeeId = @employeeId WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@areaId", areaId },
                { "@magneticField", magneticField },
                { "@frequency", frequency },
                { "@phase", phase },
                { "@employeeId", employeeId }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void DeleteMeasurementMF(int id)
        {
            string query = "DELETE FROM MeasurementMF WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddPicket(int areaId, int x, int y)
        {
            string query = "INSERT INTO Picket (AreaId, X, Y) VALUES (@areaId, @x, @y)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId },
                { "@x", x },
                { "@y", y }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditPicket(int id, int areaId, int x, int y)
        {
            string query = "UPDATE Picket SET AreaId = @areaId, X = @x, Y = @y WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@areaId", areaId },
                { "@x", x },
                { "@y", y }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void DeletePicket(int id)
        {
            string query = "DELETE FROM Picket WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void AddProfile(int areaId, int x, int y)
        {
            string query = "INSERT INTO Profile (AreaId, X, Y) VALUES (@areaId, @x, @y)";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId },
                { "@x", x },
                { "@y", y }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void EditProfile(int id, int areaId, int x, int y)
        {
            string query = "UPDATE Profile SET AreaId = @areaId, X = @x, Y = @y WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id },
                { "@areaId", areaId },
                { "@x", x },
                { "@y", y }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public void DeleteProfile(int id)
        {
            string query = "DELETE FROM Profile WHERE Id = @id";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@id", id }
            };

            DataTable result = ExecuteQuery(query, parameters);
        }

        public ObservableCollection<Employee> GetEmployees()
        {
            string query = "SELECT Id, Name FROM Employee";

            DataTable result = ExecuteQuery(query);
            var employees = new ObservableCollection<Employee>();

            Debug.WriteLine($"Employee resultCount: {result?.Rows.Count ?? 0}");

            if (result == null || result.Rows.Count == 0)
                return employees;

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                string name = Convert.ToString(row["Name"]) ?? "Неизвестно";

                var employee = new Employee(id, name);
                employees.Add(employee);
            }

            return employees;
        }

        public ObservableCollection<Model.Picket> GetPickets(int areaId)
        {
            string query = "SELECT Id, AreaId, X, Y FROM Picket WHERE AreaId = @areaId";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId }
            };

            DataTable result = ExecuteQuery(query, parameters);
            var pickets = new ObservableCollection<Model.Picket>();

            Debug.WriteLine($"Picket resultCount (AreaId {areaId}): {result?.Rows.Count ?? 0}");

            if (result == null || result.Rows.Count == 0)
                return pickets;

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                int areaIdRow = Convert.ToInt32(row["AreaId"]);
                int x = Convert.ToInt32(row["X"]);
                int y = Convert.ToInt32(row["Y"]);

                var picket = new Model.Picket(id, areaIdRow, x, y);
                pickets.Add(picket);
            }

            return pickets;
        }

        public ObservableCollection<Model.Profile> GetProfiles(int areaId)
        {
            string query = "SELECT Id, AreaId, X, Y FROM Profile WHERE AreaId = @areaId";

            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@areaId", areaId }
            };

            DataTable result = ExecuteQuery(query, parameters);
            var profiles = new ObservableCollection<Model.Profile>();

            Debug.WriteLine($"Profile resultCount (AreaId {areaId}): {result?.Rows.Count ?? 0}");

            if (result == null || result.Rows.Count == 0)
                return profiles;

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                int areaIdRow = Convert.ToInt32(row["AreaId"]);
                int x = Convert.ToInt32(row["X"]);
                int y = Convert.ToInt32(row["Y"]);

                var profile = new Model.Profile(id, areaIdRow, x, y);
                profiles.Add(profile);
            }

            return profiles;
        }

        public ObservableCollection<Model.MeasurementEF> GetMeasurementsEF()
        {
            string query = "SELECT Id, PicketId, ElectricField, Frequency, Phase, EmployeeId FROM MeasurementEF";

            DataTable result = ExecuteQuery(query);
            var measurements = new ObservableCollection<Model.MeasurementEF>();

            Debug.WriteLine($"MeasurementEF resultCount: {result?.Rows.Count ?? 0}");

            if (result == null || result.Rows.Count == 0)
                return measurements;

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                int picketId = Convert.ToInt32(row["PicketId"]);
                float electricField = Convert.ToSingle(row["ElectricField"]);
                float frequency = Convert.ToSingle(row["Frequency"]);
                int phase = Convert.ToInt32(row["Phase"]);
                int employeeId = Convert.ToInt32(row["EmployeeId"]);

                var measurement = new Model.MeasurementEF(id, picketId, employeeId, electricField, frequency, phase);
                measurements.Add(measurement);
            }

            return measurements;
        }

        public ObservableCollection<Model.MeasurementMF> GetMeasurementsMF()
        {
            string query = "SELECT Id, PicketId, MagneticField, Frequency, Phase, EmployeeId FROM MeasurementMF";

            DataTable result = ExecuteQuery(query);
            var measurements = new ObservableCollection<Model.MeasurementMF>();

            Debug.WriteLine($"MeasurementMF resultCount: {result?.Rows.Count ?? 0}");

            if (result == null || result.Rows.Count == 0)
                return measurements;

            foreach (DataRow row in result.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                int picketId = Convert.ToInt32(row["PicketId"]);
                float magneticField = Convert.ToSingle(row["MagneticField"]);
                float frequency = Convert.ToSingle(row["Frequency"]);
                int phase = Convert.ToInt32(row["Phase"]);
                int employeeId = Convert.ToInt32(row["EmployeeId"]);

                var measurement = new Model.MeasurementMF(id, picketId, employeeId, magneticField, frequency, phase);
                measurements.Add(measurement);
            }

            return measurements;
        }

        public double GetElectricFieldByPicketId(int picketId)
        {
            var measurements = GetMeasurementsEF();

            Debug.WriteLine($"picketId {picketId}");
            Debug.WriteLine($"measurements {measurements}");

            var measurement = measurements.FirstOrDefault(m => m.PicketId == picketId);

            return measurement.ElectricField;
        }

        public double GetMagneticFieldByPicketId(int picketId)
        {
            var measurements = GetMeasurementsMF();

            var measurement = measurements.FirstOrDefault(m => m.PicketId == picketId);

            return measurement.MagneticField;
        }
    }
}