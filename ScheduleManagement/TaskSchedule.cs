namespace ScheduleManagement;

public class TaskSchedule : ScheduleItem
{
    private DateTime _deadline;
    private int _progress;
    private string _taskStatus;
    private string _assignedTo;

    public TaskSchedule(int id, string title, string description, string startDate, string endDate, string startTime, string endTime, string priority, string createAt, string updatedAt, string isCompleted, DateTime deadline, int progress, string taskStatus, string assignedTo) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        this._deadline = deadline;
        this._progress = progress;
        this._taskStatus = taskStatus;
        this._assignedTo = assignedTo;
    }
}