using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDatSanBong.Class
{
    internal class DataProcessor
    {
        SqlConnection sqlConnect = null;
        string connectStr = "Data Source = MSI\\SQLEXPRESS01; Initial Catalog=QuanLyDatSanBong3; Integrated Security=true";
        public void OpenConnect()
        {
            sqlConnect = new SqlConnection(connectStr);
            if (sqlConnect.State != ConnectionState.Open)
            {
                sqlConnect.Open();
            }
        }
        public void CloseConnect()
        {
            if (sqlConnect.State != ConnectionState.Closed)
            {
                sqlConnect.Close();
                sqlConnect.Dispose();
            }
        }
        public DataTable ReadData(string sqlSelect)
        {
            DataTable dt = new DataTable();
            OpenConnect();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlSelect, sqlConnect);
            adapter.Fill(dt);
            sqlConnect.Close();
            adapter.Dispose();
            return dt;
        }
        public void UpdateData(string sql) // Truyen vao cau lenh update
        {

            SqlCommand cmd = new SqlCommand(sql);
            OpenConnect();
            cmd.CommandText = sql;
            cmd.Connection = sqlConnect;
            cmd.ExecuteNonQuery();
            CloseConnect();
            cmd.Dispose();
        }
    }
}

