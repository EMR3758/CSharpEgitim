using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_DatabaseCrud
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Crud --> Create, Read, Update, Delete
            Console.WriteLine("***** Menu Order Process Panel *****");
            Console.WriteLine("--------------------------------");
            #region Category Add Process
            //Console.WriteLine("1-Add New Order");
            //string categoryName = Console.ReadLine();

            //SqlConnection connection = new SqlConnection("Data Source=.;initial Catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("insert into TblCategory (CategoryName) values (@p1)", connection);
            //command.Parameters.AddWithValue("@p1", categoryName);
            //command.ExecuteNonQuery();
            //connection.Close();

            //Console.WriteLine("Order Added Successfully!");
            #endregion

            #region Product Add Process

            //Console.Write("Add New Product Name: ");
            //string productName = Console.ReadLine();

            //Console.Write("Enter Product Price: ");
            //decimal productPrice;
            //decimal.TryParse(Console.ReadLine(), out productPrice);

            //SqlConnection connection = new SqlConnection(
            //    "Data Source=.;Initial Catalog=EgitimKampiDb;Integrated Security=true");

            //connection.Open();

            //SqlCommand command = new SqlCommand(
            //    "INSERT INTO TblProducts (ProductName, ProductPrice, ProductStatus) VALUES (@p1,@p2,@p3)",
            //    connection);

            //command.Parameters.AddWithValue("@p1", productName);
            //command.Parameters.AddWithValue("@p2", productPrice);
            //command.Parameters.AddWithValue("@p3", true);

            //command.ExecuteNonQuery();
            //connection.Close();

            //Console.WriteLine("Product Added Successfully!");

            #endregion

            #region Product Lıst Process

            //SqlConnection connection = new SqlConnection (
            //    "Data Source=.;Initial Catalog=EgitimKampiDb;Integrated Security=true");
            //connection.Open ();

            //SqlCommand command = new SqlCommand("Select * From TblProducts", connection);
            //SqlDataAdapter adapter  = new SqlDataAdapter(command);
            //DataTable dataTable = new DataTable();
            //adapter.Fill(dataTable);
            //foreach(DataRow row in dataTable.Rows) 
            //{ 
            //   foreach(var item in row.ItemArray) 
            //    {
            //        Console.Write(item.ToString() + " ");
            //    }
            //    Console.WriteLine();

            //}

            //connection.Close();



            #endregion

            #region Product Delete Process
            //Console.Write("Enter the Product ID to delete: ");
            //int productId = int.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection(
            //    "Data Source=.;Initial Catalog=EgitimKampiDb;Integrated Security=true");
            //connection.Open();

            //SqlCommand command = new SqlCommand(
            //    "Delete From TblProducts Where ProductID=@p1", connection);
            //command.Parameters.AddWithValue("@p1", productId);
            //command.ExecuteNonQuery();

            //connection.Close();
            //Console.WriteLine("Product Deleted Successfully!");

            #endregion

            #region Product Update Process

            Console.Write("Enter the Product ID to update: ");
            int productId = int.Parse(Console.ReadLine());
            Console.Write("Enter the New Product Name: ");
            string productName = Console.ReadLine();
            Console.Write("Enter the New Product Price: ");
            decimal productPrice = decimal.Parse(Console.ReadLine());


            SqlConnection connection = new SqlConnection(
                "Data Source=.;Initial Catalog=EgitimKampiDb;Integrated Security=true");
            connection.Open();
            SqlCommand command = new SqlCommand(
                "Update TblProducts Set ProductName=@p1, ProductPrice=@p2 Where ProductID=@p3", connection);
            command.Parameters.AddWithValue("@p1", productName);
            command.Parameters.AddWithValue("@p2", productPrice);
            command.Parameters.AddWithValue("@p3", productId);
            command.ExecuteNonQuery();

            connection.Close();
            Console.WriteLine("Product Updated Successfully!");
            #endregion

            Console.Read();
        }
    }
}
