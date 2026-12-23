
  class Program
    {
        static void Main()
        {
            Magazine mag = new Magazine();
            Console.WriteLine(mag.ToShortString());

            Console.WriteLine($"Weekly: {mag[Frequency.Weekly]}");
            Console.WriteLine($"Monthly: {mag[Frequency.Monthly]}");
            Console.WriteLine($"Yearly: {mag[Frequency.Yearly]}");

            mag.Name = "Хакер";
            mag.Frequency = Frequency.Monthly;
            mag.ReleaseDate = new DateTime(2026, 12, 1);
            mag.Amount = 15000;
            mag.Articles = new Article[]
            {
        new Article(new Person("Алексей", "Смирнов", new DateTime(1995, 5, 12)), "Взлом нейросетей", 4.8)
            };

            Console.WriteLine(mag);

            mag.AddArticles(
        new Article(new Person("Мария", "Ковалёва", new DateTime(1998, 8, 20)), "C# под капотом", 5.0),
        new Article(new Person("Дмитрий", "Волков", new DateTime(1990, 2, 3)), "Будущее ИИ", 4.5)
    );
            Console.WriteLine(mag);

            Console.Write("Введите количество строк и столбцов через пробел, запятую или точку с запятой: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            int nrow = Convert.ToInt32(parts[0]);
            int ncolumn = Convert.ToInt32(parts[1]);

            Article[] arr1 = new Article[nrow * ncolumn];
            Article[,] arr2 = new Article[nrow, ncolumn];
            Article[][] arr3 = new Article[nrow][];

            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i] = new Article();
            }

            for (int i = 0; i < nrow; i++)
            {
                arr3[i] = new Article[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    arr2[i, j] = new Article();
                    arr3[i][j] = new Article();
                }
            }
            int start = Environment.TickCount;
            for (int i = 0; i < arr1.Length; i++)
            {
                arr1[i].Rate = 5.0;
            }
            int time1 = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    arr2[i, j].Rate = 5.0;
                }
            }
            int time2 = Environment.TickCount - start;

            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    arr3[i][j].Rate = 5.0;
                }
            }
            int time3 = Environment.TickCount - start;

            Console.WriteLine($"Размерность: {nrow} на {ncolumn} всего элементов: {nrow * ncolumn}");
            Console.WriteLine($"Одномерный массив: {time1} мс");
            Console.WriteLine($"Двумерный прямоугольный массив: {time2} мс");
            Console.WriteLine($"Двумерный ступенчатый массив: {time3} мс");
        }
    }

