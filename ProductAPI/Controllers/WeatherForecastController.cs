using Microsoft.AspNetCore.Mvc;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly Test test;

        public WeatherForecastController(Test test)
        {
            this.test = test;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IActionResult> Get()
        {

            await this.test.SendTestCommand();

            return Ok();
        }
    }
}
