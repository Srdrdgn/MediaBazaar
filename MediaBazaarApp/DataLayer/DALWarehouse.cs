using LogicLayer.Container;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class DALWarehouse
    {
        SqlConnection connection;

        public DALWarehouse(SqlConnection connection)
        {
            this.connection = connection;
        }

        public bool CreateProduct(Product product)
        {
            try
            {
                connection.Open();
                string sql = "INSERT INTO() VALUES ()";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("productName", product.ProductName);
                cmd.Parameters.AddWithValue("", product.Quantity);
                cmd.Parameters.AddWithValue("", product.Price);
                cmd.Parameters.AddWithValue("",product.Category);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                connection.Close();
            }
        }
        //public bool EditProduct(string productName, int quantity, Decimal price, string category)
        //{

        //}
        //public Product GetProduct(int productID)
        //{

        //}
        //public bool RemoveProduct(int productID)
        //{

        //}
        //public List<Product> GetAllProducts()
        //{

        //}
    }
}
