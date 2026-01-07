// See https://aka.ms/new-console-template for more information


// ----------> FIRST APP <-----------
// Console.Write("Enter Your number: ");
// int number = int.Parse(Console.ReadLine());
//
// string binary =  ConvertToBinary(number);
//
// Console.WriteLine(binary);


// -----------> SECOND APP <------------
// Console.Write("Insert your Binary: ");
// string input = Console.ReadLine();
//
// int number = ConvertToDecimal(input);
// Console.WriteLine($"The number is: {number}");
// Console.WriteLine($"The factorial is: {CalculateFactorial(number)}");

// -----------> Third App <--------

DrawTable();
static string ConvertToBinary(int number)
{
    if (number == 0)
    {
        return "0";
    }
    
    string output = "";
    while (number > 0)
    {
        int remainder = number % 2;
        output = remainder + output;
        number /= 2;
    }
    
    return output;
}

static int ConvertToDecimal(string binary)
{
    if (binary.Length == 1 && binary[0] == '0')
    {
        return 0;
    }

    int sum = 0;
    for (int i = 0; i < binary.Length; i++)
    {
        if (binary[i] == '1')
        {
            int power = binary.Length - 1 - i; // Read from right to left
            double powered = Math.Pow(2, power);
            sum += (int)powered;
        }
    }
    
    return sum;
}

static int CalculateFactorial(int input)
{
    int sum = 1;
    while (input > 0)
    {
        sum *= input;
        input--;
    }
    
    return sum;
}

static void DrawTable()
{
    int[,] grid = new int[10, 10];
    
    for (int row = 0; row < 10; row++)
    {
        for (int col = 0; col < 10; col++)
        {
            grid[row, col] = (row + 1) * (col + 1);
        }
    }
    
    int[,] tableWithSums = AddSums(grid);
    
    for (int row = 0; row < tableWithSums.GetLength(0); row++)
    {
        for (int col = 0; col < tableWithSums.GetLength(1); col++)
        {
            Console.Write($"{tableWithSums[row, col],6}");
        }
        Console.WriteLine();
    }
}

static int[,] AddSums(int[,] inputGrid)
{
    int rows = inputGrid.GetLength(0);
    int cols = inputGrid.GetLength(1);
    
    int[,] result = new int[rows + 1, cols + 1];
    
    for (int row = 0; row < rows; row++)
    {
        for (int col = 0; col < cols; col++)
        {
            result[row, col] = inputGrid[row, col];
        }
    }
    
    for (int row = 0; row < rows; row++)
    {
        int rowSum = 0;
        for (int col = 0; col < cols; col++)
        {
            rowSum += result[row, col];
        }
        result[row, cols] = rowSum;
    }
    
    for (int col = 0; col < cols; col++)
    {
        int colSum = 0;
        for (int row = 0; row < rows; row++)
        {
            colSum += result[row, col];
        }
        result[rows, col] = colSum;
    }
    
    int totalSum = 0;
    for (int row = 0; row < rows; row++)
    {
        totalSum += result[row, cols];
    }
    result[rows, cols] = totalSum;
    
    return result;
}

