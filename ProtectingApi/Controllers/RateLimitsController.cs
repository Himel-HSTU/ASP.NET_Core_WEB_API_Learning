using Microsoft.AspNetCore.Mvc;


namespace ProtectingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RateLimitsController : ControllerBase
    {
        // GET: api/<RateLimitsController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "Rate Limit Working", "Check by Yourself" };
        }

        //// GET api/<RateLimitsController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<RateLimitsController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<RateLimitsController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<RateLimitsController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
