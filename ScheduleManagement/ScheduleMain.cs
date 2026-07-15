namespace ScheduleManagement_GenericCollection;

public class ScheduleMain
{
    public static void Main(string[] args)
    {
        Manager manager = new Manager();

        while (true)
        {
            Console.WriteLine("===== 일정 관리 프로그램 =====");
            Console.WriteLine("1. 일정 등록");
            Console.WriteLine("2. 전체 일정 조회");
            Console.WriteLine("3. 일정 상세 조회");
            Console.WriteLine("4. 일정 수정");
            Console.WriteLine("5. 일정 삭제");
            Console.WriteLine("6. 일정 완료 처리");
            Console.WriteLine("7. 제목 검색");
            Console.WriteLine("8. 날짜 검색");
            Console.WriteLine("9. 중요도 검색");
            Console.WriteLine("10. 날짜순 정렬");
            Console.WriteLine("11. 중요도순 정렬");
            Console.WriteLine("12. 완료 여부순 정렬");
            Console.WriteLine("13. 알림 실행");
            Console.WriteLine("14. 프로그램 종료");

            Console.Write("선택 : ");
            string menu = Console.ReadLine();

            try
            {
                switch (menu)
                {
                    case "1":
                        manager.AddSchedule();
                        break;
                    case "2":
                        manager.DisplayAllSchedules();
                        break;
                    case "3":
                        manager.DisplayScheduleById();
                        break;
                    case "4":
                        manager.UpdateSchedule();
                        break;
                    case "5":
                        manager.DeleteSchedule();
                        break;
                    case "6":
                        manager.CompleteSchedule();
                        break;
                    case "7":
                        manager.SearchByTitle();
                        break;
                    case "8":
                        manager.SearchByDate();
                        break;
                    case "9":
                        manager.SearchByPriority();
                        break;
                    case "10":
                        manager.SortByDate();
                        break;
                    case "11":
                        manager.SortByPriority();
                        break;
                    case "12":
                        manager.SortByCompletion();
                        break;
                    case "13":
                        manager.RunNotification();
                        break;
                    case "14":
                        manager.ExitProgram();
                        break;
                    default:
                        Console.WriteLine("잘못된 입력입니다.");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("잘못된 방식입니다. ");
            }
        }
    }
}
