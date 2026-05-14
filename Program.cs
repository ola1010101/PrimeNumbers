using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimeNumbers
{
    internal class Program

    { ///001
        static string GetPrimeNumbersSieve(int endNumber)
        {
            if (endNumber < 2) return "2";

            bool[] isPrime = new bool[endNumber + 1];
            for (int i = 2; i <= endNumber; i++)
            {
                isPrime[i] = true;

            }

            for (int i = 2; i * i <= endNumber; i++)
            {

                if (isPrime[i])
                {
                    for (int j = i * i; j <= endNumber; j += i)
                    {
                        isPrime[j] = false;
                    }
                }
            }

            string result = "";
            for (int i = 2; i <= endNumber; i++)
            {
                if (isPrime[i])
                {
                    result += i + " ";
                }
            }

            return result.Trim();
        }


        ///002
        static int FindMaxNumberFromArgs(string[] args)
        {
            int max = 0;
            foreach (string arg in args)
            {
                int number;
                if (int.TryParse(arg, out number))
                {
                    if (number > max)
                        max = number; 
                }
               
            }
            return max;
        }
        ///003
        static int FindMaxNumberFromAllInputFiles()
        {
            int maxNumber = 0;
            string[] allFiles = Directory.GetFiles(".", "input*.txt");

            foreach (string file in allFiles)
            {
                string content = File.ReadAllText(file);
                string[] numbers = content.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string num in numbers)
                {
                    int number;
                    if (int.TryParse(num, out number))
                    {
                        if (number > maxNumber)
                            maxNumber = number;
                    }
                }
            }

            return maxNumber;}
        

        static string GetNextInputFileName()
        {
            int index = 0;
            while (File.Exists($"input{index}.txt"))
            {
                index++;
            }
            return $"input{index}.txt";
        }

        static void Main(string[] args)
        {
            Console.WriteLine("\t\tпоиск простых чисел\t\t\n");

            if (args.Length < 1){
                Console.WriteLine("Ошибка: Запустите программу с числами через пробел");
                Console.ReadKey();

                return;
            }

            string numbersFromArgs = string.Join(" ", args);
            Console.WriteLine($"Аргументы командной строки: {numbersFromArgs}");

            string newInputFile = GetNextInputFileName();
            File.WriteAllText(newInputFile, numbersFromArgs);
            Console.WriteLine($"Данные сохранены в файл: {newInputFile}\n");

            int maxNumber = FindMaxNumberFromAllInputFiles();
            Console.WriteLine($"Максимальное число из всех input файлов: {maxNumber}\n");

            Console.WriteLine($"--- Вычисление простых чисел до {maxNumber} ---");

            string primes = GetPrimeNumbersSieve(maxNumber);
            File.WriteAllText("primes.txt", primes);
            Console.WriteLine($"Данные сохранены в файл: primes.txt");

            Console.WriteLine($"количество простых чисел: {primes.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length}\n");

            Console.WriteLine(" содержимое всего \n");

            Console.WriteLine("   Файлы с аргументами командной строки");
            string[] allInputFiles = Directory.GetFiles(".", "input*.txt");
            foreach (string file in allInputFiles)
            {
                string content = File.ReadAllText(file);
                Console.WriteLine($"\n{file}:");
                Console.WriteLine($"   Содержимое: {content}");

                string[] nums = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int maxInFile = 0;
                foreach (string n in nums)
                {
                    int num;
                    if (int.TryParse(n, out num) && num > maxInFile)
                        maxInFile = num;
                }
                Console.WriteLine($"   Максимальное число в файле: {maxInFile}");
            }

            Console.WriteLine("\n Файл с простыми числами ");
            if (File.Exists("primes.txt"))
            {
                string primesContent = File.ReadAllText("primes.txt");
                string[] primesArray = primesContent.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                Console.WriteLine($"\n.primes.txt:");
                Console.WriteLine($"  Содержимое: {primesContent}");
                Console.WriteLine($"  Максимальное число: {primesArray[primesArray.Length - 1]}");
                Console.WriteLine($"  Количество простых  чисел: {primesArray.Length}");
                if (primesArray.Length > 10)
                {
                    Console.WriteLine($"  Первые 10 чисел: {string.Join(" ", primesArray.Take(10))}");
                }
            }

        
            Console.ReadKey();

        }
    }
}