namespace ScheduleManagement;

public class GeneralSchedule : ScheduleItem
{
    private string _category;
    private string _place;
    private string _memo;

    public GeneralSchedule(int id, string title, string description, string startDate, string endDate, string startTime, string endTime, string priority, string createAt, string updatedAt, string isCompleted, string category, string place, string memo) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _category = category;
        _place = place;
        _memo = memo;
    }
    
}