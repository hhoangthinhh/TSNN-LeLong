using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSNN_LeLong.Database;
using TSNN_LeLong.Model;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace TSNN_LeLong.Controller
{
    internal class MachineController
    {
        DatabaseConnection db = new DatabaseConnection();

        public List<Machine> GetAllMachines()
        {
            List<Machine> list = new List<Machine>();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Machine";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Machine m = new Machine
                    {
                        MachineID = reader["machineID"].ToString(),
                        MachineName = reader["machineName"].ToString(),
                        ChargingRodTypeID = (int)reader["chargingRodTypeID"],
                        Loca = reader["loca"].ToString(),
                        Sta = (int)reader["sta"],
                        Descript = reader["descript"].ToString()
                    };

                    list.Add(m);
                }
            }

            return list;
        }

        public Machine GetMachineByID(string machineID)
        {
            Machine machine = new Machine();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Machine WHERE machineID=@machineID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@machineID", machineID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    machine = new Machine
                    {
                        MachineID = reader["machineID"].ToString(),
                        MachineName = reader["machineName"].ToString(),
                        ChargingRodTypeID = (int)reader["chargingRodTypeID"],
                        Loca = reader["loca"].ToString(),
                        Sta = (int)reader["sta"],
                        Descript = reader["descript"].ToString()
                    };
                }
            }

            return machine;
        }
    }
}
