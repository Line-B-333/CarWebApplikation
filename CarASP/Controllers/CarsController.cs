using CarASP.DAO;
using CarASP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;

namespace CarASP.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CarsController : ControllerBase
    {

        //TODO: fix
        [HttpPost]
        public int InsertCar(Car car)
        {
            ICarDao carDao = new CarDao();
            return carDao.Insert(car);
        }

        [HttpGet]
        public IEnumerable<Car> GetAll()
        {
            ICarDao carDao = new CarDao();
            return carDao.GetAll();
        }

        [HttpGet]
        [Route("{licenseplate}")]
        public Car? GetCarUsingLicensplate(string licenseplate)
        {
            ICarDao carDao = new CarDao();
            return carDao.Get(licenseplate);
        }

        [HttpDelete]
        [Route("{licenseplate}")]
        public bool DeleteAccountUsingId(string licenseplate)
        {
            ICarDao carDao = new CarDao();
            return carDao.Delete(licenseplate);
        }

        //TODO: fix
        [HttpPut]
        [Route("{licenseplate}")]
        public bool UpdateAccountUsingId(Car car)
        {
            ICarDao carDao = new CarDao();
            return carDao.Update(car);
        }
    }
}
