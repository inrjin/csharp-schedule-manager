namespace ScheduleManagement;

public class Manager
{
    ScheduleItem[] _schedule = new ScheduleItem[100];
    private int _count = 0;

    public void AddSchedule()
    {
        if (_count >= _schedule.Length)
        {
            throw new Exception("스케줄 저장 공간이 가득 찼습니다.");
            return;
        }

        int id = _count;

        Console.Write("제목 > ");
        string title = Console.ReadLine();

        Console.Write("설명 > ");
        string description = Console.ReadLine();

        Console.Write("시작 날짜 > ");
        DateOnly startDate = DateOnly.Parse(Console.ReadLine());

        Console.Write("종료 날짜 > ");
        DateOnly endDate = DateOnly.Parse(Console.ReadLine());

        Console.Write("시작 시간 > ");
        TimeOnly startTime = TimeOnly.Parse(Console.ReadLine());

        Console.Write("종료 시간 > ");
        TimeOnly endTime = TimeOnly.Parse(Console.ReadLine());

        Console.Write("우선순위 (Low/Medium/High) > ");
        string priority = Console.ReadLine();
    }

    public void displayAllSchedule()
    {
        if (_count > 0)
        {
            Console.WriteLine("등록된 일정이 없습니다");
            return;
        }

        for (int i = 0; i < _count; i++)
        {
            Console.WriteLine(i++ + "번째 일정");
            _schedule[i].DisplayInfo();
        }
    }

    public void displayScheduleById()
    {
        if (_count > 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        Console.WriteLine("출력 할 일정의 ID를 입력하세요 >");
        int number = Console.Read();
        for (int i = 0; i < _count; i++)
        {
            if (i == number)
            {
                Console.WriteLine(i + "번 일정입니다.");
                _schedule[i].DisplayInfo();
            }
        }
    }

    public void DeleteSchedule()
    {
        if (_count == 0)
        {
            Console.WriteLine("등록된 스케줄이 없습니다.");
            return;
        }

        Console.Write("삭제할 스케줄 id > ");
        string input = Console.ReadLine();

        int id;
        bool isNumber = int.TryParse(input, out id);

        if (isNumber == false)
        {
            Console.WriteLine("id는 숫자로 입력해야 합니다.");
            return;
        }

        int index = -1;
        for (int i = 0; i < _count; i++)
        {
            if (_schedule[i].Id == id)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine($"id {id} 스케줄을 찾을 수 없습니다.");
            return;
        }

        for (int i = index; i < _count - 1; i++)
            _schedule[i] = _schedule[i + 1];

        _schedule[_count - 1] = null;
        _count--;

        Console.WriteLine($"id {id} 스케줄을 삭제했습니다.");
    }


    // public void SearchByTitle(string title)
    // {
    //     bool found = false;
    //     for (int i = 0; i < _count; i++)
    //     {
    //         if (_schedule[i].Title == title)
    //         {
    //             _schedule[i].DisplayInfo();
    //             found = true;
    //         }
    //     }
    //     if (!found)
    //         Console.WriteLine($"'{title}' 제목의 스케줄이 없습니다.");
    // }
    //
}