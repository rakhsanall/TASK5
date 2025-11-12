using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1;

public class methods
{
    public static (int, int) MaxMin()
    {
        int[] nums = { 4, -2, 7, 0 };

        return (nums.Max(), nums.Min());

    }

    public static void ReverseArray()
    {
        int[] nums = { 1, 2, 3 };
        int[] result = new int[nums.Length];
        int length = nums.Length;
        for (int i = 0; i < nums.Length; i++)
        {
            result[i] = nums[length - 1];
            length--;

        }
        foreach (int x in result)
        {
            Console.Write(" "+ x);
        }
        Console.WriteLine();

    }

    public static void EvenNums(List<int> nums)
    {

        List<int> result = nums.Where(x => x % 2 == 0).ToList();
        foreach (int x in result)
        {
            Console.WriteLine(x);
        }

    }

    public static bool Weekdays(string input)
    {
        DayOfWeek current = DateTime.Now.DayOfWeek;

        Weekday day = (Weekday)Enum.Parse(typeof(Weekday), input);
        switch (day)
        {
            case Weekday.Mon:
            case Weekday.Tue:
            case Weekday.Wed:
            case Weekday.Thu:
            case Weekday.Fri:
                return true;

            case Weekday.Sat:
            case Weekday.Sun:
                return false;

            default:
                return false;
        }
    }
    public static bool ContainsNullOrEmpty(string[] arr)
    {
        foreach (var item in arr)
        {
            if (string.IsNullOrEmpty(item))
            {
                return true;
            }
        }
        return false;
    }

    public static List<int> RemoveDuplicates(List<int> numbers)
    {
        HashSet<int> uniqueNumbers = new HashSet<int>(numbers);
        return new List<int>(uniqueNumbers);
    }
    public static List<int> FindIndices(int[] arr, int value)
    {
        List<int> indices = new List<int>();
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == value)
            {
                indices.Add(i);
            }
        }
        return indices;
    }
    public static string CapitalizeWords(string sentence)
    {
        TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
        return textInfo.ToTitleCase(sentence.ToLower());
    }

}
public enum Weekday
{
    Mon,
    Tue,
    Wed,
    Thu,
    Fri,
    Sat,
    Sun
}

struct Point
{
    public int X;
    public int Y;
    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
    public double Length()
    {
        return Math.Sqrt(X * X + Y * Y);
    }
}

public interface IGreeter
{
    string Greet(string name);
}

public class ConsoleGreeter : IGreeter
{
    public string Greet(string name)
    {
        return $"Hello, {name}!";
    }
}





