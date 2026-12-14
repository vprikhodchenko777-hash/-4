using Shop;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

try
{
    Product cover = new Product("Чехол", 0, 10);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Товар не создан: {ex.Message}");
}

Product laptop = new Product("Ноутбук", 25000, 5);

decimal revenue = 0;

for (int i = 0; i < 3; i++)
{
    Console.Write("Количество для продажи: ");

    if (!int.TryParse(Console.ReadLine(), out int quantity))
    {
        Console.WriteLine("Введите целое число");
        continue;
    }

    try
    {
        revenue += laptop.Sell(quantity);

        Console.WriteLine($"Продано {quantity} шт.");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        Console.WriteLine($"На складе: {laptop.GetStock()}");
    }
}

Console.WriteLine($"Выручка: {revenue} грн");

Product mouse = new Product("Мышка", 600, 4);
Cart cart = new Cart();

int[] quantities = { 3, 2 };

foreach (int quantity in quantities)
{
    try
    {
        cart.Add(mouse, quantity);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Не добавлено: {ex.Message}");
    }
}

cart.PrintInfo();

Console.WriteLine($"Мышек на складе: {mouse.GetStock()}");

Console.Write("Введите скидку в процентах: ");

if (!int.TryParse(Console.ReadLine(), out int percent))
{
    percent = 0;
}

try
{
    decimal sum = Discount.Apply(cart.GetTotal(), percent);

    Console.WriteLine($"К оплате со скидкой {percent} %: {sum} грн");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}

/*

    1. Исключение позволяет сообщить причину ошибки,
       а не просто вернуть false.
       Если убрать catch, необработанное исключение
       приведёт к завершению программы.

    2. TryParse проверяет ввод без исключений.
       out позволяет методу записать результат в переменную.
       Инициализировать её заранее не нужно,
       потому что TryParse сам присваивает ей значение.

    3. Если конструктор выбросил исключение,
       товар не был успешно создан.
       Проверка в конструкторе позволяет не создавать
       товары с неправильными данными.

    4. Блок finally выполняется как после успешного
       выполнения try, так и после исключения.

    5. Исключение передаётся из Sell в Add,
       а затем в catch в Program.cs.
       Корзина не изменилась, потому что исключение
       возникло до изменения itemsCount и total.
       В Program.cs мы решаем, как обработать ошибку.

    6. Discount.Apply не зависит от конкретного объекта,
       поэтому метод статический.
       Sell изменяет остаток конкретного товара.
       Константу MaxPercent нельзя изменить.
       Обычное поле можно изменить, а для обращения
       к нестатическому полю потребуется объект.
*/
