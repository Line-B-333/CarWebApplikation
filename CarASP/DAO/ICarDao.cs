using CarASP.Models;
using System.Security.Principal;

namespace CarASP.DAO;

/// <summary>
/// This DAO interface defines the CRUD methods 
/// and supplementary functionality
/// for the Account table and Account objects
/// </summary>
public interface ICarDao
{
    /// <summary>
    /// Inserts a new car object
    /// </summary>
    /// <param name="car"></param>
    /// <returns>The new db identity of the inserted account</returns>
    int Insert(Car car);

    /// <summary>
    /// Gets all existing cars from the Car table
    /// </summary>
    /// <returns>all existing cars from the Car table</returns>
    IEnumerable<Car> GetAll();

    /// <summary>
    /// Finds an existing car from the primary key: licenseplate
    /// </summary>
    /// <param name="licenseplate">The licenseplate of the car to find</param>
    /// <returns>The car, if it exists. Otherwise NULL</returns>
    Car? Get(string licenseplate);

    /// <summary>
    /// Updates an car
    /// </summary>
    /// <param name="car">The car to update (based on the licenseplate)</param>
    /// <returns>Whether the car was found</returns>
    bool Update(Car car);

    /// <summary>
    /// Deletes an account
    /// </summary>
    /// <param name="licenseplate">The licenseplate of the car to delete</param>
    /// <returns>Whether the corresponding car was found</returns>
    bool Delete(string licenseplate);

    /// <summary>
    /// Finds and retrieves all cars that match part of the licenseplate.
    /// </summary>
    /// <param name="partOflLicenseplate">The part of the licenseplate names to match.</param>
    /// <returns>All cars with a licenseplate matching the part of licenseplate provided.</returns>
    IEnumerable<Car> FindCarsFromPartOfName(string partOflLicenseplate);

    /// <summary>
    /// Transfers a specified amount from one account to another
    /// </summary>
    /// <param name="sourceAccountId">The id of the account to transfer from</param>
    /// <param name="destinationAccountId">The id of the account to transfer to</param>
    /// <param name="amount">How much to transfer</param>
    //void TransferFunds(int sourceAccountId, int destinationAccountId, decimal amount);
}
