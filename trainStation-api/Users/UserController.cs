using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using trainStation_api.Data;
using trainStation_api.Tickets.Dtos;
using trainStation_api.Tickets.Exceptions;
using trainStation_api.Users.Dtos;
using trainStation_api.Users.Exceptions;
using trainStation_api.Users.Service;

namespace trainStation_api.Users
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IQueryServiceUser _query;
        private readonly ICommandServiceUser _command;

        public UserController(IQueryServiceUser query, ICommandServiceUser command)
        {
            _query = query;
            _command = command;
        }

        // ===== Users CRUD =====

        [HttpGet("allUser")]
        public async Task<ActionResult<GetAllUsersDto>> GetAllAsync()
        {
            var result = await _query.GetAllAsync();
            return Ok(result);
        }

        [HttpPost("userCreate")]
        public async Task<ActionResult<UserResponse>> CreateAsync([FromBody] UserRequest userRequest)
        {
            try
            {
                var response = await _command.CreateAsync(userRequest);
                return Ok(response);
            }
            catch (UserAlreadyExistException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("userUpdate")]
        public async Task<ActionResult<UserResponse>> UpdateUser([FromQuery] int id, [FromBody] UserUpdateRequest userUpdateRequest)
        {
            try
            {
                var response = await _command.UpdateUser(id, userUpdateRequest);
                return Ok(response);
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("userDelete")]
        public async Task<ActionResult<UserResponse>> DeleteUser([FromQuery] int id)
        {
            try
            {
                var response = await _command.DeleteUser(id);
                return Ok(response);
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("ticketCreate")]
        public async Task<ActionResult<TicketResponse>> CreateTicket([FromQuery] int userId, [FromBody] TicketCreateRequest request)
        {
            try
            {
                var resp = await _command.CreateTicket(userId, request);
                return Ok(resp);
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("ticketUpdate")]
        public async Task<ActionResult<TicketResponse>> UpdateTicket([FromQuery] int id, [FromBody] TicketUpdateRequest request)
        {
            try
            {
                var resp = await _command.UpdateTicket(id, request);
                return Ok(resp);
            }
            catch (TicketNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("ticketDelete")]
        public async Task<ActionResult<TicketResponse>> DeleteTicket([FromQuery] int id)
        {
            try
            {
                var resp = await _command.DeleteTicket(id);
                return Ok(resp);
            }
            catch (TicketNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


        // ===== Admin Endpoints =====

        [HttpGet("getDisabledUsers")]
        public async Task<ActionResult<List<UserResponse>>> GetAllDisabled()
        {
            var result = await _query.GetAllDisabledUsers();
            return Ok(result);
        }

        [HttpPut("disableUser")]
        public async Task<ActionResult<UserResponse>> DisableUser([FromQuery] int id)
        {
            try
            {
                var result = await _command.DisableUser(id);
                return Ok(result);
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("enableUser")]
        public async Task<ActionResult<UserResponse>> EnableUser([FromQuery] int id)
        {
            try
            {
                var result = await _command.EnableUser(id);
                return Ok(result);
            }
            catch (UserNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
