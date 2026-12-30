---
title: "System.Text.Json: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 12c-system-text-json
part: 2
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# System.Text.Json: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [записи](../05-interfaces-structs-records/basics.ru.md), [коллекции](../06-collections-and-generics/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Программы обмениваются данными в текстовом формате **JSON** (JavaScript Object Notation): объект записывается как `{"id":7,"customer":"Ada"}`. Веб-API принимает и отдаёт JSON, конфигурация и очереди сообщений часто хранят его же. Объект C# нужно превратить в такой текст (**сериализация**, serialization) и обратно (**десериализация**, deserialization).

Из прошлых модулей нужны [записи](../05-interfaces-structs-records/basics.ru.md) (короткий способ описать неизменяемый тип данных) и [коллекции](../06-collections-and-generics/basics.ru.md). Библиотека `System.Text.Json` встроена в .NET, и именно её использует [ASP.NET Core](../14-aspnet-core-minimal-api/overview.ru.md).

К концу модуля читатель умеет:

- сериализовать и десериализовать объект одной строкой кода;
- настроить имена свойств, перечисления и регистр;
- предсказать, что произойдёт с лишними, пропущенными и `null`-значениями;
- отличать ошибку формата JSON от «тихой» подмены значения по умолчанию.

## Соответствие типов JSON и C#

JSON знает всего шесть видов значений: объект (набор пар «ключ: значение»), массив, строку, число, `true`/`false` и `null`. Типов «дата», «перечисление» или «десятичное число» в нём нет, поэтому сериализатор договаривается о представлении сам. Это и есть источник большинства неожиданностей.

| C# | JSON | Замечание |
|---|---|---|
| класс, запись | объект | ключи — имена публичных свойств |
| `List<T>`, массив | массив | порядок сохраняется |
| `Dictionary<string, T>` | объект | ключи словаря становятся ключами объекта |
| `string` | строка | не-ASCII символы экранируются |
| `int`, `decimal`, `double` | число | точность `double` ограничена, деньги хранят в `decimal` |
| `bool` | `true`/`false` | |
| `DateTime`, `Guid` | строка | формат ISO 8601 и текстовый вид идентификатора |
| `enum` | число (или строка с конвертером) | см. раздел о значениях по умолчанию |
| ссылочный тип `null` | `null` | |

Обратное чтение идёт по тому же соответствию: JSON-объект превращается в экземпляр типа, указанного в `Deserialize<T>`. Если нужного свойства в JSON нет, оно остаётся со значением по умолчанию; если в JSON ключ, которого нет в типе, он отбрасывается. Тип `T` задаёт форму, а JSON только заполняет её, поэтому нужные проверки (обязательность, диапазоны) пишет разработчик или включает в настройках, о чём рассказывает [продвинутый уровень](advanced.ru.md).

## Как это работает

Аналогия: перевод текста между языками. Сериализатор знает правила («свойство `CustomerName` по-английски в JSON — `customerName`»), и если правила у двух сторон разные, перевод получается, но смысл теряется без всякой ошибки. Поэтому главное в модуле — настройки, то есть словарь перевода.

```mermaid
flowchart LR
    O["объект C#<br/>Order(7, Ada, Paid)"] -- "Serialize" --> J["JSON-текст<br/>{id:7,...}"]
    J -- "Deserialize" --> O2["новый объект<br/>Order"]
    S["JsonSerializerOptions<br/>правила перевода"] -.-> O
    S -.-> J
```

Правила хранятся в объекте `JsonSerializerOptions`. При первом использовании библиотека строит и кэширует метаданные типов (какие свойства есть, как их читать), поэтому настройки создают **один раз** и используют повторно, а не создают на каждый вызов.

## Первый пример

Тип `Order` — запись с перечислением (`enum`, набор именованных констант). Класс `Json` хранит общие настройки: набор `JsonSerializerDefaults.Web` включает привычные для веб-API правила (имена в camelCase, нечувствительное к регистру чтение, числа в строках допустимы), а `JsonStringEnumConverter` пишет перечисления строками.

