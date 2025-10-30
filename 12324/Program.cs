using System.Collections.Generic;

List<string> goods = new List<string>() { "Колбаса", "Сыр ", "Хлеб" };

while (true)
{
    Console.WriteLine("1. Добавить продукт в список\n" +
                      "2. Удалить продукт\n" +
                      "3. Просмотреть список");
    int answer = Convert.ToInt32(Console.ReadLine());
    switch (answer)
    {
        case 1:
            Console.Write("Введите название продукта: ");
            string good = Console.ReadLine();
            goods.Add(good);
            break;
        case 2:
            Console.Write("Введите номер продукта: ");
            int indexGood = Convert.ToInt32(Console.ReadLine());

            break;
    }
}
