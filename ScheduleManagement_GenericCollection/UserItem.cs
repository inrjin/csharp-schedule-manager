namespace ScheduleManagement_GenericCollection;

public class UserItem
{
    private int _id;
    private string _name;
    private string _email;
    private string _createAt;
    private string _updateAt;

    public UserItem(int id, string name, string email, string createAt, string updateAt)
    {
        _id = id;
        _name = name;
        _email = email;
        _createAt = createAt;
        _updateAt = updateAt;
    }

    public int Id
    {
        get => _id;
        set => _id = value;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("이름은 비어 있을 수 없습니다.");
            }
            _name = value;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("이메일은 비어 있을 수 없습니다.");
            }
            _email = value;
        }
    }

    public string CreateAt
    {
        get => _createAt;
        set => _createAt = value;
    }

    public string UpdateAt
    {
        get => _updateAt;
        set => _updateAt = value;
    }

    public virtual void DisplayUserInfo()
    {
        Console.WriteLine("=====유저 ID=====");
        Console.WriteLine(_id);
        Console.WriteLine("=====유저 이름=====");
        Console.WriteLine(_name);
        Console.WriteLine("=====유저 이메일=====");
        Console.WriteLine(_email);
        Console.WriteLine("=====생성일=====");
        Console.WriteLine(_createAt);
        Console.WriteLine("=====수정일=====");
        Console.WriteLine(_updateAt);
    }

}