int[] bally = { 10, 20, 5, 15, 30, 8 };
int summa = 0;

foreach (int b in bally)
{
    summa += b;
}

Console.WriteLine("Общая сумма баллов: " + summa);


Console.WriteLine();
int[] rezult = { 60, 80, 90, 70, 100 };
int summaRez = 0;

foreach (int r in rezult)
{
    summaRez = summaRez + r;
}

double srednee = (double)summaRez / rezult.Length;

Console.WriteLine("Сумма: " + summaRez);
Console.WriteLine("Количество: " + rezult.Length);
Console.WriteLine($"Среднее значение: {srednee:F2}");


Console.WriteLine();
int[] temper = { -8, -3, -15, -1, -6 };
int min = temper[0];
int max = temper[0];

for (int i = 1; i < temper.Length; i++)
{
    if (temper[i] < min)
    {
        min = temper[i];
    }

    if (temper[i] > max)
    {
        max = temper[i];
    }
}

Console.WriteLine("Минимум: " + min);
Console.WriteLine("Максимум: " + max);


Console.WriteLine();
int[] chisla = { -3, 5, 0, 8, -2, 11, 0, -7, 4, 6 };
int plus = 0;
int minus = 0;
int nuli = 0;

foreach (int ch in chisla)
{
    if (ch > 0)
    {
        plus++;
    }
    else if (ch < 0)
    {
        minus++;
    }
    else
    {
        nuli++;
    }
}

Console.WriteLine("Положительных: " + plus);
Console.WriteLine("Отрицательных: " + minus);
Console.WriteLine("Нулей: " + nuli);


Console.WriteLine();
int[] chisla2 = { 4, 6, 7, 9, 10, 12, 13 };
int summaChet = 0;

foreach (int c in chisla2)
{
    if (c % 2 == 0)
    {
        summaChet += c;
    }
}

Console.WriteLine("Сумма чётных чисел: " + summaChet);


Console.WriteLine();
int[] chisla3 = { -7, 4, 12, -3, 0, 9, -2, 5 };
int summaPlus = 0;

foreach (int c in chisla3)
{
    if (c > 0)
    {
        summaPlus += c;
    }
}

Console.WriteLine("Сумма положительных чисел: " + summaPlus);


Console.WriteLine();
// задание А
int[] masA = { 12, -5, 8, -3, 14, -7, 2 };
int summaOtrA = 0;

foreach (int a in masA)
{
    if (a < 0)
    {
        summaOtrA += a;
    }
}

Console.WriteLine("Сумма отрицательных чисел: " + summaOtrA);


Console.WriteLine();
// задание Б
int[] masB = { 7, 12, 4, 9, 18, 21, 6, 15 };
int kolvoChetB = 0;

foreach (int a in masB)
{
    if (a % 2 == 0)
    {
        kolvoChetB++;
    }
}

Console.WriteLine("Количество чётных чисел: " + kolvoChetB);


Console.WriteLine();
// вариант 1
int[] var1 = { -4, 12, 7, -2, 15, 0, 9, -6 };
int summaPol1 = 0;

foreach (int v in var1)
{
    if (v > 0)
    {
        summaPol1 += v;
    }
}

Console.WriteLine("Сумма положительных чисел: " + summaPol1);


Console.WriteLine();
// вариант 2
int[] var2 = { 8, -3, 14, -7, 5, -2, 10, 4 };
int summaOtr2 = 0;

foreach (int v in var2)
{
    if (v < 0)
    {
        summaOtr2 += v;
    }
}

Console.WriteLine("Сумма отрицательных чисел: " + summaOtr2);