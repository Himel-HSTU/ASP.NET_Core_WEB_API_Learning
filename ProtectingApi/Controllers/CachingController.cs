using Microsoft.AspNetCore.Mvc;

// Caching is a technique used to store frequently accessed data in a temporary storage area, called a cache, to improve application performance and reduce the load on the underlying data source. In web applications, caching can be implemented at various levels, including client-side caching, server-side caching, and distributed caching.

// Like If our same api endpoint is called multiple times with the same parameters, caching can help reduce the response time and improve the overall performance of the application. In this way , caching can help improve the scalability and responsiveness of web applications, especially in scenarios where the same data is requested frequently.

// Though Caching comes with its own challenges, one of which is like the cache is not updated with the current data, which can lead to stale or outdated information being served to users until the cache is refreshed.

namespace ProtectingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CachingController : ControllerBase
{
    // GET: api/<CachingController>
    [HttpGet]
    [ResponseCache(Duration = 10, Location = ResponseCacheLocation.Any, NoStore = false)]
    public IEnumerable<string> Get()
    {
        return new string[] { Random.Shared.Next(1,101).ToString() };
    }

    // GET api/<CachingController>/5
    [HttpGet("{id}")] // Cache per ID, means if the same ID is requested multiple times, the cached response will be returned for that specific ID, improving performance and reducing load on the server.
    [ResponseCache(Duration =20,Location = ResponseCacheLocation.Any,NoStore =false)]
    public string Get(int id)
    {
        return $"Random Number : {Random.Shared.Next(1, 101)} for ID: {id}";
    }

    //// POST api/<CachingController>
    //[HttpPost]
    //public void Post([FromBody] string value)
    //{
    //}

    //// PUT api/<CachingController>/5
    //[HttpPut("{id}")]
    //public void Put(int id, [FromBody] string value)
    //{
    //}

    //// DELETE api/<CachingController>/5
    //[HttpDelete("{id}")]
    //public void Delete(int id)
    //{
    //}
}
