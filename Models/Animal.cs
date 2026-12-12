using System;

namespace ZooTicketSystem.Models
{
    public class Animal
    {
        public string Name { get; private set; }
        public string Species { get; private set; }
        public string Habitat { get; private set; }
        public string Description { get; private set; }
        public int Age { get; private set; }

        public Animal(string name, string species, string habitat, string description, int age)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя животного не может быть пустым");
            }
            
            if (string.IsNullOrWhiteSpace(species))
            {
                throw new ArgumentException("Вид животного не может быть пустым");
            }
            
            if (age < 0)
            {
                throw new ArgumentException("Возраст животного не может быть отрицательным");
            }

            Name = name;
            Species = species;
            // При отсутствии среды обитания подставляется текст-заглушка вместо null.
            Habitat = habitat ?? "Не указано";
            // При отсутствии описания подставляется текст-заглушка вместо null.
            Description = description ?? "Описание отсутствует";
            Age = age;
        }

        public override string ToString()
        {
            return $"Животное: {Name}\n" +
                   $"  Вид: {Species}\n" +
                   $"  Возраст: {Age} лет\n" +
                   $"  Среда обитания: {Habitat}\n" +
                   $"  Описание: {Description}";
        }
    }
}

