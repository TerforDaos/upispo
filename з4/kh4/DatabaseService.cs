using Microsoft.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System;

namespace MosaicSystem.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    DataTable result = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(result);
                    }
                    return result;
                }
            }
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

        // Специализированные методы для подсистем
        public DataTable GetProducts()
        {
            return ExecuteQuery("SELECT * FROM Products ORDER BY Name");
        }

        public DataTable GetMaterials()
        {
            return ExecuteQuery("SELECT * FROM Materials ORDER BY Name");
        }

        public DataTable GetPartners()
        {
            return ExecuteQuery("SELECT * FROM Partners ORDER BY CompanyName");
        }

        public DataTable GetEmployees()
        {
            return ExecuteQuery(@"
                SELECT u.*, r.RoleName 
                FROM Users u
                INNER JOIN Roles r ON u.RoleID = r.RoleID
                ORDER BY u.FullName");
        }

        public DataTable GetSuppliersForMaterial(int materialId)
        {
            SqlParameter[] parameters = { new SqlParameter("@MaterialID", materialId) };
            return ExecuteQuery("EXEC GetSuppliersForMaterial @MaterialID", parameters);
        }

        public DataTable GetLowStockMaterials()
        {
            return ExecuteQuery(@"
                SELECT * FROM Materials 
                WHERE CurrentStock <= MinStockLevel
                ORDER BY CurrentStock ASC");
        }

        public void UpdateMaterialStock(int materialId, decimal quantity)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaterialID", materialId),
                new SqlParameter("@Quantity", quantity)
            };

            ExecuteNonQuery(@"
                UPDATE Materials 
                SET CurrentStock = CurrentStock + @Quantity 
                WHERE MaterialID = @MaterialID", parameters);
        }
    }
}