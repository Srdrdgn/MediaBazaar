using Class_Library.Data_Access_Layer;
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
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi500105_mediabazar;User Id=dbi500105_mediabazar;Password=OurChosenPassword;";


        public bool createProduct(string productName, int stocks, Decimal price, string category)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "INSERT INTO Product(productName,stocks, price, category) VALUES (@productName, @stocks, @price, @category)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("productName", productName);
                    cmd.Parameters.AddWithValue("stocks", stocks);
                    cmd.Parameters.AddWithValue("price", price);
                    cmd.Parameters.AddWithValue("category", category);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                    conn.Close();
                }
                    
            }
            catch(Exception ex)
            {
                throw ex;
            }
            
            
              
            
        }
        public bool editProduct(Product product/*int productID, string productName, int stocks, Decimal price, string category*/)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    conn.Open();
                    string sql = "UPDATE Product SET productName=@productName, stocks=@stocks, price=@price, category=@category WHERE productID=@productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@productID", product.ProductID);
                    cmd.Parameters.AddWithValue("productName", product.ProductName);
                    cmd.Parameters.AddWithValue("stocks", product.Stocks);
                    cmd.Parameters.AddWithValue("price", product.Price);
                    cmd.Parameters.AddWithValue("category", product.Category);
                    cmd.ExecuteNonQuery();
                    return true;
                }

            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public Product getProduct(int productID)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM Product WHERE productID=@productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("productID", productID);

                    SqlDataReader rd = cmd.ExecuteReader();
                    if (rd.Read())
                    {
                        Product product = new Product(productID: rd.GetInt32("productID"), productName: rd.GetString("productName"), stocks: rd.GetInt32("stocks"), price: rd.GetDecimal("price"), category: rd.GetString("category"));
                        return product;
                    }
                    return null;
                }
                    
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
        public bool removeProduct(int productID)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM Product WHERE productID=@productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("productID", productID);
                    
                    cmd.ExecuteNonQuery();
                    return true;
                    conn.Close();
                }
                    
            }
            catch(Exception e)
            {
                throw e;
            }
        }
        public List<Product> GetAllProducts()
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "SELECT * FROM Product ORDER BY productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<Product> products = new List<Product>();
                    
                    while (dr.Read())
                    {
                        Product product = new Product(productID: dr.GetInt32("productID"), productName: dr.GetString("productName"), stocks: dr.GetInt32("stocks"), price: dr.GetDecimal("price"), category: dr.GetString("category"));
                        products.Add(product);
                    }
                    return products;
                    
                }
                    
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }

        public List<ProductDisplay> displayDeliveryProduct()
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "SELECT productName, stocks FROM Product ORDER BY productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    conn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<ProductDisplay> products = new List<ProductDisplay>();

                    while (dr.Read())
                    {
                        ProductDisplay product = new ProductDisplay(productName: dr.GetString("productName"), stocks: dr.GetInt32("stocks"));
                        products.Add(product);
                    }
                    return products;
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool delivery(string productName, int stocks)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    conn.Open();
                    string sql = "UPDATE Product SET stocks = stocks - @stocks WHERE productName = @productName;" +
                     "UPDATE Store SET stocks = stocks + @stocks WHERE productName = @productName;";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@stocks", stocks);
                    cmd.Parameters.AddWithValue("@productName", productName);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
