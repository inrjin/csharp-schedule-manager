namespace ScheduleManagement_GenericCollection;

public class MeetingSchedule : ScheduleItem
{
    private string _location;
    private List<int> _participants;
    private string _agenda;
    private int _host;


    public MeetingSchedule(int id, int userId, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, bool isCompleted, string location, List<int> participants, string agenda, int host) : base(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _location = location;
        _participants = participants;
        _agenda = agenda;
        _host = host;
    }

    public string Location
    {
        get { return _location; }
        set { _location = value; }
    }

    public List<int> Participants
    {
        get { return _participants; }
        set { _participants = value; }
    }

    public string Agenda
    {
        get { return _agenda; }
        set { _agenda = value; }
    }

    public int Host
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
        Console.WriteLine("======Participants=====");
        Console.WriteLine(string.Join(", ", Participants));
        Console.WriteLine("====Agenda=====");
        Console.WriteLine(Agenda);
        Console.WriteLine("======Host=====");
        Console.WriteLine(Host);
    }
}