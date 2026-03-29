using TaskManager.Communication.Model;
using TaskManager.Communication.Request;
using TaskManager.Communication.Response;

namespace TaskManager.Application.UseCases.Task.Create;
public class CreateTaskUseCase
{
    public ResponseCreatedTaskJson Execute(RequestCreateTaskJson request, List<TaskModel> tasks)
    {

        var id = Guid.NewGuid();

        var task = new TaskModel
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow.AddHours(-3),
            UpdatedAt = DateTime.UtcNow.AddHours(-3),
        };

        tasks.Add(task);

        var response = new ResponseCreatedTaskJson
        {
            Id = id,
            Name = request.Name
        };

        return response;
    }
}
