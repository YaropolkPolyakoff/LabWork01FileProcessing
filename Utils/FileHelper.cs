using System;
using System.Collections.Generic;
using System.IO;
using ZooTicketSystem.Models;

namespace ZooTicketSystem.Utils
{
    public class FileHelper
    {
        private static string[] AcquireTextContent(string location)
        {
            // Файл читается в кодировке UTF-8 для корректной обработки кириллицы.
            return (File.ReadAllLines(location, System.Text.Encoding.UTF8));
        }

        private static bool ShouldProcessTextLine(string input)
        {
            string clean = input.Trim();
            // Пустые строки и строки, начинающиеся с '#', считаются комментариями и пропускаются.
            return (clean.Length > 0 && !clean.StartsWith("#"));
        }

        private static Animal ParsePipeDelimitedAnimal(string input)
        {
            // Поля записи разделяются символом '|' в порядке: имя, вид, среда, описание, возраст.
            string[] parts = input.Split('|');
            if (parts.Length < 5)
                throw (new FormatException("Не все поля присутствуют: " + input));

            return (new Animal(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), parts[3].Trim(), int.Parse(parts[4].Trim())));
        }

        public static List<Animal> ReadAnimalsFromFile(string filePath)
        {
            List<Animal> animals = new List<Animal>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл с животными не найден: " + filePath);
            }

            try
            {
                string[] contentLines = AcquireTextContent(filePath);

                foreach (string rawLine in contentLines)
                {
                    if (!ShouldProcessTextLine(rawLine))
                    {
                        continue;
                    }

                        try
                        {
                            Animal parsedAnimal = ParsePipeDelimitedAnimal(rawLine.Trim());
                            animals.Add(parsedAnimal);
                        }

                        catch (FormatException formatEx)
                        {
                        throw new FormatException("Ошибка формата строки в файле животных: " + formatEx.Message, formatEx);
                        }
                    }
                }

            catch (IOException ioEx)
            {
                throw (new IOException("Ошибка чтения файла: " + ioEx.Message, ioEx));
            }
            return animals;
            }
        public static List<Animal> LoadAnimalsByType(string listType)
        {
            List<Animal> animals = new List<Animal>();

            string normalizedType = (listType ?? "").Trim().ToLower();

            if (normalizedType == "zoo" || normalizedType == "full" || normalizedType == "зоопарк")
            {
                string filePath = "animals.txt";

                if (!File.Exists(filePath))
                {
                    // При отсутствии файла animals.txt используется встроенный список по умолчанию.
                    return GetDefaultAnimals();
                }

                try
                {
                    animals = ReadAnimalsFromFile(filePath);
                }
                catch (Exception ex)
                {
                    // При любой ошибке чтения файла выполняется откат на стандартный список животных.
                    return GetDefaultAnimals();
                }
            }
            else
            {
                animals = GetDefaultAnimals();
            }

            return animals;
        }

        private static List<Animal> GetDefaultAnimals()
        {
            List<Animal> animals = new List<Animal>();
            animals.Add(new Animal("Лев Симба", "Лев африканский", "Саванна", "Царь зверей", 5));
            animals.Add(new Animal("Слон Дамбо", "Слон индийский", "Тропический лес", "Умный гигант", 12));
            animals.Add(new Animal("Пингвин Коля", "Пингвин императорский", "Антарктида", "Смешной птиц", 3));
            return animals;
        }
        public static void WriteOutputToFile(string filePath, string content)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым или состоять только из пробелов.", nameof(filePath));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content), "Содержимое для записи не может быть ничто.");
            }

            try
            {
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // FileMode.Create перезаписывает файл, если он уже существует.
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(fs, System.Text.Encoding.UTF8))
                {
                    writer.Write(content);
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
