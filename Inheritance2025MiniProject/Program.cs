
class   Employee
{
    private int empid;
    private string empname;
   private string empdept;
   private DateOnly empdob;
    private void display()
    {
        Console.WriteLine($"ID: {empid}, Name: {empname}, Dept: {empdept}, DOB: {empdob}");
    }
   protected Employee(int id, string name, string dpt, DateOnly dob)
    {
        empid = id;
        empname = name;
        empdept = dpt;
        empdob = dob;
    }
    public void displayDetails()
    {
       
        display();
    }
 }
 class PermanentEmployee : Employee
{
    private int salary;
    private int Bonus;
    public PermanentEmployee(int id, string name, string dpt, DateOnly dob,int sal,int bonus) : base(id, name, dpt, dob)
    {
        salary = sal;
        Bonus = bonus;
    }
    public void ShoEmp()
    {
        displayDetails();
        Console.WriteLine($"Salary: {salary}, Bonus: {Bonus}");
    }
}
class TemporaryEmployee : Employee
{
    private int hourlyrate;
    private int hoursworked;
    public TemporaryEmployee(int id, string name, string dpt, DateOnly dob, int rate, int hours) : base(id, name, dpt, dob)
    {
        hourlyrate = rate;
        hoursworked = hours;
    }
    public void ShowEmp()
    {
        displayDetails();
        Console.WriteLine($"Hourly Rate: {hourlyrate}, Hours Worked: {hoursworked}");
    }
}
 class MyClass
{
   
    static void Main(string[] args)
    {
        TemporaryEmployee temp = new TemporaryEmployee(201, "Alice", "Finance", new DateOnly(1988, 5, 20), 60000, 8000);
       temp.ShowEmp();
        PermanentEmployee perm = new PermanentEmployee(201, "Aaa", "ssss", new DateOnly(2003, 10,03), 60000, 8000);
        perm.ShoEmp();
    }
}