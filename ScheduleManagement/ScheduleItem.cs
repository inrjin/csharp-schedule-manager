    namespace ScheduleManagement;


        public class ScheduleItem
        {
            private int _id;
            private string _title;
            private string _description;
            private DateOnly _startDate;
            private DateOnly _endDate;
            private TimeOnly _startTime;
            private TimeOnly _endTime;
            private string _priority;
            private string _createAt;
            private string _updatedAt;
            private string _isCompleted;    

            public ScheduleItem(int id, string title, string description, DateOnly startDate, DateOnly endDate, TimeOnly startTime, TimeOnly endTime, string priority, string createAt, string updatedAt, string isCompleted)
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


            public int Id
            {
                get => _id;
                set => _id = value;
            }

            public string Title
            {
                get => _title;
                set => _title = value ?? throw new ArgumentNullException(nameof(value));
            }

            public string Description
            {
                get => _description;
                set => _description = value ?? throw new ArgumentNullException(nameof(value));
            }

            public DateOnly StartDate
            {
                get => _startDate;
                set => _startDate = value;
            }

            public DateOnly EndDate
            {
                get => _endDate;
                set => _endDate = value;
            }

            public TimeOnly StartTime
            {
                get => _startTime;
                set => _startTime = value;
            }

            public TimeOnly EndTime
            {
                get => _endTime;
                set => _endTime = value;
            }

            public string Priority
            {
                get { return _priority;}
                set
                {
                    if (value != "Low" && value != "Medium" && value != "High")
                    {
                        throw new ArgumentException("허용되지 않는 단어입니다. 'Low' 또는 'Medium' 또는 'High'만 입력하세요.");
                    }
                    _priority = value;
                } 
            }

            public string CreateAt
            {
                get => _createAt;
                set => _createAt = value ?? throw new ArgumentNullException(nameof(value));
            }

            public string UpdatedAt
            {
                get => _updatedAt;
                set => _updatedAt = value ?? throw new ArgumentNullException(nameof(value));
            }

            public string IsCompleted
            {
                get => _isCompleted;
                set => _isCompleted = value ?? throw new ArgumentNullException(nameof(value));
            }


            public virtual void DisplayInfo()
            {
                Console.WriteLine("=====ID=====");
                Console.WriteLine(_id);
                Console.WriteLine("=====title=====");
                Console.WriteLine(_title);
                Console.WriteLine("=====description=====");
                Console.WriteLine(_description);
                Console.WriteLine("=====startDate=====");
                Console.WriteLine(_startDate);
                Console.WriteLine("=====endDate=====");
                Console.WriteLine(_endDate);
                Console.WriteLine("=====priority=====");
                Console.WriteLine(_priority);
                Console.WriteLine("=====createAt=");
                Console.WriteLine(_createAt);
                Console.WriteLine("=====updatedAt=");
                Console.WriteLine(_updatedAt);
                Console.WriteLine("=====isCompleted=");
                Console.WriteLine(_isCompleted);
                
            }
                
            
        }

