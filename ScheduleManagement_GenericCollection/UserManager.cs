namespace ScheduleManagement_GenericCollection;

public class UserManager
{
    private List<UserItem> _user = new List<UserItem>();
    private int _nextUserId = 1;

    private int FindIndexById(int id)
    {
        for (int i = 0; i < _user.Count; i++)
        {
            if (_user[i].Id == id)
                return i;
        }
        return -1;
    }

    public UserItem FindUserById(int id)
    {
        for (int i = 0; i < _user.Count; i++)
        {
            if (_user[i].Id == id)
                return _user[i];
        }
        return null;
    }

    public int GetUserCount()
    {
        return _user.Count;
    }

    private bool IsValidEmail(string email)
    {
        return email.Contains("@") && email.Contains(".");
    }

    private bool IsDuplicateEmail(string email)
    {
        for (int i = 0; i < _user.Count; i++)
        {
            if (_user[i].Email == email)
                return true;
        }
        return false;
    }

    public void AddUser()
    {
        Console.WriteLine("사용자 가입을 위해 아래의 정보들을 요구합니다.");
        Console.Write("이름 > ");
        string name = Console.ReadLine();

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("이름은 비어 있을 수 없습니다.");
            return;
        }
        Console.Write("이메일 > ");
        string email = Console.ReadLine();
        if (string.IsNullOrEmpty(email))
        {
            Console.WriteLine("이메일은 비어있을 수 없습니다.");
            return;
        }

        if (!IsValidEmail(email))
        {
            Console.WriteLine("이메일 형식이 올바르지 않습니다.");
            return;
        }

        if (IsDuplicateEmail(email))
        {
            Console.WriteLine("이미 등록된 이메일입니다.");
            return;
        }

        string createAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string updateAt = createAt;

        UserItem user = new UserItem(_nextUserId, name, email, createAt, updateAt);
        _user.Add(user);
        _nextUserId++;

        Console.WriteLine("사용자가 등록되었습니다.");
    }

    public void DisplayAllUsers()
    {
        if (_user.Count == 0)
        {
            Console.WriteLine("등록된 유저가 없습니다.");
            return;
        }

        for (int i = 0; i < _user.Count; i++)
        {
            Console.WriteLine((i + 1) + "번째 유저 > ");
            _user[i].DisplayUserInfo();
        }
    }

    public void DisplayUserById()
    {
        if (_user.Count == 0)
        {
            Console.WriteLine("등록된 유저가 없습니다.");
            return;
        }

        Console.Write("조회할 유저 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("해당 ID 유저를 찾을 수 없습니다.");
            return;
        }

        _user[index].DisplayUserInfo();
    }

    public void UpdateUser()
    {
        if (_user.Count == 0)
        {
            Console.WriteLine("등록된 유저가 없습니다.");
            return;
        }

        Console.Write("수정할 유저 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("해당 ID 유저를 찾을 수 없습니다.");
            return;
        }

        try
        {
            Console.Write("새 이름 > ");
            string name = Console.ReadLine();

            Console.Write("새 이메일 > ");
            string email = Console.ReadLine();

            if (!IsValidEmail(email))
            {
                Console.WriteLine("이메일 형식이 올바르지 않습니다.");
                return;
            }

            if (email != _user[index].Email && IsDuplicateEmail(email))
            {
                Console.WriteLine("이미 등록된 이메일입니다.");
                return;
            }

            _user[index].Name = name;
            _user[index].Email = email;
            _user[index].UpdateAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            Console.WriteLine("사용자 정보가 수정되었습니다.");
        }
        catch (Exception err)
        {
            Console.WriteLine("수정 중 오류 발생: " + err.Message);
        }
    }

    public void DeleteUser(Manager manager)
    {
        if (_user.Count == 0)
        {
            Console.WriteLine("등록된 유저가 없습니다.");
            return;
        }

        Console.Write("삭제할 유저 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("해당 ID 유저를 찾을 수 없습니다.");
            return;
        }

        if (manager.HasScheduleForUser(id))
        {
            Console.WriteLine("해당 사용자가 소유한 일정이 있어 삭제할 수 없습니다. 일정을 먼저 모두 삭제하세요.");
            return;
        }

        if (manager.IsUserInMeeting(id))
        {
            Console.WriteLine("해당 사용자는 회의 일정의 주최자 또는 참여자로 등록되어 있어 삭제할 수 없습니다.");
            return;
        }

        _user.RemoveAt(index);
        Console.WriteLine("해당 ID 유저를 삭제했습니다.");
    }
    
    
}
