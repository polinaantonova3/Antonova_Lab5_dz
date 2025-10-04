//#1
Console.WriteLine("Ответ на 1 вопрос: Ничего");
Console.WriteLine("Ответ на 2 вопрос: void ShowWelcomeMessage()");
Console.WriteLine("Ответ на 3 вопрос: Метод вызовет ошибку компиляции");
Console.WriteLine("Ответ на 4 вопрос: void PrintNumber(int number)");
Console.WriteLine("Ответ на 5 вопрос: PrintMessage('Hello, World!')");
//#2
void GreetUser(string name)
{
    Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
}
Console.Write("Введите ваше имя: ");
string name = Console.ReadLine();
GreetUser(name);
//#3
double AddNumbers(double x, double y)
{
    return x + y;
}
Console.Write("Введите первое число: ");
double x = double.Parse(Console.ReadLine());
Console.Write("Введите второе число: ");
double y = double.Parse(Console.ReadLine());
Console.Write("Сумма чисел: ");
Console.WriteLine(AddNumbers(x, y));
//#4
bool IsEven(double a)
{
    if (a % 2 == 0)
    {
        return true;
    }
    return false;
}
Console.Write("Введите число: ");
double a = double.Parse(Console.ReadLine());
Console.Write("Число чётное? ");
Console.WriteLine(IsEven(a));
//#5
int FindMax(int[] b)
{
    int maxel = 0;
    foreach (int i in b)
    {
        if (i > maxel)
        {
            maxel = i;
        }
    }
    return maxel;
}
int[] b = [1, 4, 2, 6, 99, 44, 22, 12, 78, 2, 9];
Console.Write("Наибольшее значение: ");
Console.WriteLine(FindMax(b));
//#6
void ConvertCelsiusToFahrenheit(double c)
{
    Console.WriteLine($"F = {(c * 9 / 5) + 32}");
}
Console.Write("Введите число градусов Цельсия: ");
double c = double.Parse(Console.ReadLine());
ConvertCelsiusToFahrenheit(c);
//#7
int CountVowels(string n)
{
    char[] letter = ['a', 'e', 'i', 'o', 'u'];
    int count = 0;
    foreach (char s in n)
    {
        foreach (char c in letter)
        {
            if (c == s)
            {
                count++;
            }
        }
    }
    return count;
}
Console.Write("Введите строку на английском языке: ");
string n = Console.ReadLine().ToLower();
Console.Write("Количество гласных букв: ");
Console.WriteLine(CountVowels(n));
//#8
void GeneratePassword(int length)
{
    string symbols = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    int index = 0;
    string result = "";
    Random random = new Random();
    for (int i = 0; i < length; i++)
    {
        index = random.Next(symbols.Length);
        result += symbols[index];
    }
    Console.WriteLine(result);
}
Console.Write("Введите длину пароля: ");
int length = int.Parse(Console.ReadLine());
Console.Write("Пароль: ");
GeneratePassword(length);
//#9
bool IsPalindrome(string text)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] != text[text.Length - 1 - i])
        {
            return false;
        }
    }
    return true;
}
Console.Write("Введите строку: ");
string text = Console.ReadLine().ToLower();
Console.Write("Строка является палиндромом? ");
Console.WriteLine(IsPalindrome(text));
//#10
void ReverseArray(string[] massiv)
{
    string[] strings = new string[massiv.Length];
    for (int i = 0; i < massiv.Length; i++)
    {
        strings[i] = massiv[massiv.Length - 1 - i];
    }
    foreach (string i in strings)
    {
        Console.Write($"{i} ");
    }
}
string[] massiv = ["Math", "Chemistry", "History", "English"];
ReverseArray(massiv);
//#11
double Suma(double number1, double number2)
{
    return number1 + number2;
}
double Difference(double number1, double number2)
{
    return number1 - number2;
}
double Multiply(double number1, double number2)
{
    return number1 * number2;
}
double Divide(double number1, double number2)
{
    return number1 / number2;
}
Console.WriteLine("Выберите операцию:");
Console.WriteLine("1. Сложение");
Console.WriteLine("2. Вычитание");
Console.WriteLine("3. Умножение");
Console.WriteLine("4. Деление");
Console.Write("Введите порядковый номер операции (1-4): ");
int input = int.Parse(Console.ReadLine());
Console.Write("Введите первое число: ");
double number1 = double.Parse(Console.ReadLine());
Console.Write("Введите второе число: ");
double number2 = double.Parse(Console.ReadLine());
switch (input)
{
    case 1:
        Console.Write("Сумма чисел: ");
        Console.WriteLine(Suma(number1, number2));
        break;
    case 2:
        Console.Write("Вычитание чисел: ");
        Console.WriteLine(Difference(number1, number2));
        break;
    case 3:
        Console.Write("Умножение чисел: ");
        Console.WriteLine(Multiply(number1, number2));
        break;
    case 4:
        Console.Write("Деление чисел: ");
        Console.WriteLine(Divide(number1, number2));
        break;
    default:
        Console.WriteLine("Нет такого порядкового номера операции");
        break;
}
//#12
bool IsPrime(double n)
{
    if (n < 2) { return false; }
    if (n == 2) { return true; }
    if (n % 2 == 0) { return false; }
    for (int i = 3; i <= Math.Sqrt(n); i++)
    {
        if (n % i == 0) { return false; }
    }
    return true;
}
void PrintPrimesUpTo(double n)
{
    for (int i = 0; i <= n; i++)
    {
        if (IsPrime(i))
        {
            Console.Write($"{i} ");
        }
    }
}
Console.Write("Введите число: ");
double n1 = double.Parse(Console.ReadLine());
Console.WriteLine($"Простые числа до {n1}:");
PrintPrimesUpTo(n1);