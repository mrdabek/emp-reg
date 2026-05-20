namespace emp_reg;

class Employee
{
    public string Name;
    public int Salary;
}

class Program
{
    static void Main(string[] args)
    {
        Employee[] employees = new Employee[10];

        int count = 0;
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Add employee");
            Console.WriteLine("2. Show employee list");
            Console.WriteLine("3. Exit");

            Console.Write("Choose option: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                employees[count] = new Employee();

                Console.Write("Enter employee name: ");
                employees[count].Name = Console.ReadLine();

                Console.Write("Enter employee salary: ");
                employees[count].Salary = int.Parse(Console.ReadLine());

                count++;
            }
            else if (choice == "2")
            {
                Console.WriteLine();
                Console.WriteLine("Employee Register");

                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine(employees[i].Name + " " + employees[i].Salary);
                }
            }
            else if (choice == "3")
            {
                running = false;
            }
            else
            {
                Console.WriteLine("Wrong choice");
            }
        }
    }
}