namespace CG_BTBuoi12
{
    public class Employee
    {
        public string Name;
        public double Salary;

        public Employee() { }

        public Employee(string name)
        {
            Name = name;
        }

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }
    }
}
