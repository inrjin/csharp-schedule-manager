namespace ScheduleManagement;


    public class ScheduleItem
    {
        private int _id;
        private string _title;
        private string _description;
        private string _startDate;
        private string _endDate;
        private string _startTime;
        private string _endTime;
        private string _priority;
        private string _createAt;
        private string _updatedAt;
        private string _isCompleted;    

        public ScheduleItem(int id, string title, string description, string startDate, string endDate, string startTime, string endTime, string priority, string createAt, string updatedAt, string isCompleted)
        {
            _id = id;
            _title = title;
            _description = description;
            _startDate = startDate;
            _endDate = endDate;
            _startTime = startTime;
            _endTime = endTime;
            _priority = priority;
            _createAt = createAt;
            _updatedAt = updatedAt;
            _isCompleted = isCompleted;
        }

        
        

    }

