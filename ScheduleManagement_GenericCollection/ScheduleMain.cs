namespace ScheduleManagement_GenericCollection;

public class ScheduleMain
{
    public static void Main(string[] args)
    {
        UserManager userManager = new UserManager();
        Manager manager = new Manager(userManager);

        while (true)
        {
            Console.WriteLine("===== 일정 관리 프로그램 =====");
            Console.WriteLine("1. 사용자 등록");
            Console.WriteLine("2. 전체 사용자 조회");
            Console.WriteLine("3. 사용자 상세 조회");
            Console.WriteLine("4. 사용자 수정");
            Console.WriteLine("5. 사용자 삭제");
            Console.WriteLine("6. 일정 등록");
            Console.WriteLine("7. 전체 일정 조회");
            Console.WriteLine("8. 사용자별 일정 조회");
            Console.WriteLine("9. 일정 상세 조회");
            Console.WriteLine("10. 일정 수정");
            Console.WriteLine("11. 일정 삭제");
            Console.WriteLine("12. 일정 완료 처리");
            Console.WriteLine("13. 제목 검색");
            Console.WriteLine("14. 날짜 검색");
            Console.WriteLine("15. 중요도 검색");
            Console.WriteLine("16. 사용자별 제목 검색");
            Console.WriteLine("17. 사용자별 날짜 검색");
            Console.WriteLine("18. 사용자별 중요도 검색");
            Console.WriteLine("19. 날짜순 정렬");
            Console.WriteLine("20. 중요도순 정렬");
            Console.WriteLine("21. 완료 여부순 정렬");
            Console.WriteLine("22. 사용자별 날짜순 정렬");
            Console.WriteLine("23. 사용자별 중요도순 정렬");
            Console.WriteLine("24. 사용자별 완료 여부순 정렬");
            Console.WriteLine("25. 알림 실행");
            Console.WriteLine("26. 프로그램 종료");

            Console.Write("선택 : ");
            string menu = Console.ReadLine();

            try
            {
                switch (menu)
                {
                    case "1":
                        userManager.AddUser();
                        break;
                    case "2":
                        userManager.DisplayAllUsers();
                        break;
                    case "3":
                        userManager.DisplayUserById();
                        break;
                    case "4":
                        userManager.UpdateUser();
                        break;
                    case "5":
                        userManager.DeleteUser(manager);
                        break;
                    case "6":
                        manager.AddSchedule();
                        break;
                    case "7":
                        manager.DisplayAllSchedules();
                        break;
                    case "8":
                        manager.DisplaySchedulesByUserId();
                        break;
                    case "9":
                        manager.DisplayScheduleById();
                        break;
                    case "10":
                        manager.UpdateSchedule();
                        break;
                    case "11":
                        manager.DeleteSchedule();
                        break;
                    case "12":
                        manager.CompleteSchedule();
                        break;
                    case "13":
                        manager.SearchByTitle();
                        break;
                    case "14":
                        manager.SearchByDate();
                        break;
                    case "15":
                        manager.SearchByPriority();
                        break;
                    case "16":
                        manager.SearchByUserAndTitle();
                        break;
                    case "17":
                        manager.SearchByUserAndDate();
                        break;
                    case "18":
                        manager.SearchByUserAndPriority();
                        break;
                    case "19":
                        manager.SortByDate();
                        break;
                    case "20":
                        manager.SortByPriority();
                        break;
                    case "21":
                        manager.SortByCompletion();
                        break;
                    case "22":
                        manager.SortByUserAndDate();
                        break;
                    case "23":
                        manager.SortByUserAndPriority();
                        break;
                    case "24":
                        manager.SortByUserAndCompletion();
                        break;
                    case "25":
                        manager.RunNotification();
                        break;
                    case "26":
                        manager.ExitProgram();
                        break;
                    default:
                        Console.WriteLine("잘못된 입력입니다.");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("[오류] : " + e.Message);
            }
        }
    }
}
