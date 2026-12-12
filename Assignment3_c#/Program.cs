// Assignment 3 - C#
// Each question is a separate method (Task1 ... Task28).
// Run the program, then type the task number you want to run (0 to exit).

while (true)
{
    Console.Write("\nEnter task number (1-28, 0 to exit): ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid input.");
        continue;
    }

    if (choice == 0) break;

    Console.WriteLine($"--- Task {choice} ---");
    switch (choice)
    {
        case 1: Task1(); break;
        case 2: Task2(); break;
        case 3: Task3(); break;
        case 4: Task4(); break;
        case 5: Task5(); break;
        case 6: Task6(); break;
        case 7: Task7(); break;
        case 8: Task8(); break;
        case 9: Task9(); break;
        case 10: Task10(); break;
        case 11: Task11(); break;
        case 12: Task12(); break;
        case 13: Task13(); break;
        case 14: Task14(); break;
        case 15: Task15(); break;
        case 16: Task16(); break;
        case 17: Task17(); break;
        case 18: Task18(); break;
        case 19: Task19(); break;
        case 20: Task20(); break;
        case 21: Task21(); break;
        case 22: Task22(); break;
        case 23: Task23(); break;
        case 24: Task24(); break;
        case 25: Task25(); break;
        case 26: Task26(); break;
        case 27: Task27(); break;
        case 28: Task28(); break;
        default: Console.WriteLine("No such task."); break;
    }
}

// ---------------------------------------------------------------
// Helper methods
// ---------------------------------------------------------------

static int ReadInt(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine()!);
}

static double ReadDouble(string prompt)
{
    Console.Write(prompt);
    return double.Parse(Console.ReadLine()!);
}

// Reads integers from one line (separated by spaces or commas)
static int[] ReadInts(string prompt)
{
    Console.Write(prompt);
    string[] parts = Console.ReadLine()!.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
    int[] result = new int[parts.Length];
    for (int i = 0; i < parts.Length; i++)
    {
        result[i] = int.Parse(parts[i]);
    }
    return result;
}

// Reads an array of the given size, element by element
static int[] ReadArrayOfSize(string name, int size)
{
    int[] arr = new int[size];
    for (int i = 0; i < size; i++)
    {
        arr[i] = ReadInt($"{name}[{i}] = ");
    }
    return arr;
}

// Asks for the size first, then reads the array
static int[] ReadArray(string name)
{
    int size;
    do
    {
        size = ReadInt($"Enter size of {name}: ");
    } while (size <= 0);

    return ReadArrayOfSize(name, size);
}

static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0) return false;
    }
    return true;
}

// ---------------------------------------------------------------
// Tasks
// ---------------------------------------------------------------

// 1- Divisible by 3 and 4 -> Yes, otherwise No
static void Task1()
{
    int n = ReadInt("Enter a number: ");
    if (n % 3 == 0 && n % 4 == 0)
        Console.WriteLine("Yes");
    else
        Console.WriteLine("No");
}

// 2- Negative or positive
static void Task2()
{
    int n = ReadInt("Enter an integer: ");
    if (n < 0)
        Console.WriteLine("negative");
    else
        Console.WriteLine("positive");
}

// 3- Max and min of 3 integers
static void Task3()
{
    int[] nums = ReadInts("Enter 3 integers (e.g. 7,8,5 or 3 6 9): ");
    if (nums.Length != 3)
    {
        Console.WriteLine("Please enter exactly 3 integers.");
        return;
    }

    int max = Math.Max(nums[0], Math.Max(nums[1], nums[2]));
    int min = Math.Min(nums[0], Math.Min(nums[1], nums[2]));
    Console.WriteLine("max element = " + max);
    Console.WriteLine("min element = " + min);
}

// 4- Even or odd
static void Task4()
{
    int n = ReadInt("Enter an integer: ");
    if (n % 2 == 0)
        Console.WriteLine("Even");
    else
        Console.WriteLine("Odd");
}

// 5- Vowel or consonant
static void Task5()
{
    Console.Write("Enter a character: ");
    char c = char.ToLower(Console.ReadLine()![0]);

    if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
        Console.WriteLine("vowel");
    else
        Console.WriteLine("consonant");
}

// 6- Print all numbers from 1 to n
static void Task6()
{
    int n = ReadInt("Enter an integer: ");
    for (int i = 1; i <= n; i++)
    {
        Console.Write(i);
        if (i < n) Console.Write(", ");
    }
    Console.WriteLine();
}

// 7- Multiplication table up to 12
static void Task7()
{
    int n = ReadInt("Enter an integer: ");
    for (int i = 1; i <= 12; i++)
    {
        Console.Write(n * i + " ");
    }
    Console.WriteLine();
}

