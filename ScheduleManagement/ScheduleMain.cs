
namespace ScheduleManagement;

public class ScheduleMain
{
    public static void Main(string[] args)
    {
        Manager manager = new Manager();

        while (true)
        {
            Console.WriteLine("\n===== 일정 관리 프로그램 =====");
            Console.WriteLine("1. 일정 등록");
            Console.WriteLine("2. 전체 일정 조회");
            Console.WriteLine("3. 일정 상세 조회");
            Console.WriteLine("4. 일정 삭제");
            Console.WriteLine("0. 종료");

            Console.Write("선택 :");    
            string menu = Console.ReadLine();

            switch (menu)
            {
                case "1":
                    manager.AddSchedule();
                    break;
                case "2":
                    manager.displayAllSchedule();
                    break;
                case "3":
                    manager.displayScheduleById();
                    break;
                case "4":
                    manager.DeleteSchedule();
                    break;
            }
                
            
        }

       
        
    }
            
    
}