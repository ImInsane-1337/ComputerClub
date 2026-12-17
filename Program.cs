using System.Text;

Console.InputEncoding = Console.OutputEncoding = new UTF8Encoding(false);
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

void ShowHall() => Console.WriteLine("Зал ещё не настроен.");
void Start() => Console.WriteLine("Сеансы пока недоступны.");
void Finish() => Console.WriteLine("Оплата пока недоступна.");
void Report() => Console.WriteLine("Отчёт пока недоступен.");
