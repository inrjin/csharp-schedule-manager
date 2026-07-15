namespace ScheduleManagement_GenericCollection;

public class ReminderSchedule : ScheduleItem
{
    private string _reminderTime;
    private string _reminderMessage;
    private string _notificationType;
    private bool _isReminderSent;

    public ReminderSchedule(int id, int userId, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, bool isCompleted, string reminderTime, string reminderMessage, string notificationType, bool isReminderSent) : base(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _reminderTime = reminderTime;
        _reminderMessage = reminderMessage;
        _notificationType = notificationType;
        _isReminderSent = isReminderSent;
    }

    public string ReminderTime
    {
        get { return _reminderTime; }
        set { _reminderTime = value; }
    }

    public string ReminderMessage
    {
        get { return _reminderMessage; }
        set { _reminderMessage = value; }
    }

    public string NotificationType
    {
        get { return _notificationType; }
        set
        {
            if (value != "POPUP" && value != "SOUND" && value != "MESSAGE")
            {
                throw new ArgumentException("허용되지 않는 단어입니다. POPUP, SOUND, MESSAGE만 입력하세요.");
            }
            _notificationType = value;
        }
    }
    public bool IsReminderSent
    {
        get { return _isReminderSent; }
        set { _isReminderSent = value; }
    }

    public override string GetScheduleType()
    {
        return "알림 일정";
    }

    public override void NotifyUser()
    {
        Console.WriteLine(ReminderMessage);
        IsReminderSent = true;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("=====reminderTime=====");
        Console.WriteLine(ReminderTime);
        Console.WriteLine("=====reminderMessage=====");
        Console.WriteLine(ReminderMessage);
        Console.WriteLine("=====notificationType=====");
        Console.WriteLine(NotificationType);
        Console.WriteLine("======isReminderSent=====");
        Console.WriteLine(IsReminderSent);
    }
}
