---
title: "05 · Импорт цен из CSV"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 05-price-import
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 05 · Импорт цен из CSV 🟢

🌐 **Русский** · [English](05-price-import.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет загрузку цен из файла поставщика. Метод получает строки файла.

- Первая строка — заголовок, дальше строки вида `sku;price`. Символа `;` внутри значений не бывает, кавычек тоже.
- Разделитель дробной части в файле — **точка**. Сервер может работать с любой региональной настройкой.
- Пробелы вокруг значений допустимы, пустые строки пропускаются.
- Цена должна быть положительной.
- Если артикул повторяется, действует последняя строка.
- Плохая строка не прерывает импорт: в `Errors` попадает сообщение с номером строки, как его видно в редакторе.

## Код

`PriceImporter.cs`:

```csharp
namespace Shop.Catalog;

public sealed record ImportResult(
    IReadOnlyDictionary<string, decimal> Prices, IReadOnlyList<string> Errors);

public static class PriceImporter
{
    public static ImportResult Import(IReadOnlyList<string> lines)
    {
        var prices = new Dictionary<string, decimal>();
        var errors = new List<string>();

        for (var i = 1; i < lines.Count; i++)
        {
            try
            {
                var parts = lines[i].Split(';');
                var price = decimal.Parse(parts[1]);

                prices.Add(parts[0], price);
            }
            catch (FormatException)
            {
                errors.Add($"Line {i}: invalid price");
            }
        }

        return new ImportResult(prices, errors);
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 3 блокера, 2 важные и 1 мелочь. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строки 17–18 · блокер · пустая или обрезанная строка роняет импорт**

Для пустой строки `Split` возвращает массив из одного элемента, и `parts[1]` бросает `IndexOutOfRangeException`. Перехватывается только `FormatException`, поэтому теряется весь файл. То же с любой строкой без `;`.

Исправление: пропускать пустые строки и проверять `parts.Length` до обращения по индексу.

**Комментарий к PR:** «Блокер: пустая строка в конце файла уронит весь импорт с `IndexOutOfRangeException`».

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · важно · пробелы не обрезаются**

Артикул ` A ` и артикул `A` станут разными ключами, и цена «не найдётся» там, где её будут искать.

Исправление: `Split(';', StringSplitOptions.TrimEntries)`.

**Комментарий к PR:** «Артикулы с пробелами попадут в словарь как есть. Добавь `TrimEntries`».

</details>

<details><summary>Проблема 3</summary>

**Строка 18 · блокер · разбор числа зависит от настроек сервера**

`decimal.Parse` без аргументов использует текущую культуру. В `de-DE` точка — разделитель тысяч, и `10.5` молча превращается в `105`. В культуре с другими разделителями строка просто не разберётся. На машине разработчика с `en-US` всё работает.

Исправление: `decimal.TryParse` с `CultureInfo.InvariantCulture`. Заодно стоит убрать разделитель тысяч из разрешённых стилей (`NumberStyles.Float`).

**Комментарий к PR:** «Блокер: на сервере с немецкой локалью цены вырастут в 10 раз. Нужна `InvariantCulture`».

</details>

<details><summary>Проблема 4</summary>

**Строка 18 · важно · нет проверки на положительную цену**

`0` и `-5` принимаются без замечаний и попадают в каталог.

Исправление: отклонять значения не больше нуля и писать ошибку.

**Комментарий к PR:** «Отрицательные и нулевые цены проходят. По требованиям это ошибка строки».

</details>

<details><summary>Проблема 5</summary>

**Строка 20 · блокер · повторный артикул роняет импорт**

`Dictionary.Add` бросает `ArgumentException`, если ключ уже есть. По требованиям должна победить последняя строка, а импорт вместо этого падает целиком.

Исправление: `prices[sku] = price`.

**Комментарий к PR:** «Блокер: `Add` бросит исключение на дубликате. Нужно присваивание по индексу».

</details>

<details><summary>Проблема 6</summary>

**Строка 24 · мелочь · номер строки меньше на единицу**

`i` — индекс с нуля, а пользователь считает строки с единицы. По сообщению «Line 1» он откроет заголовок вместо плохой строки.

Исправление: `i + 1`.

**Комментарий к PR:** «Номер в сообщении — индекс массива. В редакторе это строка `i + 1`».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 14.** Цикл начинается с `i = 1`. Это не ошибка на единицу: так пропускается заголовок.
- **Строка 17.** Разбор через `Split` без поддержки кавычек. Для произвольного CSV это было бы замечанием, но требования исключают `;` и кавычки внутри значений.

</details>

<details><summary>Замечания вне счёта</summary>

Исключения как обычный способ проверки данных (`Parse` + `catch`) читаются хуже, чем `TryParse`. Заголовок не проверяется: файл с переставленными колонками даст ошибку в каждой строке без объяснения причины.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/PriceImporter.cs](code/Fixed/PriceImporter.cs), [code/Tests/PriceTests.cs](code/Tests/PriceTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~PriceTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [08 · Исключения](../modules/08-exceptions/overview.ru.md)
- [09a · Дата и время](../modules/09a-date-and-time/overview.ru.md)
- [12b · Файлы и потоки](../modules/12b-files-and-streams/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Decimal.TryParse](https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryparse)
- [CultureInfo.InvariantCulture](https://learn.microsoft.com/en-us/dotnet/api/system.globalization.cultureinfo.invariantculture)

</details>
