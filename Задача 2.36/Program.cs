
Console.Write("Введите температуру в градусах Цельсия: ");
double x = Convert.ToDouble(Console.ReadLine());

double g;
g = ((x * 9)/5) + 32;
double r = Math.Round(g, 2);
double u;
u = x + 273.15;
double e = Math.Round(u, 2);

Console.WriteLine($"Эта же температура: \nПо Фарингейту равна {r} F. \nПо Кельвину равна {e} K.");