```csharp
// Example: one shared options instance for serialization and deserialization.
// Module: csharp/12c-system-text-json (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Basics"
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region basics
public sealed record Order(int Id, string Customer, OrderStatus Status);

public enum OrderStatus { New, Paid }

public static class Json
{
    // Options cache type metadata: create once and reuse.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Write(Order order) => JsonSerializer.Serialize(order, Options);

    public static Order? Read(string json) => JsonSerializer.Deserialize<Order>(json, Options);
}
#endregion
```

Чтобы увидеть результат, добавьте файл в консольный проект и запустите программу ниже. Она же показывает поведение по умолчанию, лишние и пропущенные свойства, ошибки формата и замороженные настройки.

```csharp
using System.Text.Json;
using Examples;

var order = new Order(7, "Ада", OrderStatus.Paid);

// 1. Round trip with the shared options
var json = Json.Write(order);
Console.WriteLine(json);
Console.WriteLine(Json.Read(json) == order);

// 2. Defaults without options
Console.WriteLine(JsonSerializer.Serialize(order));
var plain = JsonSerializer.Serialize(new Plain { Id = 1, Name = "Ada", Status = OrderStatus.Paid, Note = "x" });
Console.WriteLine(plain);

// 3. Case sensitivity on read
var lower = """{"id":1,"customer":"Ada","status":0}""";
try { Console.WriteLine(JsonSerializer.Deserialize<PlainRecord>(lower)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
Console.WriteLine(JsonSerializer.Deserialize<PlainRecord>(lower, new JsonSerializerOptions(JsonSerializerDefaults.Web)));

// 4. Unknown and missing properties, null
Console.WriteLine(Json.Read("""{"id":1,"customer":"Ada","status":"new","extra":true}"""));
Console.WriteLine(Json.Read("""{"id":2}"""));
Console.WriteLine(Json.Read("null") is null);

// 5. Numbers in strings
Console.WriteLine(Json.Read("""{"id":"5","customer":"Ada","status":"paid"}"""));

// 6. Invalid JSON
try { Json.Read("""{"id":1,"customer":"Ada",}"""); } catch (JsonException e) { Console.WriteLine("JsonException " + e.Message.Split('.')[0]); }

// 7. Unknown enum text
try { Json.Read("""{"id":1,"customer":"Ada","status":"shipped"}"""); } catch (JsonException e) { Console.WriteLine("JsonException enum"); }

// 8. Fields and indentation, escaping
Console.WriteLine(JsonSerializer.Serialize(new WithField { Name = "n", Hidden = "h" }));
Console.WriteLine(JsonSerializer.Serialize(new { Greeting = "привет" }));
Console.WriteLine(JsonSerializer.Serialize(new { A = 1, B = new[] { 1, 2 } }, new JsonSerializerOptions { WriteIndented = true }));

// 9. Options frozen after first use
var o = new JsonSerializerOptions();
JsonSerializer.Serialize(1, o);
try { o.WriteIndented = true; } catch (InvalidOperationException) { Console.WriteLine("InvalidOperationException"); }

class Plain { public int Id { get; set; } public string Name { get; set; } = ""; public OrderStatus Status { get; set; } public string? Note; }
class WithField { public string Name { get; set; } = ""; public string Hidden = ""; }
record PlainRecord(int Id, string Customer, OrderStatus Status);
```

Вывод:

```text
{"id":7,"customer":"\u0410\u0434\u0430","status":"paid"}
True
{"Id":7,"Customer":"\u0410\u0434\u0430","Status":1}
{"Id":1,"Name":"Ada","Status":1}
PlainRecord { Id = 0, Customer = , Status = New }
PlainRecord { Id = 1, Customer = Ada, Status = New }
Order { Id = 1, Customer = Ada, Status = New }
Order { Id = 2, Customer = , Status = New }
True
Order { Id = 5, Customer = Ada, Status = Paid }
JsonException The JSON object contains a trailing comma at the end which is not supported in this mode
JsonException enum
{"Name":"n"}
{"Greeting":"\u043F\u0440\u0438\u0432\u0435\u0442"}
{
  "A": 1,
  "B": [
    1,
    2
  ]
}
InvalidOperationException
```

