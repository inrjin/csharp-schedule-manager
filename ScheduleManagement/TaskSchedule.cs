namespace ScheduleManagement_GenericCollection;

public class TaskSchedule : ScheduleItem
{
    private DateOnly _deadline;
    private int _progress;
    private string _taskStatus;
    private string _assignedTo;
    

    public TaskSchedule(int id, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, bool isCompleted, DateOnly deadline, int progress, string taskStatus, string assignedTo) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _deadline = deadline;
        _progress = progress;
        _taskStatus = taskStatus;
        _assignedTo = assignedTo;
    }
    public DateOnly Deadline
    {
        get { return _deadline; }
        set { _deadline = value; }
    }
    
    public int Progress
    {
        get { return _progress; }
        set
        {
            if (value >= 0 && value <= 100)
            {
                _progress = value;
            } 
            else
            {
                throw new ArgumentException("프로그래스는 무조건 0 이상 100 이하 정수여야 합니다.");
            }
        }
    }
    
    public string TaskStatus
    {
        get { return _taskStatus; }
        set
        {
            if (value != "TODO" && value != "IN_PROGRESS" && value != "DONE")
            {
                throw new ArgumentException("허용되지 않는 단어입니다. TODO, IN_PROGRESS, DONE만 입력하세요.");
            }
            _taskStatus = value;
        } 
    }
    public string AssignedTo
    {
        get { return _assignedTo; }
        set { _assignedTo = value; }
    }

    public override string GetScheduleType()
    {
        return "할 일 일정";
    }
    
    public override void MarkAsCompleted()
    {
        base.MarkAsCompleted();
        Progress = 100;
        TaskStatus = "DONE";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("=====deadline=====");
        Console.WriteLine(Deadline);
        Console.WriteLine("=====progress======");
        Console.WriteLine(Progress);
        Console.WriteLine("======taskStatus=====");
        Console.WriteLine(TaskStatus);
        Console.WriteLine("======assignedTo=====");
        Console.WriteLine(AssignedTo);
    }
    
}