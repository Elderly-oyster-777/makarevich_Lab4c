using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleAppRider
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Шаг 5. Массивы ===");

            int[] numbers = [1, 2, 3, 5];

            Console.WriteLine($"numbers[3] = {numbers[3]}");
            var n = numbers[1];
            Console.WriteLine($"n = {n}");

            numbers[1] = 505;
            Console.WriteLine($"numbers[1] после изменения = {numbers[1]}");

            Console.WriteLine($"Длина массива: {numbers.Length}");

            Console.WriteLine($"Последний элемент: {numbers[numbers.Length - 1]}");
            Console.WriteLine($"Предпоследний элемент: {numbers[numbers.Length - 2]}");

            Console.WriteLine($"Последний элемент (^1): {numbers[^1]}");
            Console.WriteLine($"Предпоследний элемент (^2): {numbers[^2]}");
            Console.WriteLine($"Третий с конца (^3): {numbers[^3]}");

            Console.WriteLine("\n--- Перебор массива foreach ---");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\n--- Перебор массива for ---");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("\n--- Изменение элементов в цикле for ---");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = numbers[i] * 2;
                Console.WriteLine(numbers[i]);
            }

            Console.WriteLine("\n--- Перебор массива while ---");
            int index = 0;
            while (index < numbers.Length)
            {
                Console.WriteLine(numbers[index]);
                index++;
            }

            Console.WriteLine("\n--- Многомерные массивы ---");

            int[] oneDimensional = [1, 2, 3, 4, 5];

            int[,] twoDimensional =
            {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };

            Console.WriteLine("Одномерный массив:");
            foreach (int num in oneDimensional)
            {
                Console.Write($"{num} ");
            }

            Console.WriteLine("\n\nДвумерный массив:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"{twoDimensional[i, j]} ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n--- Массивы разных типов (object[]) ---");
            object[] mixedArray = ["Hello", 42, 3.14, true];
            foreach (object item in mixedArray)
            {
                Console.WriteLine($"{item} (тип: {item.GetType()})");
            }

            Console.WriteLine("\n=== Шаг 6. Задачи с массивами ===");

            Console.WriteLine("\n--- Задача: Количество положительных чисел ---");
            int[] numbersArray = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

            int positiveCount = 0;
            foreach (int number in numbersArray)
            {
                if (number > 0)
                    positiveCount++;
            }
            Console.WriteLine($"Число элементов больше нуля (foreach): {positiveCount}");

            positiveCount = 0;
            for (int i = 0; i < numbersArray.Length; i++)
            {
                if (numbersArray[i] > 0)
                    positiveCount++;
            }
            Console.WriteLine($"Число элементов больше нуля (for): {positiveCount}");

            positiveCount = 0;
            int counter = 0;
            while (counter < numbersArray.Length)
            {
                if (numbersArray[counter] > 0)
                    positiveCount++;
                counter++;
            }
            Console.WriteLine($"Число элементов больше нуля (while): {positiveCount}");

            Console.WriteLine("\n--- Задача: Инверсия массива ---");
            int[] originalArray = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

            Console.WriteLine("Исходный массив:");
            foreach (int num in originalArray)
            {
                Console.Write($"{num} \t");
            }

            int[] invertedArray = (int[])originalArray.Clone();
            int length = invertedArray.Length;
            int middle = length / 2;
            int temp;

            for (int i = 0; i < middle; i++)
            {
                temp = invertedArray[i];
                invertedArray[i] = invertedArray[length - i - 1];
                invertedArray[length - i - 1] = temp;
            }

            Console.WriteLine("\nИнвертированный массив:");
            foreach (int num in invertedArray)
            {
                Console.Write($"{num} \t");
            }

            Console.WriteLine("\n\n--- Задача: Сортировка массива ---");
            int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];

            Console.WriteLine("Исходный массив:");
            foreach (int num in nums)
            {
                Console.Write($"{num} ");
            }

            for (int i = 0; i < nums.Length - 1; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] > nums[j])
                    {
                        temp = nums[i];
                        nums[i] = nums[j];
                        nums[j] = temp;
                    }
                }
            }

            Console.WriteLine("\nОтсортированный массив:");
            foreach (int num in nums)
            {
                Console.Write($"{num} ");
            }

            Console.WriteLine("\n\n=== Шаг 7. Списки ===");

            List<string> people = [];
            List<string> students = ["Иван", "Игорь", "Александр"];

            var yourStudents = new List<string>(students);

            List<string> largeList = new(10);

            Console.WriteLine("\n--- Работа со списками ---");

            List<string> studentList = ["Билли", "Игорь", "Степан"];
            string firstStudent = studentList[0];
            Console.WriteLine($"Первый студент: {firstStudent}");

            studentList[0] = "Богдан";
            Console.WriteLine($"Первый студент после изменения: {studentList[0]}");

            Console.WriteLine($"Количество студентов: {studentList.Count}");

            Console.WriteLine("\nВсе студенты:");
            foreach (var person in studentList)
            {
                Console.WriteLine(person);
            }

            Console.WriteLine("\n--- Добавление элементов в список ---");
            studentList.Add("Van");
            studentList.AddRange(new[] { "Антон", "Денис" });
            studentList.Insert(1, "Кирилл");
            studentList.InsertRange(2, new[] { "Mike", "Kate" });

            Console.WriteLine("Список после добавления элементов:");
            foreach (var person in studentList)
            {
                Console.WriteLine(person);
            }

            Console.WriteLine("\n--- Удаление элементов из списка ---");
            var peopleList = new List<string> { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };

            Console.WriteLine("Исходный список:");
            foreach (var person in peopleList)
            {
                Console.Write($"{person} ");
            }

            peopleList.RemoveAt(1); 
            peopleList.Remove("Tom");

            Console.WriteLine("\nСписок после удаления:");
            foreach (var person in peopleList)
            {
                Console.Write($"{person} ");
            }

            Console.WriteLine("\n\n" + new string('=', 50));
            Console.WriteLine("САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ");
            Console.WriteLine(new string('=', 50));

            Task1_CreateArray();
            Task2_PlayerScores();
            Task3_MaxElement();
            Task4_EvenOddCount();
            Task5_FastestTime();
            Task6_WinsLosses();
            Task7_AverageScore();
            Task8_PotionReplacement();
            Task9_MassEffect();
        }

        static void Task1_CreateArray()
        {
            Console.WriteLine("\n--- Задание 1. Создание массива ---");

            string[] items = ["sword", "shield", "potion", "sword", "potion", "potion"];

            Console.WriteLine("Массив предметов:");
            foreach (string item in items)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        static void Task2_PlayerScores()
        {
            Console.WriteLine("\n--- Задание 2. Подсчет очков игроков ---");

            int[] scores = [10, 20, 15, 30, 25];
            int totalScore = 0;

            foreach (int score in scores)
            {
                totalScore += score;
            }

            Console.WriteLine($"Общее количество очков: {totalScore}");
        }

        static void Task3_MaxElement()
        {
            Console.WriteLine("\n--- Задание 3. Поиск максимального элемента ---");

            int[] numbers = [1, 3, 7, 2, 5];
            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            Console.WriteLine($"Максимальный элемент: {max}");
        }

        static void Task4_EvenOddCount()
        {
            Console.WriteLine("\n--- Задание 4. Подсчет четных и нечетных чисел ---");

            int[] numbers = [1, 2, 3, 4, 5];
            int evenCount = 0;
            int oddCount = 0;

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine($"Четных чисел: {evenCount}");
            Console.WriteLine($"Нечетных чисел: {oddCount}");
        }

        static void Task5_FastestTime()
        {
            Console.WriteLine("\n--- Задание 5. Поиск самого быстрого времени ---");

            int[] times = [120, 95, 110, 105, 100];
            int fastestTime = times[0];

            for (int i = 1; i < times.Length; i++)
            {
                if (times[i] < fastestTime)
                {
                    fastestTime = times[i];
                }
            }

            Console.WriteLine($"Самое быстрое время: {fastestTime} секунд");
        }

        static void Task6_WinsLosses()
        {
            Console.WriteLine("\n--- Задание 6. Подсчет побед и поражений ---");

            string[] results = ["win", "loss", "win", "win", "loss"];
            int winCount = 0;
            int lossCount = 0;

            foreach (string result in results)
            {
                if (result.ToLower() == "win")
                    winCount++;
                else if (result.ToLower() == "loss")
                    lossCount++;
            }

            Console.WriteLine($"Побед: {winCount}");
            Console.WriteLine($"Поражений: {lossCount}");
        }
        static void Task7_AverageScore()
        {
            Console.WriteLine("\n--- Задание 7. Среднее количество очков ---");

            int[] scores = [15, 20, 25, 30, 10];
            int total = 0;

            foreach (int score in scores)
            {
                total += score;
            }

            double average = (double)total / scores.Length;
            Console.WriteLine($"Среднее количество очков: {average}");
        }

        static void Task8_PotionReplacement()
        {
            Console.WriteLine("\n--- Задание 8. Замена зелья у Геральта ---");

            List<string> inventory = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];

            Console.WriteLine("Исходный инвентарь:");
            foreach (string item in inventory)
            {
                Console.Write($"{item} ");
            }

            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i] == "Ласточка")
                {
                    inventory[i] = "Кошка";
                }
            }

            Console.WriteLine("\nИнвентарь после замены:");
            foreach (string item in inventory)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        static void Task9_MassEffect()
        {
            Console.WriteLine("\n--- Задание 9. Mass Effect 2: Последняя миссия ---");

            List<string> companions = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            List<string> roles = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];

            Console.WriteLine("Распределение ролей:");
            for (int i = 0; i < companions.Count; i++)
            {
                Console.WriteLine($"{roles[i]}: {companions[i]}");
            }
        }
    }
}
