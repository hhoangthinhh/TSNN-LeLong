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
            return list;
        }
        public bool UpdateMachineItems(List<MachineItem> items)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (var item in items)
                    {
                        string query = @"UPDATE MachineItem
                                 SET lastMaintenanceDate = @lastDate,
                                     nextMaintenanceDate = @nextDate
                                 WHERE machineID = @machineID AND itemName = @itemName";

                        SqlCommand cmd = new SqlCommand(query, conn, transaction);

                        cmd.Parameters.AddWithValue("@lastDate", item.LastMaintenanceDate);
                        cmd.Parameters.AddWithValue("@nextDate", item.NextMaintenanceDate);
                        cmd.Parameters.AddWithValue("@machineID", item.MachineID);
                        cmd.Parameters.AddWithValue("@itemName", item.ItemName);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("kkkk");
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    MessageBox.Show("vailon");
                    return false;
                }
            }
        }
    }
}
