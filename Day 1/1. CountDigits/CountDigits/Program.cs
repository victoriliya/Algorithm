// See https://aka.ms/new-console-template for more information

int inpt = 77;

int result = CountDigits(inpt);

Console.WriteLine("Result... " + result);

int CountDigits(int num)
{
    int count = 0;
    while (num > 0)
    {
        num = num / 10;
        count++;
    }
    return count;
}