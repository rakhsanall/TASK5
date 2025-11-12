using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IShape
    {
        double Area();
        double Perimeter();
    }
    public class ShapeCalculator
    {
        public static (double TotalArea, double TotalPerimeter) Calculate(List<IShape> shapes)
        {
            double totalArea = 0;
            double totalPerimeter = 0;

            foreach (var shape in shapes)
            {
                totalArea += shape.Area();
                totalPerimeter += shape.Perimeter();
            }

            return (totalArea, totalPerimeter);
        }
    }
    public class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area()
        {
            return Width * Height; 
        }

        public double Perimeter()
        {
            return 2 * (Width + Height); 
        }
    }
    public class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public double Perimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    public class task
    {
        public static object Advance(OrderStatus current, OrderAction action)
        {

            switch (current)
            {
                case OrderStatus.Created:
                    switch (action)
                    {
                        case OrderAction.Pay:
                            return OrderStatus.Paid;   
                        case OrderAction.Ship:
                        case OrderAction.Deliver:
                            return false;              
                        case OrderAction.Cancel:
                            return OrderStatus.Cancelled; 
                        default:
                            return false;
                    }

                case OrderStatus.Paid:
                    switch (action)
                    {
                        case OrderAction.Ship:
                            return OrderStatus.Shipped;  
                        case OrderAction.Deliver:
                        case OrderAction.Cancel:
                            return false;               
                        default:
                            return false;
                    }

                case OrderStatus.Shipped:
                    switch (action)
                    {
                        case OrderAction.Deliver:
                            return OrderStatus.Delivered;
                        case OrderAction.Cancel:
                            return OrderStatus.Cancelled; 
                        default:
                            return false;
                    }

                case OrderStatus.Delivered:
                case OrderStatus.Cancelled:
                    return false; 
                default:
                    return false;
            }

        }
       
    }
    readonly struct Point2D
    {
    
        public int X { get; }
        public int Y { get; }

        public Point2D(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Point2D Move(int dx, int dy)
        {

            return new Point2D(X + dx, Y + dy);
        }


        public override string ToString() => $"({X}, {Y})";
    }

    public enum OrderStatus { Created, Paid, Shipped, Delivered, Cancelled }
    public enum OrderAction { Pay, Ship, Deliver, Cancel }
    public enum OrderStatus2
    {
        Paid,
        Pending,
        Shipped,
        Delivered
    }
    public class OrderStatusConverter
    {
        // String-i OrderStatus enum-a çevirən metod
        public static OrderStatus? StringToOrderStatus(string input)
        {
            // Enum.TryParse ilə string-i enum dəyərinə çevirməyə çalışırıq
            if (Enum.TryParse(input, true, out OrderStatus status))
            {
                return status;  // Etibarlı dəyər olduqda status-u qaytarırıq
            }
            else
            {
                return null;  // Etibarsız dəyər olduqda null qaytarırıq
            }
        }
    }
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public OrderStatus2 Status { get; set; }

        public Order(int orderId, OrderStatus2 status)
        {
            OrderId = orderId;
            Status = status;
        }
    }
    public class ProductUtils
    {
    
        public static string GetMostExpensiveProduct(List<Product> products)
        {
            var mostExpensiveProduct = products.OrderByDescending(p => p.Price).FirstOrDefault();
            return mostExpensiveProduct?.Name ?? "No products available"; 
        }
    }
    public class Student
    {
        public string Name { get; set; }
        public List<int> Grades { get; set; }


        public double Average() => Grades.Average();
    }
    public class OrderUtils
    {
        
        public static void ProcessOrders(Dictionary<OrderStatus2, List<Order>> orders)
        {
            if (orders.ContainsKey(OrderStatus2.Paid) && orders.ContainsKey(OrderStatus2.Shipped))
            {
                var paidOrders = orders[OrderStatus2.Paid];

                foreach (var order in paidOrders)
                {
                  
                    order.Status = OrderStatus2.Shipped;
               
                    orders[OrderStatus2.Shipped].Add(order);
                }
          
                orders[OrderStatus2.Paid].Clear();
            }
        }
    }
}

