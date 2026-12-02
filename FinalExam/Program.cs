//Question1();
//Question2();
//Question3();
//Question4();
//Question5();
//Question6();
//Question7();
//Question8();
//Question9();
//Question10();
Question11();

static void Question1()
{
    Console.WriteLine("Welcome to CSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress.\"");
    Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
    
    Console.WriteLine("Item: "+ itemName);
    Console.WriteLine("Quantity: "+ quantity);
    Console.WriteLine("Price: "+ price);
    Console.WriteLine("In Stock: "+ inStock);


}

static void Question3()
{
    Console.Write("What is your name? ");
    string name = Console.ReadLine();
    Console.Write("How old are you? ");
    string ageInput = Console.ReadLine();
    int nextYearAge = int.Parse(ageInput) + 1;
    Console.WriteLine("Hello, " + name + "! Next year you will be " + nextYearAge + ".");
}

static void Question4()
{
    Console.Write("First whole number: ");
    string firstNumberInput = Console.ReadLine();
    int firstNumber = int.Parse(firstNumberInput);
    Console.Write("Second whole number: ");
    string secondNumberInput = Console.ReadLine();
    int secondNumber = int.Parse(secondNumberInput);
    int plus = firstNumber + secondNumber;
    int minus = firstNumber - secondNumber;
    int times = firstNumber * secondNumber;
    int divide = firstNumber / secondNumber;
    int remainder = firstNumber % secondNumber;
    Console.WriteLine(firstNumber + " + " + secondNumber + " = " + plus);
    Console.WriteLine(firstNumber + " - " + secondNumber + " = " + minus);
    Console.WriteLine(firstNumber + " * " + secondNumber + " = " + times);
    Console.WriteLine(firstNumber + " / " + secondNumber + " = " + divide);
    Console.WriteLine(firstNumber + " % " + secondNumber + " = " + remainder);
}

static void Question5()
{
    Console.Write("Radius of a circle: ");
    string radiusInput = Console.ReadLine();
    double radius = double.Parse(radiusInput);
    double area = Math.PI * Math.Pow(radius, 2);
    double roundedArea = Math.Round(area, 2);
    Console.WriteLine("Area : " + roundedArea);
}

static void Question6()
{
    Console.Write("Enter your score: ");
    string scoreInput = Console.ReadLine();
    int score = int.Parse(scoreInput);
    if(score >= 90)
    {
        Console.WriteLine("Your grade is A.");
    }
    else
        {
            if(score >= 80)
            {
                Console.WriteLine("Your grade is B.");
            }
            else
        {
            if(score >= 70)
            {
                Console.WriteLine("Your grade is C.");
            }
            else
            if(score >= 60)
                {
                    Console.WriteLine("Your grade is D.");
                }
                else
                {
                    Console.WriteLine("Your grade is F.");
                }
        }
        }
    
}

static void Question7()
{
    Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());
    if(age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You pay the regular ticket price.");
    }
    if(age < 12 || age >= 65)
    {
        Console.WriteLine("You are not a teenager.");
        Console.WriteLine("You get the discount ticket price.");
    }
}


static void Question8()
{
    Console.Write("Enter the magic word: ");
    string input = Console.ReadLine();
    string magicWord = "please";
    int attempts = 1;
    while(input != magicWord)
    {
        Console.Write("Try Again: ");
        input = Console.ReadLine();
        attempts ++;
    }
    Console.WriteLine("Correct! It took you " + attempts + " attempts.");
}

static void Question9()
{
    Console.Write("Enter a positive whole number: ");
    int positiveNumber = Convert.ToInt32(Console.ReadLine());
    int sum = 0;
    for(int i = 1; i <= positiveNumber; i++)
    {
        sum += i;
    }
    Console.WriteLine("The sum of numbers from 1 to " + positiveNumber + " is " + sum);
}

static void Question10()
{
    char yesOrNo;
    do
    {
        Console.Write("Enter a number: ");
    double num = Convert.ToDouble(Console.ReadLine());
    double doubled = num * 2;
    Console.WriteLine(num + " doubled is " + doubled);
    Console.Write("Go again? (y/n): ");
    yesOrNo = Convert.ToChar(Console.ReadLine());
    } while(yesOrNo == 'y');

}

static void Question11()
{
    Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());
    for (int i = 1; i <= rows; i++)
    {
        for(int star = 1; star <= i; star++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
}