using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSNN_LeLong.Database;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.Controller
{
    internal class MaintenanceHistoryController
    {
        DatabaseConnection db = new DatabaseConnection();

        public List<MaintenanceHistoryView> GetHistoryByMachine(string machineID)
        {
            List<MaintenanceHistoryView> list = new List<MaintenanceHistoryView>();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("GetMaintenanceHistoryByMachine", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@machineID", machineID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MaintenanceHistoryView history = new MaintenanceHistoryView
                    {
                        MachineID = reader["machineID"].ToString(),
                        MachineName = reader["machineName"].ToString(),
                        ItemName = reader["itemName"].ToString(),
                        MaintenanceDate = (DateTime)reader["maintenanceDate"],
                        MaintencanceContent = reader["maintencanceContent"].ToString(),
                        FullName = reader["fullName"].ToString()
                    };

                    list.Add(history);
                }
            }

            return list;
        }
    }
}
