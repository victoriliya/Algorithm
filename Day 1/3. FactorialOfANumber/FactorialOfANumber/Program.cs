// See https://aka.ms/new-console-template for more information
Console.WriteLine(Fact(5));
Console.WriteLine(RecFact(5));

int Fact(int n)
{
    int res = n;
    int i = 0;
    while(n > 1)
    {
        n--;
        res = res * n; 
    }

    return res;
}

int RecFact(int n)
{
    if(n == 0)
        return 1;

    return n * RecFact(n - 1);
}