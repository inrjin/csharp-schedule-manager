namespace ScheduleManagement;

public class ReminderSchedule : ScheduleItem
{
    private string _reminderTime;
    private string _reminderMessage;
    private string _notificationType;
    private string _isReminderSent;

    public ReminderSchedule(int id, string title, string description, string startDate, string endDate, string startTime, string endTime, string priority, string createAt, string updatedAt, string isCompleted, string reminderTime, string reminderMessage, string notificationType, string isReminderSent) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _reminderTime = reminderTime;
        _reminderMessage = reminderMessage;
        _notificationType = notificationType;
        _isReminderSent = isReminderSent;
    }
}