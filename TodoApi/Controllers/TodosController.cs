using Microsoft.AspNetCore.Mvc;
using ToDoLibrary.Models;


namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        // GET: api/Todos
        [HttpGet]
        public ActionResult<IEnumerable<TodoModel>> Get()
        {
            throw new NotImplementedException();
        }

        // GET api/Todos/5
        [HttpGet("{id}")]
        public ActionResult<TodoModel> Get(int id)
        {
            throw new NotImplementedException();
        }

        // POST api/Todos
        [HttpPost]
        public IActionResult Post([FromBody] TodoModel value)
        {
            throw new NotImplementedException();
        }

        // PUT api/Todos/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] TodoModel value)
        {
            throw new NotImplementedException();
        }

        // PUT api/Todos/{id}/complete
        [HttpPut("{id}/complete")]
        public IActionResult Complete(int id)
        {
            throw new NotImplementedException();
        }

        // DELETE api/Todos/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}

// ACTIONRESULT<T> vs IACTIONRESULT
//
// IActionResult:
// - An interface representing an HTTP response from a controller.
// - Can return different response types: Ok(), NotFound(), BadRequest(), etc.
// - Does NOT support a generic type.
//
// ActionResult<T>:
// - A generic return type that can return either:
//   1. A specific data type (e.g., TodoModel or IEnumerable<TodoModel>).
//   2. An HTTP response (e.g., NotFound(), BadRequest(), Ok()).
// - Provides better type information for API responses and OpenAPI documentation.
//
// Examples:
//
// public IActionResult GetTodos()
// public ActionResult<IEnumerable<TodoModel>> GetTodos()
// We CANNOT write IActionResult<T> because IActionResult is not generic.

// =============================================================
// COMMON .NET INTERFACES & GENERIC TYPES
//
// IEnumerable<T>:
// - Represents a collection that can be iterated (foreach).
// - Example: IEnumerable<TodoModel> returns a collection of TodoModel.
//
// IQueryable<T>:
// - Represents a query that can be executed against a data source.
// - Commonly used with EF Core to build database queries.
//
// ILogger<T>:
// - Provides logging functionality for a class.
// - T identifies the class generating the logs.
// - Example: ILogger<TodoController> _logger;
//
// IActionResult:
// - Represents an HTTP response.
// - Can return Ok(), NotFound(), BadRequest(), etc.
//
// ActionResult<T>:
// - Can return either a specific data type or an HTTP response.
// - Example: ActionResult<IEnumerable<TodoModel>>.
//
// Task<T>:
// - Represents an asynchronous operation that eventually returns T.
// - Example: Task<IEnumerable<TodoModel>>.
//
// CancellationToken:
// - Allows an ongoing asynchronous operation to be cancelled.
// - Commonly used in API endpoints and database operations.
//
// NOTE:
// - T is a generic type parameter (a placeholder for an actual type).
// - I usually indicates an interface by naming convention.
// - You don't need to memorize everything; understand their purpose
//   and learn them through practical usage.