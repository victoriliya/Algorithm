// See https://aka.ms/new-console-template for more information


int inp = 7735;
int inp2 = 121;

/*var result = ReverseNum(inp);
var result2 = ReverseNum(inp2);
Console.WriteLine(result);
Console.WriteLine(result2);*/

var result3 = IsPelindrom(inp2);
Console.WriteLine(result3);

bool ReverseNum (int input)
{
    int rev = 0;
    int count = CountNum(input);
    int hun = 10;
    int inin = input;

    
    for(int i = 0; i < count; i++)
    {
        int rem = input % hun;
        input = input / 10;

        if (rev > 0)
        {
            rev = rev * 10;
        }

        rev += rem;
    }

    return inin == rev;
}

int CountNum(int input)
{
    int count = 0;
    while(input > 0)
    {
        input = input / 10;
        count++;
    }

    return count;
}

bool IsPelindrom(int n)
{
    int reverseNum = 0;
    int tmp = n;

    while(n > 0 )
    {
        int g = n % 10;
        n = n / 10;

        reverseNum *= 10;
        reverseNum += g;
    }
    return tmp == reverseNum;
}
