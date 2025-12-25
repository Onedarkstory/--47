using System;
using System.Collections.Generic;
using System.Linq;

namespace AquariumSimulation
{
   
    public class Fish
    {

        private readonly string _name;
        private int _age;
        private readonly int _maxAge;
        private int _health;

        public Fish(string name, int maxAge, int initialHealth)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя рыбы не может быть пустым");

            _name = name;
            _maxAge = maxAge > 0 ? maxAge : 1;
            _health = initialHealth > 0 ? initialHealth : 10;
            _age = 0;
        }

        public string Name => _name;
        public int Age => _age;
        public int MaxAge => _maxAge;
        public int Health => _health;
        public bool IsAlive => _health > 0 && _age <= _maxAge;

        public void AgeFish(int years)
        {
            if (!IsAlive) return;

            _age += years;

            if (_age > _maxAge / 2)
            {
                _health -= 1;
            }
        }

        public void ChangeHealth(int amount)
        {
            _health += amount;
            if (_health < 0) _health = 0;
        }

        public override string ToString()
        {
            string status = IsAlive ? "Жива" : "Мертва";
            return $"{_name} | Возраст: {_age}/{_maxAge} | Здоровье: {_health} | {status}";
        }
    }

    public class Aquarium
    {

        private readonly List<Fish> _fishes;
        private readonly int _maxCapacity;
        private int _iterationCount;

        private const int AgingPerIteration = 1;
        private const int HealthDecreaseChance = 20;
        private const int HealthDecreaseAmount = 1;

        public int MaxCapacity => _maxCapacity;
        public int CurrentFishCount => _fishes.Count;
        public int IterationCount => _iterationCount;
        public bool HasSpace => CurrentFishCount < MaxCapacity;
        public IReadOnlyList<Fish> Fishes => _fishes.AsReadOnly();

        public Aquarium(int maxCapacity)
        {
            if (maxCapacity <= 0)
                throw new ArgumentException("Вместимость аквариума должна быть положительной");

            _maxCapacity = maxCapacity;
            _fishes = new List<Fish>();
            _iterationCount = 0;
        }

        public bool AddFish(Fish fish)
        {
            if (fish == null)
                throw new ArgumentNullException(nameof(fish));

            if (!HasSpace)
            {
                Console.WriteLine($"Аквариум полон! Максимум {MaxCapacity} рыб.");
                return false;
            }

            _fishes.Add(fish);
            Console.WriteLine($"Добавлена рыба: {fish.Name}");
            return true;
        }

        public Fish RemoveFish(string fishName)
        {
            if (string.IsNullOrWhiteSpace(fishName))
                return null;

            var fish = _fishes.FirstOrDefault(f =>
                f.Name.Equals(fishName, StringComparison.OrdinalIgnoreCase));

            if (fish != null)
            {
                _fishes.Remove(fish);
                Console.WriteLine($"Рыба {fish.Name} удалена из аквариума.");
            }

            return fish;
        }

        public void ProcessIteration()
        {
            _iterationCount++;
            Console.WriteLine($"\n--- Итерация #{_iterationCount} ---");

            AgeAllFishes();
            ProcessRandomHealthChanges();
            RemoveDeadFishes();
        }

        public void DisplayStatus()
        {
            Console.WriteLine($"\n=== Статус аквариума ===");
            Console.WriteLine($"Вместимость: {CurrentFishCount}/{MaxCapacity}");
            Console.WriteLine($"Итерация: {IterationCount}");
            Console.WriteLine($"\nСписок рыб:");

            if (_fishes.Count == 0)
            {
                Console.WriteLine("Аквариум пуст.");
                return;
            }

            for (int i = 0; i < _fishes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_fishes[i]}");
            }
        }

        private void AgeAllFishes()
        {
            foreach (var fish in _fishes)
            {
                fish.AgeFish(AgingPerIteration);
            }
        }

        private void ProcessRandomHealthChanges()
        {
            var random = new Random();

            foreach (var fish in _fishes.Where(f => f.IsAlive))
            {
                if (random.Next(0, 100) < HealthDecreaseChance)
                {
                    fish.ChangeHealth(-HealthDecreaseAmount);
                    Console.WriteLine($"{fish.Name} потеряла здоровье.");
                }
            }
        }

        private void RemoveDeadFishes()
        {
            var deadFishes = _fishes.Where(f => !f.IsAlive).ToList();

            foreach (var deadFish in deadFishes)
            {
                _fishes.Remove(deadFish);
                Console.WriteLine($"Рыба {deadFish.Name} умерла и удалена.");
            }
        }
    }

    public class AquariumManager
    {
        private readonly Aquarium _aquarium;
        private bool _isRunning;

        private const string AddFishCommand = "1";
        private const string RemoveFishCommand = "2";
        private const string ProcessIterationCommand = "3";
        private const string DisplayStatusCommand = "4";
        private const string ExitCommand = "5";

        public AquariumManager(int capacity)
        {
            _aquarium = new Aquarium(capacity);
            _isRunning = true;
        }

        public void Run()
        {
            DisplayWelcomeMessage();

            while (_isRunning)
            {
                DisplayMenu();
                ProcessUserChoice();
            }

            Console.WriteLine("\nПрограмма завершена. До свидания!");
        }

        private void DisplayWelcomeMessage()
        {
            Console.WriteLine("=== Аквариум Симулятор ===");
            Console.WriteLine($"Создан аквариум вместимостью {_aquarium.MaxCapacity} рыб.");
            Console.WriteLine("Управляйте аквариумом с помощью меню ниже.\n");
        }

        private void DisplayMenu()
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine($"{AddFishCommand}. Добавить рыбу");
            Console.WriteLine($"{RemoveFishCommand}. Удалить рыбу");
            Console.WriteLine($"{ProcessIterationCommand}. Проиграть итерацию (состарить рыб)");
            Console.WriteLine($"{DisplayStatusCommand}. Показать статус аквариума");
            Console.WriteLine($"{ExitCommand}. Выйти");
            Console.Write("Выберите действие: ");
        }

        private void ProcessUserChoice()
        {
            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case AddFishCommand:
                    ProcessAddFish();
                    break;

                case RemoveFishCommand:
                    ProcessRemoveFish();
                    break;

                case ProcessIterationCommand:
                    ProcessIteration();
                    break;

                case DisplayStatusCommand:
                    DisplayStatus();
                    break;

                case ExitCommand:
                    _isRunning = false;
                    break;

                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }

        private void ProcessAddFish()
        {
            if (!_aquarium.HasSpace)
            {
                Console.WriteLine($"Аквариум полон! Максимум {_aquarium.MaxCapacity} рыб.");
                return;
            }

            Console.Write("Введите имя рыбы: ");
            string name = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            var random = new Random();
            int maxAge = random.Next(5, 15);
            int initialHealth = random.Next(8, 15);

            try
            {
                var fish = new Fish(name, maxAge, initialHealth);
                _aquarium.AddFish(fish);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private void ProcessRemoveFish()
        {
            if (_aquarium.CurrentFishCount == 0)
            {
                Console.WriteLine("Аквариум пуст.");
                return;
            }

            Console.Write("Введите имя рыбы для удаления: ");
            string name = Console.ReadLine()?.Trim();

            var removedFish = _aquarium.RemoveFish(name);

            if (removedFish == null)
            {
                Console.WriteLine($"Рыба с именем '{name}' не найдена.");
            }
        }

        private void ProcessIteration()
        {
            _aquarium.ProcessIteration();
        }

        private void DisplayStatus()
        {
            _aquarium.DisplayStatus();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                const int AquariumCapacity = 10;
                var manager = new AquariumManager(AquariumCapacity);
                manager.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}
