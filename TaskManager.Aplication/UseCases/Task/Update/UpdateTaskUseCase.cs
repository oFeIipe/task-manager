using TaskManager.Communication.Exceptions;
using TaskManager.Communication.Model;
using TaskManager.Communication.Request;

namespace TaskManager.Application.UseCases.Task.Update;
public class UpdateTaskUseCase
{
    public void Execute(Guid id, RequestUpdateTaskJson request, List<TaskModel> tasks)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            throw new NotFoundException($"Tarefa com id {id} não encontrada");   
        }

        task.Name = request.Name;
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow.AddHours(-3);
    }
}
