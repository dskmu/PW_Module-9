//// паттерн фасад

public interface Facade
{
    void OperationA();
    void OperationB();
}

public class  RoomBookingSystem
{

    public void BookRoom(int numberOfRoom)
    {
        Console.WriteLine($"Booking a room number {numberOfRoom}...");
    }

    public void CheckAvailability()
    {
        Console.WriteLine("Checking room availability...");
    }

    public void CancelBooking(int numberOfRoom)
    {
        Console.WriteLine($"Canceling a booking of room number {numberOfRoom}....");
    }
    //public void BookRoom()
    //{

    //    Console.WriteLine("Booking a room...");
    //}

    //public void CheckAvailability()
    //{
    //    Console.WriteLine("Checking room availability...");
    //}

    //public void CancelBooking()
    //{
    //    Console.WriteLine("Canceling a booking...");
    //}
}

public class RestaurantSystem
{

    public void MakeReservation(int numberOfSeats)
    {
        Console.WriteLine($"Making a reservation for {numberOfSeats} seats...");
    }

    public void OrderFood(string food)
    {
        Console.WriteLine($"Ordering {food}...");
    }

    public void BookTable(int numberOfSeats)
    {
        Console.WriteLine($"Booking a table for {numberOfSeats} seats...");
    }

    public void OrderTable(string food)
    {
        Console.WriteLine($"Ordering {food} to the table...");
    }

    public void OrdersFood(string food)
    {
        Console.WriteLine($"Ordering {food} to the restaurant...");
    }
}

public class EventManagementSystem
{
    public void BookConferenceRoom(string roomName)
    {
        Console.WriteLine($"Conference room '{roomName}' has been booked.");
    }

    public void OrderEquipment(string equipment)
    {
        Console.WriteLine($"Equipment ordered: {equipment}.");
    }
}

public class CleaningService
{
    public void ScheduleCleaning(int roomNumber, string time)
    {
        Console.WriteLine($"Cleaning scheduled for room {roomNumber} at {time}.");
    }

    public void PerformCleaning(int roomNumber)
    {
        Console.WriteLine($"Room {roomNumber} has been cleaned.");
    }
}




clhj dvkgubS
public class HotelFacade : Facade
{
    private RoomBookingSystem _roomBookingSystem;
    private RestaurantSystem _restaurantSystem;
    private EventManagementSystem _eventManagementSystem;
    private CleaningService _cleaningService;
    public HotelFacade()
    {
        _roomBookingSystem = new RoomBookingSystem();
        _restaurantSystem = new RestaurantSystem();
        _eventManagementSystem = new EventManagementSystem();
        _cleaningService = new CleaningService();
    }
    public void OperationA()
    {
        Console.WriteLine("Operation A: Booking a room and making a restaurant reservation.");
        _roomBookingSystem.BookRoom(101);
        _restaurantSystem.MakeReservation(4);
    }
    public void OperationB()
    {
        Console.WriteLine("Operation B: Booking a conference room and scheduling cleaning.");
        _eventManagementSystem.BookConferenceRoom("Main Hall");
        _cleaningService.ScheduleCleaning(101, "10:00 AM");
    }
}

class FacadePatternDemo
{
    static void Main(string[] args)
    {
        HotelFacade hotelFacade = new HotelFacade();
        hotelFacade.OperationA();
        Console.WriteLine();
        hotelFacade.OperationB();
    }
}



// паттерн composite

public abstract class Component
{
    protected string _name;
    protected string _description;

    protected Component(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public abstract void Display(int identLevel);
    public abstract decimal CalculateBudget();
    public abstract int GetEmployeeCount();
    public virtual void Add(Component component)
    {
        throw new NotImplementedException();
    }

    public virtual void Remove(Component component)
    {
        throw new NotImplementedException();

    }

    public virtual Component GetChild(int index)
    {
        throw new NotImplementedException();
    }


}

public class Employee : Component
{
    private decimal _salary;
    public Employee(string name, string description, decimal salary) : base(name, description)
    {
        _salary = salary;
    }
    public override void Display(int identLevel)
    {
        Console.WriteLine(new string('-', identLevel) + "Employee: " + _name + ", Description: " + _description);
    }
    public override decimal CalculateBudget()
    {
        Console.WriteLine("Employee " + _name + " has a salary of: " + _salary);
        return _salary;

    }
    public override int GetEmployeeCount()
    {
        return 1;
    }
}

public class Department : Component
{
    private List<Component> _components = new List<Component>();
    public Department(string name, string description) : base(name, description)
    {
    }
    public override void Display(int identLevel)
    {
        Console.WriteLine(new string('-', identLevel) + "Department: " + _name + ", Description: " + _description);
        foreach (var component in _components)
        {
            component.Display(identLevel + 2);
        }
    }
    public override decimal CalculateBudget()
    {
        decimal totalBudget = 0;

        foreach (var component in _components)
        {
            totalBudget += component.CalculateBudget();
        }

        return totalBudget;

    }
    public override int GetEmployeeCount()
    {
        int count = 0;
        foreach (var component in _components)
        {
            count += component.GetEmployeeCount();
        }
         return count;
    }
    public override void Add(Component component)
    {
        _components.Add(component);
    }
    public override void Remove(Component component)
    {
        _components.Remove(component);
    }
    public override Component GetChild(int index)
    {
        return _components[index];
    }
}



//    class Program 
//{
//    static void Main(string[] args)
//    {
        
//        var company = new Department("Tech Company", "A technology company");
//        var hrDepartment = new Department("HR Department", "Handles human resources");
//        var itDepartment = new Department("IT Department", "Handles information technology");

//        company.Add(hrDepartment);
//        company.Add(itDepartment);

//        var employee1 = new Employee("Alice", "HR Manager", 60000);
//        var employee2 = new Employee("Bob", "IT Specialist", 80000);
//        company.Add(employee1);
//        company.Add(employee2);

//        decimal totalBudget = company.CalculateBudget();
//        Console.WriteLine("Total Company Budget: " + totalBudget);

//            int totalEmployees = company.GetEmployeeCount();
//        Console.WriteLine("Total Number of Employees: " + totalEmployees);

//    }
//}
