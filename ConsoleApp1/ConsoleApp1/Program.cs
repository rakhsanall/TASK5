using System.Drawing;

namespace ConsoleApp1;

public class Program
{
    static void Main(string[] args)
    {
        //1
        Console.WriteLine(methods.MaxMin());
        //2
        methods.ReverseArray();
        //3
        //List<int> nums= new List<int> {2, 3, 4, 5, 6};
        //methods.EvenNums(nums);
        //4
        //Console.WriteLine(methods.Weekdays("Mon"));
        ////5
        //Point p = new Point(3, 4);
        //Console.WriteLine(p.Length());
        ////6
        //IGreeter greeter = new ConsoleGreeter();
        //Console.WriteLine(greeter.Greet("Ramzi"));
        ////7
        //string[] arr = { "A", "", "B" };
        //Console.WriteLine(methods.ContainsNullOrEmpty(arr));
        ////8
        //List<int> numbers = new List<int> { 1, 2, 2, 3, 1 };
        //List<int> result = methods.RemoveDuplicates(numbers);
        //Console.WriteLine(string.Join(", ", result));
        ////9
        //int[] array = { 1, 3, 1, 1, 5 };
        //List<int> indices = methods.FindIndices(array, 1);
        //Console.WriteLine(string.Join(", ", indices));
        ////10
        //string sentence = "saLam DUNYa";
        //string answer = methods.CapitalizeWords(sentence);
        //Console.WriteLine(answer); 


        //11
        Console.WriteLine(task.Advance(OrderStatus.Created, OrderAction.Pay));
        //12
        Point2D point = new Point2D(1, 1);
        Point2D movedPoint = point.Move(2, 3);

        Console.WriteLine("Original point: " + point);  
        Console.WriteLine("Moved point: " + movedPoint);

        //13
        Circle circle1 = new Circle(5);
        Circle circle2 = new Circle(7);
        Rectangle rectangle = new Rectangle(4, 6);

        List<IShape> shapes = new List<IShape> { circle1, circle2, rectangle };

        var result = ShapeCalculator.Calculate(shapes);

        Console.WriteLine($"Ümumi Sahə: {result.TotalArea}");
        Console.WriteLine($"Ümumi Perimetr: {result.TotalPerimeter}");

        //14
        string input1 = "paid";   
      
        var result1 = OrderStatusConverter.StringToOrderStatus(input1);
        Console.WriteLine(result1?.ToString() ?? "Invalid status");
        //15 
        var products = new List<Product>
    {
        new Product("Laptop", 1200),
        new Product("Smartphone", 800),
        new Product("Tablet", 300),
        new Product("Headphones", 150)
    };
        string mostExpensiveProduct = ProductUtils.GetMostExpensiveProduct(products);
        Console.WriteLine($"Ən bahalı məhsul: {mostExpensiveProduct}");  


        //16
        var orders = new Dictionary<OrderStatus2, List<Order>>
    {
        { OrderStatus2.Paid, new List<Order> { new Order(1, OrderStatus2.Paid), new Order(2, OrderStatus2.Paid) } },
        { OrderStatus2.Pending, new List<Order> { new Order(3, OrderStatus2.Pending) } },
        { OrderStatus2.Shipped, new List<Order> { new Order(4, OrderStatus2.Shipped) } },
        { OrderStatus2.Delivered, new List<Order> { } }
    };

        OrderUtils.ProcessOrders(orders);       
        Console.WriteLine($"Paid say: {orders[OrderStatus2.Paid].Count}");   
        Console.WriteLine($"Shipped say: {orders[OrderStatus2.Shipped].Count}");

        //17
        List<string> list = new List<string>
        {
            "Apple", "banana", "avocado", "apricot", "apple", "orange", "apricot", "avocado"
        };

      
        var resulting = list
            .Distinct()                     
            .Where(x => x.Length >= 4)       
            .Where(x => x.StartsWith("A"))   
            .OrderBy(x => x)              
            .Select(x => x.ToUpper())       
            .ToList();

      
        resulting.ForEach(Console.WriteLine);


        //18

        var students = new List<Student>
    {
        new Student { Name = "Ali", Grades = new List<int> { 70, 80, 90 } },
        new Student { Name = "Veli", Grades = new List<int> { 50, 60, 55 } },
        new Student { Name = "Ayşe", Grades = new List<int> { 90, 85, 80 } }
    };

     
        students.Where(s => s.Average() > 60)
                .ToList()
                .ForEach(s => Console.WriteLine(s.Name));

        //19
        var productss = new List<Product>
    {
        new Product("Laptop", 1200),
        new Product("Smartphone", 800),
        new Product("Tablet", 300),
        new Product("Headphones", 150)
    };

        Console.Write("Məhsul adını daxil edin: ");
        string productName = Console.ReadLine();

        var product = productss.Find(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

        if (product != null)
        {
            Console.WriteLine($"{product.Name} məhsulunun qiyməti: {product.Price} AZN");
        }
        else
        {
            Console.WriteLine("Bu adda məhsul tapılmadı.");
        }

        //20

     
        int[] temperatures = { 22, 25, 28, 30, 24, 26, 32 };

      
        string[] days = { "Bazar ertəsi", "Çərşənbə axşamı", "Çərşənbə", "Cümə axşamı", "Cümə", "Şənbə", "Bazar" };

      
        double averageTemp = 0;
        foreach (var temp in temperatures)
        {
            averageTemp += temp;
        }
        averageTemp /= temperatures.Length;

  
        int maxTemp = temperatures[0];
        int minTemp = temperatures[0];
        string maxTempDay = days[0];
        string minTempDay = days[0];

        for (int i = 1; i < temperatures.Length; i++)
        {
            if (temperatures[i] > maxTemp)
            {
                maxTemp = temperatures[i];
                maxTempDay = days[i];
            }

            if (temperatures[i] < minTemp)
            {
                minTemp = temperatures[i];
                minTempDay = days[i];
            }
        }

        Console.WriteLine($"Həftə ərzində orta temperatur: {averageTemp:F2}°C");
        Console.WriteLine($"Ən isti gün: {maxTempDay}, {maxTemp}°C");
        Console.WriteLine($"Ən soyuq gün: {minTempDay}, {minTemp}°C");




    }

   










































}