### Разбор

- Строка 1: `{"id":7,"customer":"\u0410\u0434\u0430","status":"paid"}` — имена в camelCase, перечисление строкой (`paid`), а кириллица экранирована (`\u0410\u0434\u0430` — «Ада»). Это корректный JSON, любой парсер вернёт исходное слово.
- Строка 2 `True`: записи сравниваются по значению, поэтому прочитанный объект равен исходному.
- Строка 3: без настроек имена остались как в C# (`Id`, `Customer`), а перечисление записано числом (`1`). Другая сторона, ожидающая camelCase и строки, такой JSON не поймёт.
- Строка 4: публичное **поле** `Note` не попало в JSON: по умолчанию сериализуются только свойства.
- Строка 5: ключ `id` в нижнем регистре при настройках по умолчанию не совпал со свойством `Id`. Исключения нет: получилось `Id = 0` и пустой `Customer`. Это «тихая» потеря данных; строка 6 с `Web`-настройками читает те же данные правильно.
- Строки 7–9: лишнее свойство `extra` проигнорировано; пропущенный `customer` стал `null` (в ненулевой `string`, компилятор об этом не предупредит); текст `null` дал `null`-объект, поэтому результат `Read` проверяют.
- Строка 10: `"id":"5"` принято как число `5`, потому что `Web`-настройки разрешают числа в строках.
- Строки 11–12: синтаксическая ошибка (запятая в конце) и неизвестное значение перечисления дают `JsonException`. Ошибки *формата* громкие, ошибки *соответствия* (регистр, лишнее, пропущенное) — тихие.
- `{"Name":"n"}` — поле `Hidden` пропущено, свойство записано.
- Объект записан в одну строку; `WriteIndented = true` даёт читаемый вид с отступами.
- Последняя строка: после первого вызова сериализатора настройки заморожены, попытка изменить их даёт `InvalidOperationException`.

## Как читать ошибку

`JsonException` указывает место проблемы. Например, при чтении `PlainRecord` с текстом `"status":"new"` без конвертера перечислений сообщение выглядело так: `The JSON value could not be converted to PlainRecord. Path: $.status | LineNumber: 0 | BytePositionInLine: 39.` Здесь `$` — корень документа, `$.status` — путь к свойству, а числа показывают строку и байт. В API такое исключение обычно превращают в ответ `400 Bad Request` с указанием пути, чтобы клиент мог исправить запрос, а не искал ошибку вслепую. Текст исключения не включает целиком тело запроса, поэтому его можно записывать в журнал, но личные данные из значений лучше не добавлять.

## Значения по умолчанию

| Поведение | `JsonSerializer` без настроек | `JsonSerializerDefaults.Web` |
|---|---|---|
| имена свойств | как в C# | camelCase |
| регистр при чтении | учитывается | не учитывается |
| числа из строк | нет | да |

И в обоих случаях:

- перечисления пишутся **числами** (строками — с `JsonStringEnumConverter`);
- поля (fields) пропускаются, пока не включён `IncludeFields`;
- неизвестные свойства молча игнорируются;
- отсутствующее свойство получает значение по умолчанию, даже `null` в ненулевой `string`;
- не-ASCII символы экранируются как `\uXXXX`.

В ASP.NET Core действуют веб-настройки, поэтому консольный код и API могут вести себя по-разному, если не задать их явно.

## Частые настройки

| Задача | Настройка | Результат (проверено) |
|---|---|---|
| читаемый вывод | `WriteIndented = true` | JSON с переносами строк и отступами |
| сериализовать поля | `IncludeFields = true` | `{"Name":"n","Hidden":"h"}` |
| не писать `null` | `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` | `{"Id":1}` вместо `{"Id":1,"Status":null}` |
| не экранировать кириллицу | `Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping` | `{"Greeting":"привет"}` |

