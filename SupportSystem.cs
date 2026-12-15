using System;
using System.Collections.Generic;

public class SupportSystem
{
    private Queue<Request> _pending = new Queue<Request>();
    private Stack<Request> _processed = new Stack<Request>();
    private HashSet<string> _categories = new HashSet<string>();
    private int _nextId = 1;

    public void AddRequest(string description, string category)
    // 1 задание проверка на корректность ввода
    {
        if (string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(category))
        {
            Console.WriteLine("Ошибка: описание и категория не могут быть пустыми.");
            return;
        }

        Request request = new Request(_nextId, description, category);
        _nextId++;

        _pending.Enqueue(request);
        _categories.Add(category);
        Console.WriteLine($"Заявка добавлена: {request}");
    }

    public void ProcessNext()
    {
        if (_pending.Count == 0)
        {
            Console.WriteLine("Очередь пуста — обрабатывать нечего.");
            return;
        }

        Request request = _pending.Dequeue();
        _processed.Push(request);
        Console.WriteLine($"Обработана: {request}");
    }

    public void UndoLastProcessed()
    {
        if (_processed.Count == 0)
        {
            Console.WriteLine("Нет обработанных заявок — отменять нечего.");
            return;
        }

        Request request = _processed.Pop();
        _pending.Enqueue(request);
        Console.WriteLine($"Обработка отменена, заявка снова в очереди: {request}");
    }

    public void ShowPending()
    {
        if (_pending.Count == 0)
        {
            Console.WriteLine("Очередь пуста.");
            return;
        }

        Console.WriteLine($"--- В очереди ({_pending.Count}) ---");
        foreach (Request r in _pending)
        {
            Console.WriteLine(r);
        }
        Console.WriteLine($"Следующая к обработке: {_pending.Peek()}");
    }

    public void ShowProcessed()
    {
        if (_processed.Count == 0)
        {
            Console.WriteLine("Обработанных заявок нет.");
            return;
        }

        Console.WriteLine($"--- Обработанные ({_processed.Count}) ---");
        foreach (Request r in _processed)
        {
            Console.WriteLine(r);
        }
    }

    public void ShowCategories()
    {
        if (_categories.Count == 0)
        {
            Console.WriteLine("Категорий пока нет.");
            return;
        }

        Console.WriteLine($"--- Уникальные категории ({_categories.Count}) ---");
        foreach (string c in _categories)
        {
            Console.WriteLine(c);
        }
    }
    public void FindByCategory(string category)
    {
        if (!_categories.Contains(category))
        {
            Console.WriteLine($"Категория '{category}' вообще не встречалась.");
            return;
        }

        Console.WriteLine($"--- Заявки категории '{category}' в очереди ---");
        bool found = false;
        foreach (Request r in _pending)
        {
            if (r.Category == category)
            {
                Console.WriteLine(r);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("В очереди таких заявок нет.");
        }
    }
    //2 задание очистить все
    public void ClearAll()
    {
        _pending.Clear();
        _processed.Clear();
        _categories.Clear();
        Console.WriteLine("Все коллекции (очередь, стек обработанных и категории) полностью очищены.");
    }
    //3 задание категории по очереди
    public void ShowCategoryStats()
    {
        if (_pending.Count == 0)
        {
            Console.WriteLine("Очередь пуста, статистики нет.");
            return;
        }
        Dictionary<string, int> stats = new Dictionary<string, int>();

        foreach (Request r in _pending)
        {
            if (!stats.ContainsKey(r.Category))
            {
                stats[r.Category] = 1;
            }
            else
            {
                stats[r.Category]++;
            }
        }
        Console.WriteLine("--- Статистика заявок в очереди по категориям ---");
        foreach (var pair in stats)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
    public void RemoveCategory(string category)
    {
        if (_categories.Remove(category))
        {
            Console.WriteLine($"Категория '{category}' удалена из справочника уникальных категорий.");
        }
        else
        {
            Console.WriteLine($"Категория '{category}' не найдена в списке.");
        }
    }
}