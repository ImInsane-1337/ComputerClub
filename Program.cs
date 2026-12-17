using System.Text;

Console.InputEncoding = Console.OutputEncoding = new UTF8Encoding(false);
string?[] seats = new string?[5];
var payments = new List<long>();
while (true)
{
    Console.WriteLine("\nКомпьютерный клуб");
    Console.WriteLine("1. Показать зал      2. Начать сеанс");
    Console.WriteLine("3. Завершить сеанс   4. Показать отчёт");
    Console.WriteLine("0. Выход");
    Console.Write("Команда: ");
    switch (Console.ReadLine()?.Trim())
    {
        case null:
        case "0": return;
        case "1": ShowHall(); break;
        case "2": Start(); break;
        case "3": Finish(); break;
        case "4": Report(); break;
        default: Console.WriteLine("Выберите команду от 0 до 4."); break;
    }
}

int? ReadSeat()
{
    Console.Write("Номер места (1–5): ");
    if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= seats.Length)
        return number - 1;
    Console.WriteLine("Введите номер от 1 до 5.");
    return null;
}

void ShowHall()
{
    for (int i = 0; i < seats.Length; i++)
        Console.WriteLine($"№ {i + 1}: {seats[i] ?? "Свободно"}");
}

void Start()
{
    if (ReadSeat() is not int seat) return;
    if (seats[seat] != null)
    {
        Console.WriteLine("Место занято.");
        return;
    }
    Console.Write("Ник: ");
    string? nick = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(nick))
        Console.WriteLine("Ник не может быть пустым.");
    else if (seats.Contains(nick, StringComparer.OrdinalIgnoreCase))
        Console.WriteLine("Ник уже используется.");
    else
    {
        seats[seat] = nick;
        Console.WriteLine($"Сеанс начат. Место № {seat + 1}, игрок {nick}.");
    }
}

void Finish()
{
    if (ReadSeat() is not int seat) return;
    if (seats[seat] == null)
    {
        Console.WriteLine("Место свободно.");
        return;
    }
    Console.Write("Длительность в минутах: ");
    if (!int.TryParse(Console.ReadLine(), out int minutes) || minutes <= 0)
    {
        Console.WriteLine("Введите целое число больше нуля.");
        return;
    }

    long amount = Price(minutes);
    payments.Add(amount);
    seats[seat] = null;
    Console.WriteLine($"Сеанс: {minutes} мин. Оплата: {amount} ₽");
    Console.WriteLine($"Место № {seat + 1} освобождено.");
}

static long Price(int minutes) => ((minutes + 14L) / 15) * 30;

void Report()
{
    int free = seats.Count(nick => nick == null);
    Console.WriteLine($"Свободно: {free}");
    Console.WriteLine($"Занято: {seats.Length - free}");
    Console.WriteLine($"Завершено: {payments.Count}");
    Console.WriteLine($"Выручка: {payments.Sum()} ₽");
}
