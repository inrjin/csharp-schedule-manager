namespace ScheduleManagement_GenericCollection;

public class MeetingSchedule : ScheduleItem
{
    private string _location;
    private string _participant;
    private string _agenda;
    private string _host;


    public MeetingSchedule(int id, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, bool isCompleted, string location, string participant, string agenda, string host) : base(id, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _location = location;
        _participant = participant;
        _agenda = agenda;
        _host = host;
    }

    public string Location
    {
        get { return _location; }
        set { _location = value; }
    }
    
    public string Participant
    {
        get { return _participant; }
        set { _participant = value; }
    }
    
    public string Agenda
    {
        get { return _agenda; }
        set { _agenda = value; }
    }
    
    public string Host
    {
        get { return _host; }
        set { _host = value; }
    }

    public override string GetScheduleType()
    {
        return "회의 일정";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("=====Location=====");
        Console.WriteLine(Location);
        Console.WriteLine("======Participant=====");
        Console.WriteLine(Participant);
        Console.WriteLine("====Agenda=====");
        Console.WriteLine(Agenda);
        Console.WriteLine("======Host=====");
        Console.WriteLine(Host);
    }
}