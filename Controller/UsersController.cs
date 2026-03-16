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
    internal class UsersController
    {
        DatabaseConnection db = new DatabaseConnection();

        public Users Login(string username, string password)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE userName=@user AND pass=@pass";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Users
                    {
                        UserID = reader["userID"].ToString(),
                        UserName = reader["userName"].ToString(),
                        FullName = reader["fullName"].ToString(),
                        Roles = (int)reader["roles"]
                    };
                }
            }

            return null;
        }

        public Users GetUserById(string userID)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE userID = @userID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userID", userID);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Users
                    {
                        UserID = reader["userID"].ToString(),
                        UserName = reader["userName"].ToString(),
                        FullName = reader["fullName"].ToString(),
                        Roles = Convert.ToInt32(reader["roles"])
                    };
                }
            }

            return null;
        }
    }
}