Последняя настройка названа «небезопасной» не случайно: она допустима для API, чей ответ не вставляется в HTML. Для JSON внутри веб-страницы оставляют экранирование.

## Когда использовать

| Ситуация | Подход |
|---|---|
| веб-API на ASP.NET Core | `System.Text.Json` — он уже подключён и настроен |
| JSON в конфигурации, файле или очереди | `JsonSerializer` с общими настройками |
| очень большой документ без загрузки в память | потоковое чтение, см. [продвинутый уровень](advanced.ru.md) |
| не подходит: нужен нестандартный контракт (сложная полиморфность, `JsonPath`-запросы по произвольному дереву) | специальные конвертеры или `JsonNode`; проверьте возможности на [продвинутом уровне](advanced.ru.md) |

| Критерий | `System.Text.Json` | Newtonsoft.Json | Python `json` |
|---|---|---|---|
| поставка | встроена в .NET | NuGet-пакет | стандартная библиотека |
| скорость и память | выше, работает с UTF-8 напрямую | ниже | своя реализация |
| по умолчанию | строгая, регистр учитывается | мягкая, регистр не учитывается | словари, без типов |
| типизированные объекты | да, с классами и записями | да | вручную или `dataclasses` |

Аналог в Python: [`json` и `dataclasses`](../../../python/modules/11-files-and-io/basics.ru.md) — там нет автоматической привязки к типам, структура остаётся словарём.

## Попробуйте сами

1. Уберите `JsonStringEnumConverter` из `Json.Options`. Как выглядит `status` в `Json.Write`?
2. Что вернёт `Json.Read("""{"id":"5x","customer":"Ada","status":"new"}""")`?
3. Задайте `IncludeFields = true` и сериализуйте объект из строки 4 в выводе. Появится ли `Note`?

<details><summary>Ответы</summary>

1. `"status":1` — перечисление запишется числом. Это видно в строке 3 вывода: там настройки не заданы. Читатель на другой стороне должен знать порядок констант.
2. `JsonException`: строка `5x` нельзя разобрать как число, разрешение чисел в строках не отключает проверку формата.
3. Да: поле `Note` попадёт в JSON. Поведение подтверждается примером с `IncludeFields` (`{"Name":"n","Hidden":"h"}`).

</details>

## Типичные ошибки новичков

- ❌ `new JsonSerializerOptions` на каждый вызов: метаданные строятся заново. ✅ Один статический экземпляр.
- ❌ Менять настройки после первого использования: `InvalidOperationException`.
- ❌ Не проверять результат `Deserialize` на `null`: из текста `null` получается `null`.
- ❌ Полагаться на то, что отсутствующее свойство вызовет ошибку: оно молча даст значение по умолчанию.
- ❌ Ожидать, что `id` и `Id` совпадут без `Web`-настроек.

## Итоги

- `JsonSerializer.Serialize` и `Deserialize<T>` превращают объекты в JSON и обратно.
- Правила перевода лежат в `JsonSerializerOptions`: создавайте их один раз.
- Без настроек имена как в C#, перечисления числами, регистр важен; `Web`-набор даёт привычные для API правила.
- Лишние и пропущенные свойства — не ошибка; ошибка — неверный формат и неизвестные значения перечислений.
- Результат `Deserialize` проверяют на `null`.

**Дальше:** как сделать контракт строгим (обязательные поля, запрет лишних), писать свои конвертеры, работать с полиморфизмом и большими потоками — в [продвинутом уровне](advanced.ru.md).

## Связанные материалы

- [Minimal API](../14-aspnet-core-minimal-api/overview.ru.md)
- [Файлы и потоки](../12b-files-and-streams/basics.ru.md)
- [Записи](../05-interfaces-structs-records/basics.ru.md)

## Источники

- [How to serialize and deserialize JSON](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/how-to)
- [Instantiate JsonSerializerOptions](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/configure-options)
