namespace TaskTracker
{
    internal class Program
    {
        static string[] tasks = new string[100];
        static int taskIndex = 0;
        static void Main(string[] args)
        {
            // Welcome user

            // 1. Add Task
            // 2. View all tasks
            // 3. Mark task complete
            // 4. Remove task
            // 5. Exit

            Console.WriteLine("--------------------------------");
            Console.WriteLine("-- Welcome to my task tracker --");
            Console.WriteLine("--------------------------------");

            while (true)
            {
                Console.WriteLine("Enter your choice from 1 to 5");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. View");
                Console.WriteLine("3. Complete");
                Console.WriteLine("4. Remove");
                Console.WriteLine("5. Exit");

                string userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "1":
                        // Add task
                        AddTask();
                        break;
                    case "2":
                        // View tasks
                        ViewTask();
                        break;
                    case "3":
                        // Mark task
                        MarkComplete();
                        break;
                    case "4":
                        // Remove task
                        DeleteTask();
                        break;
                    case "5":
                        // Exit
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please enter number 1 to 5 only");
                        break;
                }
            }
            
        }

        private static void AddTask()
        {
            Console.WriteLine("Enter task title");

            string taskTitle = Console.ReadLine();

            tasks[taskIndex] = taskTitle;

            Console.WriteLine("Task added");

            taskIndex++;

        }

        private static void ViewTask()
        {
            Console.WriteLine("Task list :");

            for (int i = 0; i < taskIndex; i++)
            {
                Console.WriteLine($"{i + 1}. Task title: {tasks[i]}");
            }
        }

        private static void MarkComplete()
        {
            Console.WriteLine("Enter task number");

            string taskNumber = Console.ReadLine();

            int taskId = Convert.ToInt32(taskNumber);

            tasks[taskId] = tasks[taskId] + "--COMPLETED";
        }

        private static void DeleteTask()
        {
            Console.WriteLine("Enter task number to delete");

            string taskNumber = Console.ReadLine();

            int taskId = Convert.ToInt32(taskNumber);

            tasks[taskId] = string.Empty;
        }
    }
}
