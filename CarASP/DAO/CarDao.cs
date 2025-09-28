using System.Security.Principal;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CarASP.Models;
using Microsoft.Data.SqlClient;

namespace CarASP.DAO
{


    public class CarDao : ICarDao
    {
        #region SQL statements
        private readonly string _deleteSql = "DELETE FROM Cars WHERE licenseplate = @licenseplate";
        private readonly string _selectSingleSql = "SELECT * FROM Cars WHERE licenseplate = @licenseplate";
        private readonly string _selectAllSql = "SELECT * FROM Cars";
        private readonly string _insertSql = "INSERT INTO Cars (licenseplate, make, model, color) VALUES (@licenseplate, @make, @model, @color);";
        private readonly string _updateSql = "UPDATE Cars SET make=@make, model=@model, color=@color WHERE licenseplate=@licenseplate";
        //private readonly string _updateSourceAccountSql = "UPDATE Account SET Balance = Balance - @amount WHERE id=@id";
        //private readonly string _updateDestinationAccountSql = "UPDATE Account SET Balance = Balance + @amount WHERE id=@id";
        private readonly string _findCarFromPartOfNameSql = "SELECT * FROM Account WHERE name LIKE @partOfName";
        #endregion

        private string connectionString = "Data Source=localhost;Initial Catalog=CarExercise;Persist Security Info=True;User ID=sa;Password=@12tf56so;TrustServerCertificate=True";


        ////////////////////
        // - Insert car - //
        ////////////////////

        public int Insert(Car car)
        {

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            try
            {
                SqlCommand command = new SqlCommand(_insertSql, connection);
                command.Parameters.AddWithValue("@licenseplate", car.Licenseplate);
                command.Parameters.AddWithValue("@make", car.Make);
                command.Parameters.AddWithValue("@model", car.Model);
                command.Parameters.AddWithValue("@color", car.Color);
                // SCOPE_IDENTITY returns the new ID
                object result = command.ExecuteScalar();
                // Whatever value the database gives you,
                // it converts it to an integer and returns it.
                return Convert.ToInt32(result);

            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to insert account object. The exception was: '{ex.Message}'", ex);
            }
        }

        /////////////////////
        // - Get all car - //
        /////////////////////
        public IEnumerable<Car> GetAll()
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand(_selectAllSql, connection);

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                return DataReaderToAccounts(reader);
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to read all rows from the Account table. The exception was: '{ex.Message}'", ex);
            }
        }

        //////////////////////////////////
        // - Get car from licensplate - //
        //////////////////////////////////

        public Car? Get(string licenseplate)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand(_selectSingleSql, connection);
            command.Parameters.AddWithValue("@licenseplate", licenseplate);

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return SingleDataReaderRowToAccount(reader);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to find account with licenseplate '{licenseplate}'. The exception was: '{ex.Message}'", ex);
            }
        }

        /////////////////////////////////////
        // - Update car from licensplate - //
        /////////////////////////////////////

        public bool Update(Car car)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand(_updateSql, connection);
            command.Parameters.AddWithValue("@licenseplate", car.Licenseplate);
            command.Parameters.AddWithValue("@make", car.Make);
            command.Parameters.AddWithValue("@model", car.Model);
            command.Parameters.AddWithValue("@color", car.Color);

            try
            {
                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to update car. The exception was: '{ex.Message}'", ex);
            }
        }

        /////////////////////////////////////
        // - Delete car from licensplate - //
        /////////////////////////////////////

        public bool Delete(string licenseplate)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(_deleteSql, connection);
                command.Parameters.AddWithValue("@licenseplate", licenseplate);
                return command.ExecuteNonQuery() == 1;
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to delete a row from the Account table using licenseplate={licenseplate} . The exception was: '{ex.Message}'", ex);
            }
        }

        /////////////////////////////////////////////
        // - Find car from part licensplate name - //
        /////////////////////////////////////////////

        public IEnumerable<Car> FindCarsFromPartOfName(string partOfLicenseplate)
        {

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand(_findCarFromPartOfNameSql, connection);
            command.Parameters.AddWithValue("@partOfLicenseplate", $"%{partOfLicenseplate}%");

            try
            {
                SqlDataReader reader = command.ExecuteReader();
                return DataReaderToAccounts(reader);

            }
            catch (Exception ex)
            {
                throw new Exception($"Exception while trying to read rows with '{partOfLicenseplate}' in their name from the Account table. The exception was: '{ex.Message}'", ex);
            }
        }

        ////////////////////////
        // - Helper methods - //
        ////////////////////////

        private Car SingleDataReaderRowToAccount(SqlDataReader reader)
        {
            Car car = new Car();
            car.Licenseplate = (string)reader["licenseplate"];
            car.Make = (string)reader["make"];
            car.Model = (string)reader["model"];
            car.Color = (string)reader["color"];
            return car;
        }
        private IEnumerable<Car> DataReaderToAccounts(SqlDataReader reader)
        {
            List<Car> accounts = new List<Car>();
            while (reader.Read())
            {
                accounts.Add(SingleDataReaderRowToAccount(reader));
            }
            return accounts;
        }

        /*
       public void TransferFunds(int sourceAccountId, int destinationAccountId, decimal amount)
       {
           using SqlConnection connection = new SqlConnection(ConnectionString);
           connection.Open();
           SqlTransaction transaction = connection.BeginTransaction();
           SqlCommand sourceCommand = new SqlCommand(_updateSourceAccountSql, connection);
           sourceCommand.Parameters.AddWithValue("@amount", amount);
           sourceCommand.Parameters.AddWithValue("@id", sourceAccountId);
           sourceCommand.Transaction = transaction;

           SqlCommand destinationCommand = new SqlCommand(_updateDestinationAccountSql, connection);
           destinationCommand.Parameters.AddWithValue("@amount", amount);
           destinationCommand.Parameters.AddWithValue("@id", destinationAccountId);
           destinationCommand.Transaction = transaction;

           try
           {
               sourceCommand.ExecuteNonQuery();
               destinationCommand.ExecuteNonQuery();
               transaction.Commit();
           }
           catch (Exception ex)
           {
               try
               {
                   transaction.Rollback();
                   throw new Exception($"Error while moving {amount} from account with id {sourceAccountId} to account with id {destinationAccountId}. The error was {ex.Message}. Transaction successfully rolled back.", ex);
               }
               catch (Exception exRollback)
               {
                   throw new Exception($"Error while rolling back transaction which occurred while moving {amount} from account with id {sourceAccountId} to account with id {destinationAccountId}. The error was {exRollback.Message}", exRollback);
               }
           }
       }




       #region Internal helper methods for converting DataReader tuples to objects


       */
    }
}