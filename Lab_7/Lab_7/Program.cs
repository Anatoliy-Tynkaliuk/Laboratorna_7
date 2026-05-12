using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace CoupleTask
{
    public interface IHasName
    {
        string Name { get; }
    }

    public enum Gender
    {
        Male,
        Female
    }

    public abstract class Human : IHasName
    {
        public string Name { get; protected set; }

        public abstract Gender Gender { get; }

        protected Human(string name)
        {
            Name = name;
        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class CoupleAttribute : Attribute
    {
        public string Pair { get; set; } = "";
        public double Probability { get; set; }
        public string ChildType { get; set; } = "";
    }

    public class CoupleAttributeEnumerator : IEnumerable<CoupleAttribute>
    {
        private readonly Type type;

        public CoupleAttributeEnumerator(Type type)
        {
            this.type = type;
        }

        public IEnumerator<CoupleAttribute> GetEnumerator()
        {
            object[] attributes = type.GetCustomAttributes(typeof(CoupleAttribute), true);

            foreach (object attribute in attributes)
            {
                if (attribute is CoupleAttribute coupleAttribute)
                {
                    yield return coupleAttribute;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class SameGenderMeetingException : Exception
    {
        public SameGenderMeetingException(string message) : base(message)
        {
        }
    }

    [Couple(Pair = "Girl", Probability = 0.70, ChildType = "Girl")]
    [Couple(Pair = "PrettyGirl", Probability = 1.00, ChildType = "PrettyGirl")]
    [Couple(Pair = "SmartGirl", Probability = 0.50, ChildType = "Girl")]
    public class Student : Human
    {
        public override Gender Gender => Gender.Male;

        public Student(string name) : base(name)
        {
        }

        public string MethodWithParameter(string prefix)
        {
            return prefix + "Марія";
        }

        public string GetChildName()
        {
            string[] names =
            {
                "Аліна",
                "Марія",
                "Софія",
                "Вікторія",
                "Дарина"
            };

            return names[Program.Random.Next(names.Length)];
        }
    }

    [Couple(Pair = "Girl", Probability = 0.70, ChildType = "SmartGirl")]
    [Couple(Pair = "PrettyGirl", Probability = 1.00, ChildType = "PrettyGirl")]
    [Couple(Pair = "SmartGirl", Probability = 0.80, ChildType = "Book")]
    public class Botan : Human
    {
        public override Gender Gender => Gender.Male;

        public Botan(string name) : base(name)
        {
        }

        public string MethodWithParameter(string prefix)
        {
            return prefix + "Олена";
        }

        public string GetChildName()
        {
            string[] names =
            {
                "Олена",
                "Ірина",
                "Наталя",
                "Вероніка",
                "Катерина"
            };

            return names[Program.Random.Next(names.Length)];
        }
    }

    [Couple(Pair = "Student", Probability = 0.70, ChildType = "Girl")]
    [Couple(Pair = "Botan", Probability = 0.30, ChildType = "SmartGirl")]
    public class Girl : Human
    {
        public override Gender Gender => Gender.Female;

        public string Patronymic { get; set; } = "";

        public Girl(string name) : base(name)
        {
        }

        public string MethodWithParameter(string prefix)
        {
            return prefix + "Марія";
        }

        public string GetChildName()
        {
            string[] names =
            {
                "Аня",
                "Оля",
                "Марія",
                "Софія",
                "Катя"
            };

            return names[Program.Random.Next(names.Length)];
        }
    }

    [Couple(Pair = "Student", Probability = 0.40, ChildType = "PrettyGirl")]
    [Couple(Pair = "Botan", Probability = 0.10, ChildType = "PrettyGirl")]
    public sealed class PrettyGirl : Human
    {
        public override Gender Gender => Gender.Female;

        public string Patronymic { get; set; } = "";

        public PrettyGirl(string name) : base(name)
        {
        }

        public string MethodWithParameter(string prefix)
        {
            return prefix + "Вікторія";
        }

        public string GetChildName()
        {
            string[] names =
            {
                "Вікторія",
                "Аліна",
                "Діана",
                "Єва",
                "Поліна"
            };

            return names[Program.Random.Next(names.Length)];
        }
    }

    [Couple(Pair = "Student", Probability = 0.20, ChildType = "Girl")]
    [Couple(Pair = "Botan", Probability = 0.50, ChildType = "Book")]
    public sealed class SmartGirl : Human
    {
        public override Gender Gender => Gender.Female;

        public string Patronymic { get; set; } = "";

        public SmartGirl(string name) : base(name)
        {
        }

        public string MethodWithParameter(string prefix)
        {
            return prefix + "Ірина";
        }

        public string GetChildName()
        {
            string[] names =
            {
                "Ірина",
                "Наталя",
                "Олена",
                "Вероніка",
                "Дарина"
            };

            return names[Program.Random.Next(names.Length)];
        }
    }

    public class Book : IHasName
    {
        public string Name { get; private set; }

        public Book(string name)
        {
            Name = name;
        }
    }

    public static class CoupleService
    {
        public static IHasName? Couple(
            Human first,
            Human second,
            out bool firstLikesSecond,
            out bool secondLikesFirst)
        {
            firstLikesSecond = false;
            secondLikesFirst = false;

            if (first.Gender == second.Gender)
            {
                throw new SameGenderMeetingException(
                    $"Зустрілися люди однакової статі: {first.Name} і {second.Name}.");
            }

            CoupleAttribute? firstAttribute = FindCoupleAttribute(first.GetType(), second.GetType());
            CoupleAttribute? secondAttribute = FindCoupleAttribute(second.GetType(), first.GetType());

            if (firstAttribute == null || secondAttribute == null)
            {
                return null;
            }

            firstLikesSecond = Program.GetRandomAnswer(firstAttribute.Probability);
            secondLikesFirst = Program.GetRandomAnswer(secondAttribute.Probability);

            if (!firstLikesSecond || !secondLikesFirst)
            {
                return null;
            }

            string childName = GetNameByReflection(second);

            Type? childType = FindTypeByName(firstAttribute.ChildType);

            if (childType == null)
            {
                return null;
            }

            object? childObject = Activator.CreateInstance(childType, childName);

            if (childObject == null)
            {
                return null;
            }

            SetPatronymicIfExists(childObject, first, second);

            return childObject as IHasName;
        }

        private static CoupleAttribute? FindCoupleAttribute(Type firstType, Type secondType)
        {
            CoupleAttributeEnumerator enumerator = new CoupleAttributeEnumerator(firstType);

            foreach (CoupleAttribute attribute in enumerator)
            {
                if (attribute.Pair == secondType.Name)
                {
                    return attribute;
                }
            }

            return null;
        }

        private static string GetNameByReflection(Human second)
        {
            MethodInfo[] methods = second
                .GetType()
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (MethodInfo method in methods)
            {
                if (method.ReturnType != typeof(string))
                {
                    continue;
                }

                if (method.IsSpecialName)
                {
                    continue;
                }

                try
                {
                    object? result = method.Invoke(second, null);

                    if (result is string name)
                    {
                        return name;
                    }
                }
                catch (TargetParameterCountException)
                {
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine($"Не вдалося викликати метод {method.Name}: {ex.Message}");
                    Console.ResetColor();
                }
            }

            return "Безіменний";
        }

        private static Type? FindTypeByName(string typeName)
        {
            return Assembly
                .GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(type => type.Name == typeName);
        }

        private static void SetPatronymicIfExists(object childObject, Human first, Human second)
        {
            PropertyInfo? patronymicProperty = childObject
                .GetType()
                .GetProperty("Patronymic", BindingFlags.Public | BindingFlags.Instance);

            if (patronymicProperty == null || !patronymicProperty.CanWrite)
            {
                return;
            }

            Human father = first.Gender == Gender.Male ? first : second;

            string ending = "ович";

            if (childObject is Human humanChild && humanChild.Gender == Gender.Female)
            {
                ending = "овна";
            }

            string patronymic = father.Name + ending;

            patronymicProperty.SetValue(childObject, patronymic);
        }
    }

    public class Program
    {
        public static readonly Random Random = new Random();

        private static readonly List<Human> People = new List<Human>
        {
            new Student("Іван"),
            new Student("Петро"),
            new Student("Максим"),

            new Botan("Олег"),
            new Botan("Андрій"),
            new Botan("Богдан"),

            new Girl("Анна"),
            new Girl("Олена"),
            new Girl("Марина"),

            new PrettyGirl("Вікторія"),
            new PrettyGirl("Софія"),
            new PrettyGirl("Діана"),

            new SmartGirl("Ірина"),
            new SmartGirl("Наталя"),
            new SmartGirl("Дарина")
        };

        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Сьогодні неділя. Консоль не працює по неділях.");
                Console.ResetColor();
                return;
            }

            PrintHeader();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Q || key.Key == ConsoleKey.F10)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nПрограму завершено.");
                    Console.ResetColor();
                    break;
                }

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.Clear();
                    PrintHeader();

                    for (int i = 1; i <= 2; i++)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"\n================ ПАРА №{i} ================");
                        Console.ResetColor();

                        Human first = GetRandomHuman();
                        Human second = GetRandomHuman();

                        ProcessPair(first, second);
                    }

                    PrintInstruction();
                }
            }
        }

        public static bool GetRandomAnswer(double probability)
        {
            return Random.NextDouble() <= probability;
        }

        private static Human GetRandomHuman()
        {
            return People[Random.Next(People.Count)];
        }

        private static void ProcessPair(Human first, Human second)
        {
            PrintHuman("Перша людина", first);
            PrintHuman("Друга людина", second);

            try
            {
                bool firstLikesSecond;
                bool secondLikesFirst;

                IHasName? result = CoupleService.Couple(
                    first,
                    second,
                    out firstLikesSecond,
                    out secondLikesFirst);

                PrintLikeResult(first, second, firstLikesSecond);
                PrintLikeResult(second, first, secondLikesFirst);

                if (result == null)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Результат: взаємної симпатії немає або пару не знайдено.");
                    Console.ResetColor();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Результат: взаємна симпатія є.");
                Console.ResetColor();

                PrintObjectType(result);
                PrintObjectName(result);
                PrintPatronymicIfExists(result);
            }
            catch (SameGenderMeetingException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка зустрічі: " + ex.Message);
                Console.ResetColor();
            }
        }

        private static void PrintHuman(string title, Human human)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(title + ": ");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write(human.GetType().Name);

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" | Ім'я: ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(human.Name);

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" | Стать: ");

            Console.ForegroundColor = human.Gender == Gender.Male
                ? ConsoleColor.Blue
                : ConsoleColor.DarkMagenta;

            Console.WriteLine(human.Gender);
            Console.ResetColor();
        }

        private static void PrintLikeResult(Human first, Human second, bool likes)
        {
            Console.ForegroundColor = likes ? ConsoleColor.Green : ConsoleColor.Red;

            string answer = likes ? "подобається" : "не подобається";

            Console.WriteLine($"{first.Name} -> {second.Name}: {answer}");

            Console.ResetColor();
        }

        private static void PrintObjectType(object obj)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Тип створеного об'єкта: {obj.GetType().Name}");
            Console.ResetColor();
        }

        private static void PrintObjectName(IHasName obj)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Ім'я створеного об'єкта: {obj.Name}");
            Console.ResetColor();
        }

        private static void PrintPatronymicIfExists(IHasName obj)
        {
            PropertyInfo? property = obj
                .GetType()
                .GetProperty("Patronymic", BindingFlags.Public | BindingFlags.Instance);

            if (property == null)
            {
                return;
            }

            object? value = property.GetValue(obj);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"По батькові: {value}");
            Console.ResetColor();
        }

        private static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==============================================");
            Console.WriteLine("        ПРОГРАМА МОДЕЛЮВАННЯ ЗУСТРІЧІ          ");
            Console.WriteLine("==============================================");
            Console.ResetColor();

            Console.WriteLine("Програма випадково вибирає дві пари людей.");
            Console.WriteLine("Для кожної пари перевіряється взаємна симпатія.");
            Console.WriteLine("Якщо обом людям пара подобається, створюється новий об'єкт.");
            Console.WriteLine();

            PrintInstruction();
        }

        private static void PrintInstruction()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nНатисніть Enter — згенерувати дві нові пари.");
            Console.WriteLine("Натисніть Q або F10 — вийти з програми.");
            Console.ResetColor();
        }
    }
}