using Lab2.DataAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lab3.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
         private CarDbContext _db;

        public CarController()
        {
            _db = new CarDbContext();
        }

        [HttpGet]
        public Car[] GetCars()
        {
            return _db.Cars.ToArray();
        }

        [HttpGet("{id}")]
        public Car? GetCar(int id)
        {
            return _db.Cars.FirstOrDefault(s => s.Id == id);
        }

        [HttpPost]
        public void Post([FromBody] Car car)
        {
            _db.Cars.Add(car);
            _db.SaveChanges();
        }

        [HttpDelete("{id}")]
        public void DeleteCar(int id)
        {
            var car = _db.Cars.FirstOrDefault(s => s.Id == id);
            if (car != null)
            {
                _db.Cars.Remove(car);
                _db.SaveChanges();
            }
        }

        [HttpPut("{id}")]
        public void UpdateCar(int id, [FromBody] Car car)
        {
            var existing = _db.Cars.FirstOrDefault(s => s.Id == id);
            if (existing != null)
            {
                existing.Brand = car.Brand;
                existing.Model = car.Model;
                existing.Year = car.Year;
                _db.SaveChanges();
            }
        }




    }
}
