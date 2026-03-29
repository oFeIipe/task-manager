using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Task.Create;
using TaskManager.Application.UseCases.Task.Delete;
using TaskManager.Application.UseCases.Task.GetAll;
using TaskManager.Application.UseCases.Task.GetById;
using TaskManager.Application.UseCases.Task.Update;
using TaskManager.Communication.Exceptions;
using TaskManager.Communication.Model;
using TaskManager.Communication.Request;
using TaskManager.Communication.Response;

namespace TaskManager.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TaskController : ControllerBase
{
    private readonly List<TaskModel> _tasks;


    public TaskController(List<TaskModel> tasks)
    {
        _tasks = tasks;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseCreatedTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult CreateTask([FromBody] RequestCreateTaskJson request)
    {
        try
        {
            if (request.DueDate < DateTime.Now)
            {
                return BadRequest(new ResponseErrorsJson { Errors = new List<string> { "A Data de vencimento não pode ser menor que hoje" } });
            }
            var response = new CreateTaskUseCase().Execute(request, _tasks);

            return Created(string.Empty, response);
        }
        catch (Exception ex)
        {
            return BadRequest(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<TaskModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status500InternalServerError)]
    public IActionResult GetTasks()
    {
        try
        {
            if (_tasks.Count == 0)
                return NoContent();

            var response = new GetAllTasksUseCase().Execute(_tasks);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseErrorsJson(ex.Message));
        }
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskModel), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status500InternalServerError)]
    public IActionResult GetTaskById([FromRoute] Guid id)
    {
        try
        {
            var response = new GetTaskByIdUseCase().Execute(id, _tasks);
            return Ok(response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
        catch (Exception ex)
        {
            return BadRequest(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult UpdateTask([FromRoute] Guid id, [FromBody] RequestUpdateTaskJson request)
    {
        try
        {
            if (request.DueDate < DateTime.Now)
            {
                return BadRequest(new ResponseErrorsJson { Errors = new List<string> { "A Data de vencimento não pode ser menor que hoje" } });
            }
            new UpdateTaskUseCase().Execute(id, request, _tasks);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
        catch (Exception ex)
        {
            return BadRequest(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult DeleteTask([FromRoute] Guid id)
    {
        try
        {
            new DeleteTaskUseCase().Execute(id, _tasks);
            return NoContent();
        }
        catch(NotFoundException ex)
        {
            return NotFound(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
        catch (Exception ex)
        {
            return BadRequest(new ResponseErrorsJson { Errors = new List<string> { ex.Message } });
        }
    }
}