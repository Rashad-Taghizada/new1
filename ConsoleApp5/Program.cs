// See https://aka.ms/new-console-template for more information
void Calculate(int first, string sign, int second)
{
    switch (sign)
    {
        case "+": Console.WriteLine(first + second); break;
        case "_": Console.WriteLine(first - second); break;
        case "*": Console.WriteLine(first * second); break;
        case "/":
            if (first == 0 || second == 0)
            {
                Console.WriteLine("Xeta! Sifira bolmek olmaz");
            }
            else
            {
                Console.WriteLine(first / second);
            }
            break;
        default: Console.WriteLine("Xeta! Duzgun operatoru daxil edin"); break;
    }
}
Console.WriteLine("Birinci ededi daxil edin: ");
string inputFirst = Console.ReadLine();
if (inputFirst == "")
{
    Console.WriteLine("Xeta! Ilk eded bos ola");
    return;
}
int first = int.Parse(inputFirst);
Console.WriteLine("Emeliyyati daxil edin: ");
string sign = Console.ReadLine();
Console.WriteLine("Ikinci ededi daxil edin: ");
string inputSecond = Console.ReadLine();
if (inputSecond == "")
{
    Console.WriteLine("Xeta! Ikinci eded bos ola");
    return;
}
int second = int.Parse(inputSecond);
Calculate(first, sign, second);
