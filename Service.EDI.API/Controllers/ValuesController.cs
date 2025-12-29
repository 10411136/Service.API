using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.EDI.API.Dao;
using Service.EDI.API.Services;

namespace Service.EDI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        ApiDao apiDao = new ApiDao();
        DBService dbService = new DBService("DefaultConnection");

        private readonly ILogger<ValuesController> _logger;

        public ValuesController(ILogger<ValuesController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetValues")]
        public Customer Get(string key_no)
        {
            return dbService.GetApiCustomer(key_no);

            /*
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
            */
        }
    }
}
