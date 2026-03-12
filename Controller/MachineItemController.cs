using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSNN_LeLong.Database;
using TSNN_LeLong.Model;

namespace TSNN_LeLong.Controller
{
    internal class MachineItemController
    {
        DatabaseConnection db = new DatabaseConnection();

        public List<MachineItem> GetItemsByMachine(string machineID)
        {
            List<MachineItem> list = new List<MachineItem>();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM MachineItem WHERE machineID=@machineID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@machineID", machineID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MachineItem item = new MachineItem
                    {
                        ItemID = (int)reader["itemID"],
                        MachineID = reader["machineID"].ToString(),
                        ItemName = reader["itemName"].ToString(),
                        MaintainanceCycle = (int)reader["maintainanceCycle"],
                        LastMaintenanceDate = (DateTime)reader["lastMaintenanceDate"],
                        NextMaintenanceDate = (DateTime)reader["nextMaintenanceDate"]
                    };

                    list.Add(item);
                }
            }

            return list;
        }

        public List<MachineItem> GetAllMachineItems()
        {
            List<MachineItem> list = new List<MachineItem>();

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open(); 

                string query = "SELECT * FROM MachineItem";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MachineItem item = new MachineItem
                    {
                        ItemID = (int)reader["itemID"],
                        MachineID = reader["machineID"].ToString(),
                        ItemName = reader["itemName"].ToString(),
                        MaintainanceCycle = (int)reader["maintainanceCycle"],
                        LastMaintenanceDate = (DateTime)reader["lastMaintenanceDate"],
                        NextMaintenanceDate = (DateTime)reader["nextMaintenanceDate"]
                    };

                    list.Add(item);
                }
            }
            MessageBox.Show(list.Count.ToString());
            return list;
        }
    }
}
