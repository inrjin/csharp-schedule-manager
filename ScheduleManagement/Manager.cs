namespace ScheduleManagement;

public class Manager
{
    ScheduleItem[] _schedule = new ScheduleItem[100];
    private int count = 0;

    void AddSchedule(ScheduleItem schedule)
    {
        if (count == _schedule.Length)
        {
            throw new Exception("배열 초과");
        }
        _schedule[count] = schedule;
        count++;
    }
    
    void deleteSchedule(ScheduleItem schedule)
    {
        if (_schedule.Length == 0)
        {
            throw new Exception("지울 값이 없음");
        }
        _schedule[count] = schedule;
    }
    
}