namespace ScheduleManagement_GenericCollection;

public class Manager
{
    private List<ScheduleItem> _schedule = new List<ScheduleItem>();
    private int _nextId = 1;
    private UserManager _userManager;

    public Manager(UserManager userManager)
    {
        _userManager = userManager;
    }

    private DateOnly ReadDate(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (DateOnly.TryParse(Console.ReadLine(), out DateOnly value))
                return value;
            Console.WriteLine("날짜 형식이 올바르지 않습니다. (YYYY-MM-DD)");
        }
    }

    private TimeOnly ReadTime(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (TimeOnly.TryParse(Console.ReadLine(), out TimeOnly value))
                return value;
            Console.WriteLine("시간 형식이 올바르지 않습니다. (HH:mm)");
        }
    }

    private string ReadPriority(string label)
    {
        while (true)
        {
            Console.Write(label);
            string value = Console.ReadLine();
            if (value == "LOW" || value == "MEDIUM" || value == "HIGH")
                return value;
            Console.WriteLine("LOW, MEDIUM, HIGH 중 하나를 입력하세요.");
        }
    }

    private int ReadProgress(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0 && value <= 100)
                return value;
            Console.WriteLine("진행률은 0 이상 100 이하의 정수여야 합니다.");
        }
    }

    private string ReadTaskStatus(string label)
    {
        while (true)
        {
            Console.Write(label);
            string value = Console.ReadLine();
            if (value == "TODO" || value == "IN_PROGRESS" || value == "DONE")
                return value;
            Console.WriteLine("TODO, IN_PROGRESS, DONE 중 하나를 입력하세요.");
        }
    }

    private string ReadNotificationType(string label)
    {
        while (true)
        {
            Console.Write(label);
            string value = Console.ReadLine();
            if (value == "POPUP" || value == "SOUND" || value == "MESSAGE")
                return value;
            Console.WriteLine("POPUP, SOUND, MESSAGE 중 하나를 입력하세요.");
        }
    }

    private int FindIndexById(int id)
    {
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].Id == id)
                return i;
        }
        return -1;
    }

    //사용자가 소유한 일정이 있는지 확인
    public bool HasScheduleForUser(int userId)
    {
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId)
                return true;
        }
        return false;
    }

    //사용자가 회의 일정의 주최자나 참여자인지 확인
    public bool IsUserInMeeting(int userId)
    {
        for (int i = 0; i < _schedule.Count; i++)
        {
            MeetingSchedule meeting = _schedule[i] as MeetingSchedule;
            if (meeting != null)
            {
                if (meeting.Host == userId)
                    return true;
                if (meeting.Participants.Contains(userId))
                    return true;
            }
        }
        return false;
    }

    //해당 사용자의 기존 일정과 시간이 겹치는 일정을 찾기
    private ScheduleItem FindConflictSchedule(int userId, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime)
    {
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId)
            {
                if (_schedule[i].StartDate <= endDate && startDate <= _schedule[i].EndDate)
                {
                    if (_schedule[i].StartTime < endTime && startTime < _schedule[i].EndTime)
                        return _schedule[i];
                }
            }
        }
        return null;
    }

    public void AddSchedule()
    {
        if (_userManager.GetUserCount() == 0)
        {
            Console.WriteLine("등록된 사용자가 없습니다. 사용자를 먼저 등록하세요.");
            return;
        }

        Console.Write("사용자 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("사용자 ID는 숫자로 입력해야 합니다.");
            return;
        }

        if (_userManager.FindUserById(userId) == null)
        {
            Console.WriteLine("존재하지 않는 사용자에게 일정을 등록할 수 없습니다.");
            return;
        }

        Console.WriteLine("일정 종류를 선택하세요.");
        Console.WriteLine("1. 일반 일정");
        Console.WriteLine("2. 회의 일정");
        Console.WriteLine("3. 할 일 일정");
        Console.WriteLine("4. 알림 일정");
        Console.Write("선택 > ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("잘못된 일정 종류입니다.");
            return;
        }

        Console.Write("제목 > ");
        string title = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("제목은 비어 있을 수 없습니다.");
            return;
        }


        Console.Write("설명 > ");
        string description = Console.ReadLine();

        DateOnly startDate = ReadDate("시작 날짜 (YYYY-MM-DD) > ");
        DateOnly endDate = ReadDate("종료 날짜 (YYYY-MM-DD) > ");
        if (endDate < startDate)
        {
            Console.WriteLine("종료 날짜는 시작 날짜보다 빠를 수 없습니다.");
            return;
        }


        TimeOnly startTime = ReadTime("시작 시간 (HH:mm) > ");
        TimeOnly endTime = ReadTime("종료 시간 (HH:mm) > ");

        if (startDate == endDate && endTime < startTime)
        {
            Console.WriteLine("같은 날짜인 경우 종료 시간은 시작 시간보다 빠를 수 없습니다.");
            return;
        }




        Console.Write("우선순위 (Low/Medium/High) > ");
        string priority = Console.ReadLine();

        int id = _nextId;
        string createAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string updatedAt = createAt;

        ScheduleItem item = null;

        if (type == "1")
        {
            Console.Write("카테고리 > ");
            string category = Console.ReadLine();
            Console.Write("장소 > ");
            string place = Console.ReadLine();
            Console.Write("메모 > ");
            string memo = Console.ReadLine();
            item = new GeneralSchedule(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, false, category, place, memo);
        }
        else if (type == "2")
        {
            Console.Write("장소 > ");
            string location = Console.ReadLine();

            Console.Write("주최자 ID > ");
            if (!int.TryParse(Console.ReadLine(), out int host))
            {
                Console.WriteLine("주최자 ID는 숫자로 입력해야 합니다.");
                return;
            }
            if (_userManager.FindUserById(host) == null)
            {
                Console.WriteLine("존재하지 않는 사용자는 주최자로 등록할 수 없습니다.");
                return;
            }

            Console.Write("참여자 ID 목록 (쉼표로 구분) > ");
            string participantInput = Console.ReadLine();
            List<int> participants = new List<int>();
            string[] parts = participantInput.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i].Trim(), out int participantId))
                {
                    Console.WriteLine("참여자 ID는 숫자로 입력해야 합니다.");
                    return;
                }
                if (_userManager.FindUserById(participantId) == null)
                {
                    Console.WriteLine("존재하지 않는 사용자는 참여자로 등록할 수 없습니다.");
                    return;
                }
                participants.Add(participantId);
            }

            Console.Write("안건 > ");
            string agenda = Console.ReadLine();

            //주최자와 참여자의 기존 일정 충돌 확인
            List<int> checkUsers = new List<int>();
            checkUsers.Add(host);
            for (int i = 0; i < participants.Count; i++)
            {
                if (!checkUsers.Contains(participants[i]))
                    checkUsers.Add(participants[i]);
            }

            for (int i = 0; i < checkUsers.Count; i++)
            {
                ScheduleItem conflict = FindConflictSchedule(checkUsers[i], startDate, endDate, startTime, endTime);
                if (conflict != null)
                {
                    Console.WriteLine("사용자 ID " + checkUsers[i] + "의 기존 일정과 충돌합니다.");
                    conflict.DisplayInfo();
                    Console.WriteLine("일정 충돌로 회의 일정을 등록할 수 없습니다.");
                    return;
                }
            }

            item = new MeetingSchedule(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, false, location, participants, agenda, host);
        }
        else if (type == "3")
        {
            DateOnly deadline = ReadDate("마감일 (YYYY-MM-DD) > ");
            int progress = ReadProgress("진행률 (0~100) > ");
            string taskStatus = ReadTaskStatus("상태 (TODO/IN_PROGRESS/DONE) > ");
            Console.Write("담당자 > ");
            string assignedTo = Console.ReadLine();
            item = new TaskSchedule(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, false, deadline, progress, taskStatus, assignedTo);
        }
        else
        {
            Console.Write("알림 시간 (HH:mm) > ");
            string reminderTime = Console.ReadLine();
            Console.Write("알림 메시지 > ");
            string reminderMessage = Console.ReadLine();
            string notificationType = ReadNotificationType("알림 방식 (POPUP/SOUND/MESSAGE) > ");
            item = new ReminderSchedule(id, userId, title, description, startDate, endDate, startTime, endTime, priority, createAt, updatedAt, false, reminderTime, reminderMessage, notificationType, false);
        }


        _schedule.Add(item);
        _nextId++;

        Console.WriteLine("일정이 등록되었습니다.");

    }

    public void DisplayAllSchedules()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < _schedule.Count; i++)
        {
            Console.WriteLine("\n[" + (i + 1) + "번째 일정] 종류: " + _schedule[i].GetScheduleType());
            _schedule[i].DisplayInfo();
        }
    }

    //사용자별 일정 조회
    public void DisplaySchedulesByUserId()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        Console.Write("조회할 사용자 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("사용자 ID는 숫자로 입력해야 합니다.");
            return;
        }

        if (_userManager.FindUserById(userId) == null)
        {
            Console.WriteLine("존재하지 않는 사용자입니다.");
            return;
        }

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId)
            {
                Console.WriteLine("\n종류: " + _schedule[i].GetScheduleType());
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 사용자의 일정이 없습니다.");
    }

    public void DisplayScheduleById()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        Console.Write("조회할 일정 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("ID 일정을 찾을 수 없습니다.");
            return;
        }

        Console.WriteLine("종류: " + _schedule[index].GetScheduleType());
        _schedule[index].DisplayInfo();

        UserItem owner = _userManager.FindUserById(_schedule[index].UserId);
        if (owner != null)
        {
            Console.WriteLine("\n[소유 사용자 정보]");
            owner.DisplayUserInfo();
        }
    }

    public void UpdateSchedule()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        Console.Write("수정할 일정 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("ID 일정을 찾을 수 없습니다.");
            return;
        }

        ScheduleItem item = _schedule[index];

        try
        {
            Console.Write("새 제목 > ");
            item.Title = Console.ReadLine();

            Console.Write("새 설명 > ");
            item.Description = Console.ReadLine();

            item.Priority = ReadPriority("새 우선순위 (LOW/MEDIUM/HIGH) > ");

            Console.Write("새 사용자 ID > ");
            if (!int.TryParse(Console.ReadLine(), out int newUserId))
            {
                Console.WriteLine("사용자 ID는 숫자로 입력해야 합니다.");
                return;
            }
            if (_userManager.FindUserById(newUserId) == null)
            {
                Console.WriteLine("존재하지 않는 사용자로는 변경할 수 없습니다.");
                return;
            }
            item.UserId = newUserId;

            item.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            Console.WriteLine("일정이 수정되었습니다.");
        }
        catch (ArgumentException err)
        {
            Console.WriteLine("입력 값이 잘못됨:" + err.Message);
        }
        catch (Exception err)
        {
            Console.WriteLine("수정 중 오류 발생: " + err.Message);
        }
    }


    public void DeleteSchedule()
    {
        if (_schedule.Count == 0)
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

        int index = FindIndexById(id);

        if (index == -1)
        {
            Console.WriteLine("해당 id 스케줄을 찾을 수 없습니다.");
            return;
        }

        _schedule.RemoveAt(index);

        Console.WriteLine("해당 id 스케줄을 삭제했습니다.");
    }

    public void CompleteSchedule()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        Console.Write("완료 처리할 일정 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID는 숫자로 입력해야 합니다.");
            return;
        }

        int index = FindIndexById(id);
        if (index == -1)
        {
            Console.WriteLine("해당 ID 일정을 찾을 수 없습니다.");
            return;
        }

        _schedule[index].MarkAsCompleted();
        Console.WriteLine("완료 처리되었습니다.");
    }



    public void SearchByTitle()
    {
        Console.Write("검색할 제목 > ");
        string title = Console.ReadLine();

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].Title.Contains(title))
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 제목의 일정이 없습니다.");
    }



    public void SearchByDate()
    {
        DateOnly date = ReadDate("검색할 날짜 (YYYY-MM-DD) > ");

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].StartDate <= date && date <= _schedule[i].EndDate)
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 날짜의 일정이 없습니다.");
    }

    //중요도 검색
    public void SearchByPriority()
    {
        string priority = ReadPriority("검색할 우선순위 (LOW/MEDIUM/HIGH) > ");

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].Priority == priority)
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 우선순위의 일정이 없습니다.");
    }

    //사용자 ID를 입력받고 존재하는지 확인
    private int ReadUserIdForSearch()
    {
        Console.Write("사용자 ID > ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("사용자 ID는 숫자로 입력해야 합니다.");
            return -1;
        }

        if (_userManager.FindUserById(userId) == null)
        {
            Console.WriteLine("존재하지 않는 사용자입니다.");
            return -1;
        }

        return userId;
    }

    //사용자별 제목 검색
    public void SearchByUserAndTitle()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        Console.Write("검색할 제목 > ");
        string title = Console.ReadLine();

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId && _schedule[i].Title.Contains(title))
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 사용자의 일정 중 해당 제목의 일정이 없습니다.");
    }

    //사용자별 날짜 검색
    public void SearchByUserAndDate()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        DateOnly date = ReadDate("검색할 날짜 (YYYY-MM-DD) > ");

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId && _schedule[i].StartDate <= date && date <= _schedule[i].EndDate)
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 사용자의 일정 중 해당 날짜의 일정이 없습니다.");
    }

    //사용자별 중요도 검색
    public void SearchByUserAndPriority()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        string priority = ReadPriority("검색할 우선순위 (LOW/MEDIUM/HIGH) > ");

        bool found = false;
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId && _schedule[i].Priority == priority)
            {
                _schedule[i].DisplayInfo();
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("해당 사용자의 일정 중 해당 우선순위의 일정이 없습니다.");
    }

    //날짜순 정렬
    public void SortByDate()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < _schedule.Count - 1; i++)
        {
            for (int j = 0; j < _schedule.Count - 1 - i; j++)
            {
                if (_schedule[j].StartDate > _schedule[j + 1].StartDate)
                {
                    ScheduleItem temp = _schedule[j];
                    _schedule[j] = _schedule[j + 1];
                    _schedule[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("날짜순으로 정렬했습니다.");
        DisplayAllSchedules();
    }


    private int PriorityRank(string priority)
    {
        if (priority == "HIGH") return 3;
        if (priority == "MEDIUM") return 2;
        return 1; // LOW
    }

    public void SortByPriority()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < _schedule.Count - 1; i++)
        {
            for (int j = 0; j < _schedule.Count - 1 - i; j++)
            {
                if (PriorityRank(_schedule[j].Priority) < PriorityRank(_schedule[j + 1].Priority))
                {
                    ScheduleItem temp = _schedule[j];
                    _schedule[j] = _schedule[j + 1];
                    _schedule[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("중요도순으로 정렬했습니다.");
        DisplayAllSchedules();
    }


    public void SortByCompletion()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < _schedule.Count - 1; i++)
        {
            for (int j = 0; j < _schedule.Count - 1 - i; j++)
            {
                if (_schedule[j].IsCompleted && !_schedule[j + 1].IsCompleted)
                {
                    ScheduleItem temp = _schedule[j];
                    _schedule[j] = _schedule[j + 1];
                    _schedule[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("완료 여부순으로 정렬했습니다.");
        DisplayAllSchedules();
    }

    //특정 사용자의 일정만 골라서 새 목록으로 만듦
    private List<ScheduleItem> FindSchedulesByUserId(int userId)
    {
        List<ScheduleItem> userSchedules = new List<ScheduleItem>();
        for (int i = 0; i < _schedule.Count; i++)
        {
            if (_schedule[i].UserId == userId)
                userSchedules.Add(_schedule[i]);
        }
        return userSchedules;
    }

    private void DisplayScheduleList(List<ScheduleItem> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine("\n[" + (i + 1) + "번째 일정] 종류: " + list[i].GetScheduleType());
            list[i].DisplayInfo();
        }
    }

    //사용자별 날짜순 정렬
    public void SortByUserAndDate()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        List<ScheduleItem> userSchedules = FindSchedulesByUserId(userId);
        if (userSchedules.Count == 0)
        {
            Console.WriteLine("해당 사용자의 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < userSchedules.Count - 1; i++)
        {
            for (int j = 0; j < userSchedules.Count - 1 - i; j++)
            {
                if (userSchedules[j].StartDate > userSchedules[j + 1].StartDate ||
                    (userSchedules[j].StartDate == userSchedules[j + 1].StartDate && userSchedules[j].StartTime > userSchedules[j + 1].StartTime))
                {
                    ScheduleItem temp = userSchedules[j];
                    userSchedules[j] = userSchedules[j + 1];
                    userSchedules[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("해당 사용자의 일정을 날짜순으로 정렬했습니다.");
        DisplayScheduleList(userSchedules);
    }

    //사용자별 중요도순 정렬
    public void SortByUserAndPriority()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        List<ScheduleItem> userSchedules = FindSchedulesByUserId(userId);
        if (userSchedules.Count == 0)
        {
            Console.WriteLine("해당 사용자의 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < userSchedules.Count - 1; i++)
        {
            for (int j = 0; j < userSchedules.Count - 1 - i; j++)
            {
                if (PriorityRank(userSchedules[j].Priority) < PriorityRank(userSchedules[j + 1].Priority))
                {
                    ScheduleItem temp = userSchedules[j];
                    userSchedules[j] = userSchedules[j + 1];
                    userSchedules[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("해당 사용자의 일정을 중요도순으로 정렬했습니다.");
        DisplayScheduleList(userSchedules);
    }

    //사용자별 완료 여부순 정렬
    public void SortByUserAndCompletion()
    {
        int userId = ReadUserIdForSearch();
        if (userId == -1)
            return;

        List<ScheduleItem> userSchedules = FindSchedulesByUserId(userId);
        if (userSchedules.Count == 0)
        {
            Console.WriteLine("해당 사용자의 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < userSchedules.Count - 1; i++)
        {
            for (int j = 0; j < userSchedules.Count - 1 - i; j++)
            {
                if (userSchedules[j].IsCompleted && !userSchedules[j + 1].IsCompleted)
                {
                    ScheduleItem temp = userSchedules[j];
                    userSchedules[j] = userSchedules[j + 1];
                    userSchedules[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("해당 사용자의 일정을 완료 여부순으로 정렬했습니다.");
        DisplayScheduleList(userSchedules);
    }


    public void RunNotification()
    {
        if (_schedule.Count == 0)
        {
            Console.WriteLine("등록된 일정이 없습니다.");
            return;
        }

        for (int i = 0; i < _schedule.Count; i++)
        {
            Console.WriteLine("[ID {_schedule[i].Id}] {_schedule[i].Title}");
            _schedule[i].NotifyUser();
        }
    }

    public void ExitProgram()
    {
        Console.WriteLine("프로그램을 종료합니다.");
        Environment.Exit(0);
    }

}