// 8- All even numbers between 1 and n
static void Task8()
{
    int n = ReadInt("Enter a number: ");
    for (int i = 2; i <= n; i += 2)
    {
        Console.Write(i + " ");
    }
    Console.WriteLine();
}

// 9- Power (base ^ exponent) using a loop
static void Task9()
{
    int[] nums = ReadInts("Enter base and exponent (e.g. 4 3): ");
    if (nums.Length != 2 || nums[1] < 0)
    {
        Console.WriteLine("Please enter a base and a non-negative exponent.");
        return;
    }

    long result = 1;
    for (int i = 0; i < nums[1]; i++)
    {
        result *= nums[0];
    }
    Console.WriteLine(result);
}

// 10- Total, average and percentage of five subjects (each out of 100)
static void Task10()
{
    int[] marks = ReadInts("Enter Marks of five subjects: ");
    if (marks.Length != 5)
    {
        Console.WriteLine("Please enter exactly 5 marks.");
        return;
    }

    int total = 0;
    foreach (int m in marks)
    {
        total += m;
    }

    int average = total / 5;                // integer division, as in the example (408 -> 81)
    int percentage = total * 100 / 500;     // total out of 500

    Console.WriteLine("Total marks = " + total);
    Console.WriteLine("Average Marks = " + average);
    Console.WriteLine("Percentage = " + percentage);
}

// 11- Days in a month (February = 28, leap year not considered)
static void Task11()
{
    int month = ReadInt("Month Number: ");
    int days = month switch
    {
        1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
        4 or 6 or 9 or 11 => 30,
        2 => 28,
        _ => 0
    };

    if (days == 0)
        Console.WriteLine("Invalid month number");
    else
        Console.WriteLine("Days in Month: " + days);
}

// 12- Simple calculator
static void Task12()
{
    double a = ReadDouble("Enter first number: ");
    Console.Write("Enter operator (+, -, *, /): ");
    char op = Console.ReadLine()![0];
    double b = ReadDouble("Enter second number: ");

    switch (op)
    {
        case '+':
            Console.WriteLine("Result = " + (a + b));
            break;
        case '-':
            Console.WriteLine("Result = " + (a - b));
            break;
        case '*':
            Console.WriteLine("Result = " + (a * b));
            break;
        case '/':
            if (b == 0)
                Console.WriteLine("Error: cannot divide by zero");
            else
                Console.WriteLine("Result = " + (a / b));
            break;
        default:
            Console.WriteLine("Invalid operator");
            break;
    }
}

// 13- Reverse a string
static void Task13()
{
    Console.Write("Enter a string: ");
    string text = Console.ReadLine()!;

    string reversed = "";
    for (int i = text.Length - 1; i >= 0; i--)
    {
        reversed += text[i];
    }
    Console.WriteLine(reversed);
}

// 14- Reverse an integer
static void Task14()
{
    int n = ReadInt("Enter an integer: ");
    bool negative = n < 0;
    long number = Math.Abs((long)n);

    long reversed = 0;
    while (number > 0)
    {
        reversed = reversed * 10 + number % 10;
        number /= 10;
    }

    Console.WriteLine(negative ? -reversed : reversed);
}

// 15- Prime numbers within a range
static void Task15()
{
    int start = ReadInt("Input starting number of range: ");
    int end = ReadInt("Input ending number of range : ");

    Console.WriteLine($"The prime number between {start} and {end} are :");
    for (int i = start; i <= end; i++)
    {
        if (IsPrime(i))
        {
            Console.Write(i + " ");
        }
    }
    Console.WriteLine();
}

// 16- Decimal to binary without using an array
static void Task16()
{
    int n = ReadInt("Enter a number to convert : ");
    int original = n;

    if (n < 0)
    {
        Console.WriteLine("Please enter a non-negative number.");
        return;
    }

    string binary = "";
    if (n == 0) binary = "0";
    while (n > 0)
    {
        binary = (n % 2) + binary;
        n /= 2;
    }

    Console.WriteLine($"The Binary of {original} is {binary}.");
}

// 17- Are three points on a straight line?
static void Task17()
{
    double x1 = ReadDouble("Enter x1: ");
    double y1 = ReadDouble("Enter y1: ");
    double x2 = ReadDouble("Enter x2: ");
    double y2 = ReadDouble("Enter y2: ");
    double x3 = ReadDouble("Enter x3: ");
    double y3 = ReadDouble("Enter y3: ");

    // The area of the triangle formed by the points is 0 if they are on one line
    double area = x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2);

    if (area == 0)
        Console.WriteLine("The points lie on a single straight line.");
    else
        Console.WriteLine("The points do NOT lie on a single straight line.");
}

