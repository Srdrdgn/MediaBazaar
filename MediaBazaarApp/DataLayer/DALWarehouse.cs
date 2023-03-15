using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DataLayer
{
    public class DALWarehouse : IWarehouse
    {
        SqlConnection connection;

        public DALWarehouse(SqlConnection connection)
        {
            this.connection = connection;
        }

        public bool createProduct(string productName, int quantity, Decimal price, string category)
        {
            try
            {
                connection.Open();
                string sql = "INSERT INTO Product(productName,quantity, price, category) VALUES (@productName, @quantity, @price, @category)";
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("productName", productName);
                cmd.Parameters.AddWithValue("quantity", quantity);
                cmd.Parameters.AddWithValue("price", price);
                cmd.Parameters.AddWithValue("category",category);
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
        public bool editProduct(string productName, int quantity, Decimal price, string category)
        {
            try
            {
                connection.Open();
                string sql = "UPDATE Product SET productName=@productName, quantity=@quantity, price=@price, category=@category";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("productName", productName);
                cmd.Parameters.AddWithValue("quantity", quantity);
                cmd.Parameters.AddWithValue("price", price);
                cmd.Parameters.AddWithValue("category", category);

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
        public Product getProduct(int productID)
        {
            try
            {
                connection.Open();
                string sql = "SELECT * FROM Product WHERE productID=@productID";
                SqlCommand cmd = new SqlCommand(sql, connection);

                cmd.Parameters.AddWithValue("productID", productID);

                SqlDataReader rd = cmd.ExecuteReader();
                if(rd.Read())
                {
                    Product product = new Product(productID: rd.GetInt32("productID"), productName: rd.GetString("productName"), quantity: rd.GetInt32("quantity"), price: rd.GetDecimal("price"), category: rd.GetString("category"));
                    return product;
                }
                return null;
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
        public bool removeProduct(int productID)
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE productID=@productID");

                cmd.Parameters.AddWithValue("productID", productID);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception e)
            {
                throw e;
            }
            finally
            {
                connection.Close();
            }
        }
        public List<Product> GetAllProducts()
        {
            try
            {
                connection.Open();
                List<Product> products = new List<Product>();
                string sql = "SELECT * FROM Product";
                SqlCommand cmd = new SqlCommand(sql, connection);

                SqlDataReader dr = cmd.ExecuteReader();
                while(dr.Read())
                {
                    Product product = new Product(productID: dr.GetInt32("productID"), productName: dr.GetString("productName"), quantity: dr.GetInt32("quantity"), price: dr.GetDecimal("price"), category: dr.GetString("category"));
                    products.Add(product);
                }
                return products;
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
    }
}
