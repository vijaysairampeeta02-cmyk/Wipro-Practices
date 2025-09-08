using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data;
using Microsoft.Data.SqlClient;

namespace adodemo1
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = @"Data Source=DESKTOP-33IIQSN;Initial Catalog=wiprocut;TrustServerCertificate=True; Integrated Security=True";

            /*using (SqlConnection connection = new SqlConnection(connectionString)) {*/
            /*connection.Open();
            SqlCommand cmd = new SqlCommand("select * from Employee1", connection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["emp_id"]}, Name: {reader["emp_name"]}, Salary: {reader["emp_salary"]}");

            }        
           }*/

           using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                DataTable t1 = new DataTable("customers");
                t1.Columns.Add("custid", typeof(int));
                t1.Columns.Add("custname", typeof(string));
                t1.Columns.Add("price", typeof(int));
                t1.Rows.Add(101, "Ammu", 6000);
                t1.Rows.Add(102, "Tansi", 8000);
                t1.Rows.Add(103, "Cherry", 7000);

                DataTable t2 = new DataTable("orders");
                t2.Columns.Add("orderid", typeof(int));
                t2.Columns.Add("custid", typeof(int));
                t2.Columns.Add("orderdate", typeof(DateTime));
                t2.Rows.Add(1, 101, DateTime.Now);
                t2.Rows.Add(2, 102, DateTime.Now.AddDays(-1));
                t2.Rows.Add(3, 103, DateTime.Now.AddDays(-2));
                t2.Rows.Add(4, 101, DateTime.Now.AddDays(-3));
                t2.Rows.Add(5, 102, DateTime.Now.AddDays(-4));
                DataSet ds = new DataSet();
                ds.Tables.Add(t1);
                ds.Tables.Add(t2);

                foreach (DataTable t in ds.Tables)
                {
                    Console.WriteLine($"--- Table : {t.TableName} ---");
                    foreach (DataColumn column in t.Columns)
                    {
                        Console.WriteLine($"{column.ColumnName}\t");
                    }
                    Console.WriteLine();
                    foreach (DataRow row in t.Rows)
                    {
                        foreach (var item in row.ItemArray)
                        {
                            Console.WriteLine($"{item}\t");
                        }
                        Console.WriteLine();
                    }
                    Console.WriteLine();
                }
            }

        }
    }
}