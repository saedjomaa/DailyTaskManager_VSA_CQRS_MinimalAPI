namespace DailyTaskManager.Web.Domain;

/// <summary>The column a task sits in on the Kanban board.</summary>
public enum TaskItemStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}
