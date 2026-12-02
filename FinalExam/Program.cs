



Question1();

Question2();

Question3();

Question4();

Question5();

Question6();

Question7();

Question8();

Question9();

Question10();

Question11();

Question12();

Question13();

Question14();

//Question15();





//Question 1


static void Question1 ()
{
    Console.WriteLine("Welcome to CSCI 1250!");
    Console.WriteLine("My motto is \"Practice makes progress.\"");
    Console.WriteLine("Time to write some code.");
}




// Question 2



static void Question2()
{
    string itemName = "";
    int quantity = 0;
    double price = 0.00;
    bool inStock = true;
    itemName = "Notebook";
    quantity = 3;
    price = 2.49;
    inStock = true;
    Console.WriteLine("Item: " + itemName);
    Console.WriteLine("Quantity: " + quantity);
    Console.WriteLine("Price: " + price);
    Console.WriteLine("In stock: " + inStock);


}

//Question 3

static void Question3()
{
    Console.Write("What is your name? ");
    string name = Console.ReadLine();
    Console.Write("How old are you? ");
    int age = int.Parse(Console.ReadLine());
    age = age + 1;
    Console.WriteLine("Hello, " + name + "! Next year you will be " + age);
}

//Question 4
static void Question4()
{
    Console.Write("First whole number: ");
    int firstNumber = Convert.ToInt32(Console.ReadLine());
    Console.Write("Second whole number: ");
    int secondNumber = Convert.ToInt32(Console.ReadLine());
    int addition = firstNumber + secondNumber;
    Console.WriteLine(firstNumber + " + " + secondNumber + " = " + addition);
    int subtraction = firstNumber - secondNumber;
    Console.WriteLine(firstNumber + " - " + secondNumber + " = " + subtraction);
    int multiplication = firstNumber*secondNumber;
    Console.WriteLine(firstNumber + " * " + secondNumber + " = " + multiplication);
    int division = firstNumber / secondNumber;
    Console.WriteLine(firstNumber + " / " + secondNumber + " = " + division);
    int modulus = firstNumber%secondNumber;
    Console.WriteLine(firstNumber + " % " + secondNumber + " = " + modulus);

}

//Question 5

static void Question5()
{
    Console.Write("Radius of the circle: ");
    int radius = Convert.ToInt32(Console.ReadLine());
    double area = Math.PI*Math.Pow(radius, 2);
    Console.WriteLine("Area: " + area.ToString("F2"));
}

//Question 6

static void Question6()
{
    Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());

    if (score < 60)
    {
        Console.WriteLine("Your grade is F.");
    }
    else if ( score < 70)
    {
        Console.WriteLine("Your grade is D.");
    }
    else if ( score < 80)
    {
        Console.WriteLine("Your grade is C.");
    }
    else if ( score < 90)
    {
        Console.WriteLine("Your grade is B.");
    }
    else
    {
        Console.WriteLine("Your grade is A.");
    }
}


//Question 7

static void Question7()
{
    Console.Write("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    if (age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You pay the regular ticket price.");
    }

    if (age <= 12 || age >= 65)
    {
        Console.WriteLine("You are not a teenager.");
        Console.WriteLine("You get the discounted ticket price.");
    }
}

//Question 8

static void Question8()
{
    Console.Write("Enter the magic word: ");
    string magicWord = Console.ReadLine();

    int attempts = 1;

    while (magicWord != "please")
    {
        Console.Write("Try again: ");
        magicWord = Console.ReadLine();
        attempts = attempts + 1;

    }
    Console.WriteLine("Correct! It took you " + attempts + " attempts.");
}

//Question9

static void Question9()
{
    Console.Write("Enter a positive whole number: ");
    int numberPrompt = Convert.ToInt32(Console.ReadLine());
    int sum = 0;

    for (int i = 1; i <=numberPrompt; i++)
    {
        sum += i;
    }

    Console.WriteLine("The sum of the numbers from 1 to 10 is " + sum + " .");

}

//Question10

static void Question10()
{
    
    char response = ' ';

    do
    {
        Console.Write("Enter a number: ");
        double number = Convert.ToDouble(Console.ReadLine());
        double doubled = number*2;
        Console.WriteLine(number + " doubled is " + doubled + ".");
        Console.Write("Go again? (y/n): ");
        response = Convert.ToChar(Console.ReadLine());
        
    } while (response != 'n');

    Console.WriteLine("Goodbye!");
}


//Question 11

static void Question11()
{
    Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());

     for (int i = 1; i <= rows; i++)
        {
            
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }

}

//Question 12

static double CelsiusToFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}

static void Question12()
{
    Console.Write("Enter a temperature in Celsius: ");
    double celsius = Convert.ToDouble(Console.ReadLine());

    double fahrenheit = CelsiusToFahrenheit(celsius);

    Console.WriteLine(celsius + " Celcius is " + fahrenheit + " Fahrenheit.");
}

//Question 13

static void Question13()
{
    int[] arrayOfNumbers = new int[5];

    for (int i = 0; i < arrayOfNumbers.Length; i++)
        {
            Console.Write("Enter Number " + (i + 1) + ": ");
            arrayOfNumbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("In reverse order: ");

        for (int i = 4; i < arrayOfNumbers.Length; i--)
        {
            Console.WriteLine(arrayOfNumbers[i]);
        }
}

//Question 14

static void Question14()
{
    Console.Write("Enter a word: ");
    string word = Console.ReadLine();

    int nameLength = word.Length;
    string upperCase = word.ToUpper();
    string firstLetter = word.Substring(0,1).ToUpper();
    string lastLetter = word.Substring(8, 1);

    Console.WriteLine("Length: " + nameLength);
    Console.WriteLine("Uppercase: " + upperCase);
    Console.WriteLine("First letter: " + firstLetter);
    Console.WriteLine("Last letter: " + lastLetter);


}

//Question 15
//couldn't figure 15 out
