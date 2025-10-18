using System.Data;

// TASK1
public class RangeCalculator
{
    public static int MultiplyRange(int start, int end)
    {
        if (start > end)
        {
            throw new ArgumentException("Start value must be less than or equal to end value.");
        }
        int product = 1;
        for (int i = start; i <= end; i++)
        {
            product *= i;
        }
        return product;
    }
}

// TASK2
public class FibonacciChecker
{
    public static bool IsFibonacci(int number)
    {
        if (number < 0) return false;
        int a = 0, b = 1;
        while (b < number)
        {
            int temp = b;
            b += a;
            a = temp;
        }
        return b == number || number == 0;
    }
}

// TASK3
public class ArraySorter
{
    public static void SortArrayAsceding(int[] array)
    {
        for (int i= 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    public static void SortArrayDescending(int[] array)
    {
        for (int i= 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] < array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    public static void PrintArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + " ");
            if (i < array.Length - 1)
            {
                Console.Write(", ");
            }
        }   
        Console.WriteLine();
    }
}


//task4
public class City
{
    private string name;
    private string country;
    private int population;
    private string phoneCode;
    private string[] districts;
    private int districtCount;

    public City()
    {
        districts = new string[10];
        districtCount = 0;
    }

    public City(string name, string country, int population, string phoneCode)
    {
        this.name = name;
        this.country = country;
        this.population = population;
        this.phoneCode = phoneCode;
        districts = new string[10];
        districtCount = 0;
    }

    public void inputData()
    {
        Console.Write("Enter city name: ");
        name = Console.ReadLine();

        Console.Write("Enter country: ");
        country = Console.ReadLine();

        Console.Write("Enter population: ");
        population = int.Parse(Console.ReadLine());

        Console.Write("Enter phone code: ");
        phoneCode = Console.ReadLine();

        Console.Write("Enter number of districts: ");
        string district;
        while (districtCount < 10 && (district = Console.ReadLine()) != "stop")
        {
            if (!string.IsNullOrEmpty(district))
            {
                districts[districtCount] = district;
                districtCount++;
            }
        }
    }

    public void DisplayData()
    {
        Console.WriteLine($"City: {name}");
        Console.WriteLine($"Country: {country}");
        Console.WriteLine($"Population: {population}");
        Console.WriteLine($"Phone code: {phoneCode}");
        Console.Write("Districts: ");
        for (int i = 0; i < districtCount; i++)
        {
            Console.Write(districts[i]);
            if (i < districtCount - 1) Console.Write(", ");
        }
        Console.WriteLine();
    }

    public string GetName() => name;
    public void SetName(string name) => this.name = name;

    public string GetCountry() => country;
    public void SetCountry(string country) => this.country = country;

    public int GetPopulation() => population;
    public void SetPopulation(int population) => this.population = population;

    public string GetPhoneCode() => phoneCode;
    public void SetPhoneCode(string phoneCode) => this.phoneCode = phoneCode;

    public string[] GetDistricts()
    {
        string[] result = new string[districtCount];
        for (int i = 0; i < districtCount; i++)
        {
            result[i] = districts[i];
        }
        return result;
    }

    public void AddDistrict(string district)
    {
        if (districtCount < districts.Length)
        {
            districts[districtCount] = district;
            districtCount++;
        }
    }

    public void RemoveDistrict(string district)
    {
        for (int i = 0; i < districtCount; i++)
        {
            if (districts[i] == district)
            {
                for (int j = i; j < districtCount - 1; j++)
                {
                    districts[j] = districts[j + 1];
                }
                districtCount--;
                break;
            }
        }
    }
}
