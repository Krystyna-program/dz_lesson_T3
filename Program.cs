//19 Найдите количество вхождения 'aba' в строку.
//string text = "I'm aba watching aba yotube aba";
//string str = "aba";
//int count = 0;
//int index = 0;

//while ((index = text.IndexOf(str, index)) != -1)
//{
//    count++;
//    index += str.Length;  
//}
//Console.WriteLine($"Text: {text}");
//Console.WriteLine($"Quantity: {count}");

// 20 Удалить в строке все лишние пробелы, то есть серии подряд идущих пробелов заменить на одиночные пробелы.
// Крайние пробелы в строке удалить.
//string text = "   hello   world    ";
//Console.WriteLine($"{text}");
//text = text.Trim();

//string result = "";
//bool space = false;

//foreach (char c in text)
//{
//    if (c == ' ')
//    {
//        if (!space)
//            result += c;

//        space = true;
//    }
//    else
//    {
//        result += c;
//        space = false;
//    }
//}
//Console.WriteLine($"{result}");

// 21 Дана строка, состоящая из слов, разделенных символами, которые перечислены во второй строке. Показать все слова.
//string text = "apple,raspberry;strawberry:peach!banana";
//Console.WriteLine($"{text}");
//for (int i = 0; i < text.Length; i++)
//{
//    if (text[i] == ',' || text[i] == ';' || text[i] == ':' || text[i] == '!')
//    {
//        text = text.Replace(text[i], ' ');
//    }
//}
//Console.WriteLine($"Result: {text}");

// 22 Дан текст. Найдите наибольшее количество идущих подряд цифр.
//string text = "222 3333 5555555555";
//Console.WriteLine($"Numbers: {text}");
//int count = 0;
//for (int i = 0; i < text.Length; i++)
//{
//    count++;
//    if (text[i] == ' ')
//    {
//        count = 0;
//    }
//}
//Console.WriteLine($"Quantity: {count}");

// 23 Дан текст. Найти сумму имеющихся в нем цифр.
//string text = "222 3333 5555555555";
//Console.WriteLine($"Numbers: {text}");
//int sum = 0;
//foreach (char c in text)
//{
//    if (Char.IsDigit(c))
//    {
//        sum += c - '0';
//    }
//}
//Console.WriteLine($"Sum: {sum}");

// 24 Дан текст. Найти слова, состоящие из цифр, и сумму чисел, которые образуют эти слова.
string text = "raspberry 3333 hello 22 world 500";
Console.WriteLine($"Text: {text}");
string[] words = text.Split(' ');
int sum = 0;
foreach (string word in words)
{
    if (word.All(char.IsDigit))
    {
        sum += int.Parse(word);
        Console.WriteLine($"Found: {word}");
    }
}
Console.WriteLine($"Sum: {sum}");
Console.ReadKey();