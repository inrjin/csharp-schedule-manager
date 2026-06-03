namespace ScheduleManagement;

public class MeetingSchedule : ScheduleItem
{
    private string _location;
    private string _participant;
    private string _agenda;
    private string _host;


    public MeetingSchedule(int id, string title, string description, string startDate, string endDate, string startTime, string endTime, string priority, string createAt, string updatedAt, string isCompleted, string location, string participant, string agenda, string host) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        this._location = location;
        this._participant = participant;
        this._agenda = agenda;
        this._host = host;
    }
}