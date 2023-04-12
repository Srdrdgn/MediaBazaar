using Class_Library.Data_Access_Layer;
using LogicLayer.Container;
using LogicLayer.Interface;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class StoreDAL : IStore
    {
        public bool SendRequest(string productName, int stock)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "INSERT INTO Store(productName, stocks) VALUES(@productName, @stocks)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("productName", productName);
                    cmd.Parameters.AddWithValue("stocks", stock);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }   
        }

        public List<Store> GetAllRequests()
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    List<Store> stocks = new List<Store>();
                    conn.Open();
                    string sql = "SELECT * FROM Store ";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader rd = cmd.ExecuteReader();
                    while(rd.Read())
                    {
                        Store store = new Store(productID: rd.GetInt32("productID"),productName: rd.GetString("productName"), stock: rd.GetInt32("stocks"));
                        stocks.Add(store);
                    }
                    return stocks;
                   
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
        public bool RemoveRequest(int productID)
        {
            try
            {
                using (SqlConnection conn = DataBaseConnection.CreateConnection())
                {
                    string sql = "DELETE FROM Store WHERE productID=@productID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@productID", productID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
