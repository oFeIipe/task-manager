using TaskManager.Communication.Model;

namespace TaskManager.Application.UseCases.Task.GetAll;
public class GetAllTasksUseCase
{
    public List<TaskModel> Execute(List<TaskModel> tasks)
    {
        return tasks;
    }
}
