namespace Tasks;

public class TaskService
{
  private int _taskCount = 0;
  public TaskService() { }

  public TaskItem CreateTask(string taskTitle)
  {
    ArgumentException.ThrowIfNullOrEmpty(taskTitle);

    _taskCount++;

    return new TaskItem(taskTitle);
  }

  public int TaskCount()
  {
    return _taskCount;
  }

  internal IEnumerable<TaskItem> GetTasks()
  {
    return Enumerable.Empty<TaskItem>();
  }
}
