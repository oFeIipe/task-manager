using TaskManager.Communication.Exceptions;
using TaskManager.Communication.Model;

namespace TaskManager.Application.UseCases.Task.GetById;
public class GetTaskByIdUseCase
{
    public TaskModel? Execute(Guid id, List<TaskModel> tasks)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if(task == null)
        {
            throw new NotFoundException($"Task de id {id} não encontrada");
        }

        return task;
    }   
}
