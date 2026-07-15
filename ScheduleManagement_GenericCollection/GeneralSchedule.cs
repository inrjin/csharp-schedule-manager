namespace ScheduleManagement_GenericCollection;

public class GeneralSchedule : ScheduleItem
{
    private string _category;
    private string _place;
    private string _memo;

    public GeneralSchedule(int id, int userId, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, bool isCompleted, string category, string place, string memo) : base(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, isCompleted)
    {
        _category = category;
        _place = place;
        _memo = memo;
    }

    public string Category
    {
        get { return _category; }
        set { _category = value; }
    }
    public string Place
    {
        get { return _place; }
        set { _place = value; }
    }
    public string Memo
    {
        get { return _memo; }
        set { _memo = value; }
    }

    public override string GetScheduleType()
    {
        return "일반 일정";
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("=====Category=====");
        Console.WriteLine(Category);
        Console.WriteLine("======Place=====");
        Console.WriteLine(Place);
        Console.WriteLine("======Memo=====");
        Console.WriteLine(Memo);
    }
}