// 18- Worker efficiency
static void Task18()
{
    double hours = ReadDouble("Enter the time taken (in hours): ");

    if (hours <= 3)
        Console.WriteLine("Highly efficient");
    else if (hours <= 4)
        Console.WriteLine("Increase your speed");
    else if (hours <= 5)
        Console.WriteLine("You will be provided with training to enhance your speed");
    else
        Console.WriteLine("You are required to leave the company");
}

// 19- Identity matrix of size n * n
static void Task19()
{
    int n = ReadInt("Enter n: ");
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n; j++)
        {
            Console.Write(i == j ? "1 " : "0 ");
        }
        Console.WriteLine();
    }
}

// 20- Sum of all elements of an array
static void Task20()
{
    int[] arr = ReadArray("array");

    int sum = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];
    }
    Console.WriteLine("Sum = " + sum);
}

// 21- Merge two sorted arrays of the same size
static void Task21()
{
    int n;
    do
    {
        n = ReadInt("Enter size of both arrays: ");
    } while (n <= 0);

    Console.WriteLine("Enter the first array in ascending order:");
    int[] a = ReadArrayOfSize("a", n);
    Console.WriteLine("Enter the second array in ascending order:");
    int[] b = ReadArrayOfSize("b", n);

    int[] merged = new int[2 * n];
    int i = 0, j = 0, k = 0;

    while (i < n && j < n)
    {
        if (a[i] <= b[j])
            merged[k++] = a[i++];
        else
            merged[k++] = b[j++];
    }
    while (i < n) merged[k++] = a[i++];
    while (j < n) merged[k++] = b[j++];

    Console.WriteLine("Merged array:");
    for (int x = 0; x < merged.Length; x++)
    {
        Console.Write(merged[x] + " ");
    }
    Console.WriteLine();
}

// 22- Frequency of each element
static void Task22()
{
    int[] arr = ReadArray("array");
    bool[] counted = new bool[arr.Length];

    for (int i = 0; i < arr.Length; i++)
    {
        if (counted[i]) continue;

        int count = 1;
        for (int j = i + 1; j < arr.Length; j++)
        {
            if (arr[j] == arr[i])
            {
                count++;
                counted[j] = true;
            }
        }
        Console.WriteLine($"{arr[i]} occurs {count} time(s)");
    }
}

// 23- Maximum and minimum element in an array
static void Task23()
{
    int[] arr = ReadArray("array");

    int max = arr[0];
    int min = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > max) max = arr[i];
        if (arr[i] < min) min = arr[i];
    }

    Console.WriteLine("Maximum element = " + max);
    Console.WriteLine("Minimum element = " + min);
}

// 24- Second largest element in an array
static void Task24()
{
    int[] arr = ReadArray("array");

    int largest = arr[0];
    int? second = null;

    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] > largest)
        {
            second = largest;
            largest = arr[i];
        }
        else if (arr[i] < largest && (second == null || arr[i] > second))
        {
            second = arr[i];
        }
    }

    if (second == null)
        Console.WriteLine("There is no second largest element.");
    else
        Console.WriteLine("Second largest element = " + second);
}

// 25- Longest distance (number of cells in between) between two equal cells
static void Task25()
{
    int[] arr = ReadArray("array");

    int longest = -1;
    for (int i = 0; i < arr.Length; i++)
    {
        for (int j = i + 1; j < arr.Length; j++)
        {
            if (arr[i] == arr[j])
            {
                int distance = j - i - 1;   // cells between the two equal cells
                if (distance > longest) longest = distance;
            }
        }
    }

    if (longest == -1)
        Console.WriteLine("There are no two equal cells.");
    else
        Console.WriteLine("The longest distance = " + longest);
}

// 26- Reverse the order of words
static void Task26()
{
    Console.Write("Enter words separated by spaces: ");
    string[] words = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    Array.Reverse(words);
    Console.WriteLine(string.Join(" ", words));
}

// 27- Copy a 2D array into another 2D array and print the second one
static void Task27()
{
    int rows = ReadInt("Enter number of rows: ");
    int cols = ReadInt("Enter number of columns: ");

    int[,] first = new int[rows, cols];
    int[,] second = new int[rows, cols];

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            first[r, c] = ReadInt($"first[{r},{c}] = ");
        }
    }

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            second[r, c] = first[r, c];
        }
    }

    Console.WriteLine("Second array:");
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            Console.Write(second[r, c] + " ");
        }
        Console.WriteLine();
    }
}

// 28- Print a one-dimensional array in reverse order
static void Task28()
{
    int[] arr = ReadArray("array");

    for (int i = arr.Length - 1; i >= 0; i--)
    {
        Console.Write(arr[i] + " ");
    }
    Console.WriteLine();
}
