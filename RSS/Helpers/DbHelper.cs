using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RSS.DatabaseHelper
{
    public static class DbHelper
    {
        public static string connectionString = "Server=JASSER\\SQLEXPRESS;Database=RSS;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=false;TrustServerCertificate=true";
        public enum NonQueryCommandType
        {
            Insert = 0,
            Update = 1,
            Delete = 2
        }

        public static string ExecuteSQLCommandNonQuery(string commandText, NonQueryCommandType type)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                SqlCommand sqlCommand = new SqlCommand(commandText, connection);
                connection.Open();
                sqlCommand.ExecuteNonQuery();
                connection.Close();
                if (type == NonQueryCommandType.Insert)
                {
                    return "Insert Done Succefully ";
                }
                else if (type == NonQueryCommandType.Update)
                {
                    return "Update Done Succefully";
                }
                else
                {
                    return "Delete Done Succefully";

                }
            }
            catch (Exception ex)
            {
                return "Something Went Wrong While Proccess Request";
            }



        }
        public static DataTable ExecuteSQLQuery(string command)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand(command, connection);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable datatable = new DataTable();
            dataAdapter.Fill(datatable);
            return datatable;
        }
    }
}
