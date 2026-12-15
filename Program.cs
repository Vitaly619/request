using System;

class Program
{
    static void Main()
    {
        SupportSystem system = new SupportSystem();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить заявку");
            Console.WriteLine("2. Обработать следующую (Dequeue)");
            Console.WriteLine("3. Отменить последнюю обработку (Pop)");
            Console.WriteLine("4. Показать очередь ожидающих");
            Console.WriteLine("5. Показать обработанные");
            Console.WriteLine("6. Показать уникальные категории");
            Console.WriteLine("7. Найти заявки по категории");
            Console.WriteLine("8. Очистить всё");
            Console.WriteLine("9. Статистика по категориям в очереди");
            Console.WriteLine("10. Удалить категорию из списка");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Описание заявки: ");
                    string desc = Console.ReadLine();
                    Console.Write("Категория (например, Оплата, Техника, Доставка): ");
                    string cat = Console.ReadLine();
                    system.AddRequest(desc, cat);
                    break;
                case "2":
                    system.ProcessNext();
                    break;
                case "3":
                    system.UndoLastProcessed();
                    break;
                case "4":
                    system.ShowPending();
                    break;
                case "5":
                    system.ShowProcessed();
                    break;
                case "6":
                    system.ShowCategories();
                    break;
                case "7":
                    Console.Write("Категория для поиска: ");
                    system.FindByCategory(Console.ReadLine());
                    break;
                case "8":
                    system.ClearAll();
                    break;
                case "9":
                    system.ShowCategoryStats();
                    break;
                case "10":
                    Console.Write("Введите категорию для удаления: ");
                    system.RemoveCategory(Console.ReadLine());
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}