using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _09_DatabaseProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Adonet ile Database İşlemleri

            Console.WriteLine(("***** C# Database Product-Category İnformation System ***** ").ToUpper());
            Console.WriteLine();
            Console.WriteLine();

            string tableNumber;

            Console.WriteLine("----------------------------------------------------------------");
            Console.WriteLine("1-Product Categories");
            Console.WriteLine("2-Products");
            Console.WriteLine("3-Orders");
            Console.WriteLine("4-Exit");
            Console.WriteLine("Please enter the table number you wish to retrieve: ");
            tableNumber = Console.ReadLine();
            Console.WriteLine("----------------------------------------------------------------");

            // Database Connection
            SqlConnection connection = new SqlConnection("Data Source=.;initial Catalog=EgitimKampiDb;integrated security=true");
            // Open Connection
            connection.Open();
            // Sql Command:Sorguyu çalıştırmak için kullanılır.
            SqlCommand command = new SqlCommand("Select * From TblCategory", connection);
            // Sql Data Adapter:Veritabanından verileri alır ve bellekte tutar.Köprü görevi görür. 
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable); // Verileri DataTable'a doldurur.
            connection.Close();

            foreach(DataRow  row in dataTable.Rows)
            {
                foreach (var item in row.ItemArray)
                {                     
                    Console.Write(item.ToString());
                }
                Console.WriteLine();
            }

            Console.Read();
        }
    }
}
