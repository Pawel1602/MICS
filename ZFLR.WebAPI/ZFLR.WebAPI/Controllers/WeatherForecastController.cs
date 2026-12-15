using Microsoft.AspNetCore.Mvc;
using ZFLR.BE.Workflows;
using ZFLR.BLL;

namespace ZFLR.WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWorkflowService workflowService;

        public WeatherForecastController(IWorkflowService workflowService)
        {
            this.workflowService = workflowService;
        }

        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        /// <summary>
        /// https://localhost:7032 
        /// /WeatherForecast/GetWorkflow?workflowPKID=1
        /// </summary>
        /// <param name="workflowPKID"></param>
        /// <returns></returns>
        [HttpGet("GetWorkflow")]
        public ActionResult<BeWorkflowBaseType> GetWorkflow(int workflowPKID)
        {
            BeWorkflowBaseType workflow = workflowService.GetWorkflow(workflowPKID);

            //what exactly should be returned here?
            //check it in PLR Web API how to handle this case
            return Ok(workflow);
        }
    }
}
