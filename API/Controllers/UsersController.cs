using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UserManagement.Application.Common.Pagination;
using UserManagement.Application.Features.Users.Commands.CreateUser;
using UserManagement.Application.Features.Users.Commands.DeleteUser;
using UserManagement.Application.Features.Users.Commands.UpdateUser;
using UserManagement.Application.Features.Users.Queries.GetUserById;
using UserManagement.Application.Features.Users.Queries.GetUsers;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/<UserController>
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] PaginationParams pagination)
        {
            var query = new GetUsers.Query(pagination);
            var users = await _mediator.Send(query);
            return Ok(users);
        }

        // GET api/<UserController>/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetUserById.Query(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // POST api/<UserController>
        [HttpPost]
        public async Task<IActionResult> Create(CreateUser.Command request)
        {
            var result = await _mediator.Send(request);
            return CreatedAtAction(
                nameof(GetById), new { id = result.Id }, result);
        }

        // PUT api/<UserController>/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, UpdateUser.Command request)
        {
            var command = request with { Id = id };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var query = new DeleteUser.Command(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
