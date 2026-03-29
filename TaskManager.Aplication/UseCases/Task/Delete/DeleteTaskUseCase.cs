using TaskManager.Communication.Exceptions;
using TaskManager.Communication.Model;

namespace TaskManager.Application.UseCases.Task.Delete;
public class DeleteTaskUseCase
{
    public void Execute(Guid id, List<TaskModel> tasks)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            throw new NotFoundException($"Tarefa com id {id} não encontrada");
        }
        tasks.Remove(task);

    }
}
