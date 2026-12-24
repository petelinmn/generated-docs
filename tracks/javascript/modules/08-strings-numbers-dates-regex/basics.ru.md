---
title: "Строки, числа, даты, регулярные выражения: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 08-strings-numbers-dates-regex
part: 1
tags: [strings, number-formatting, math, intl, date, regexp, unicode]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Строки, числа, даты, регулярные выражения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и значения](../02-types-and-values/overview.ru.md), [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md) · **Время:** ~3 ч

Все примеры выполнены на Node.js 24.15 в файле ES-модуля. Часовой пояс машины в опытах — UTC+4 (`Asia/Yerevan`): результаты, зависящие от местного времени, указаны с оговоркой.

## О чём этот модуль

Чек, письмо клиенту и разбор журнала — это работа со строками, числами, датами и шаблонами. Модуль объясняет строки как последовательности символов UTF-16, форматирование чисел и дат через `Intl`, устройство `Date` и основы регулярных выражений. Приведение строк к числам и округление из [модуля 02](../02-types-and-values/basics.ru.md) здесь дополняются форматированием; результаты форматирования идут в позиции заказа из [модуля 07](../07-arrays-and-collections/basics.ru.md).

К концу модуля читатель умеет:

- форматировать суммы и даты для разных языков через `Intl`;
- учитывать, что длина строки считается в кодовых единицах, а не в символах;
- создавать и разбирать даты, не попадая в ловушки часовых поясов;
- писать регулярные выражения с именованными группами и находить все совпадения.

## Зачем это нужно

Текст, числа, даты и шаблоны встречаются в любой программе: обработка ввода, форматирование вывода, логи, API.

## Строки

```js
const s = '  Hello, World  ';
console.log(s.trim(), s.trimStart().length, s.length, 'abc'.padStart(5, '*'), 'abc'.padEnd(5, '-') + '|', 'ab'.repeat(3));
console.log('a-b-c'.split('-'), 'a-b-c'.replaceAll('-', '+'), 'a-b-c'.replace('-', '+'));
console.log('Hello'.at(-1), 'Hello'.slice(1, 3), 'Hello'.slice(-3), 'Hello'.substring(3, 1), 'Hello'.indexOf('l'), 'Hello'.lastIndexOf('l'));
console.log('Hello'.includes('ell'), 'Hello'.startsWith('He'), 'Hello'.endsWith('lo'));
```

```text
Hello, World 14 16 **abc abc--| ababab
[ 'a', 'b', 'c' ] a+b+c a+b-c
o el llo el 2 3
true true true
```

- Строки неизменяемы: `trim`, `replace` и другие возвращают **новую** строку.
- `replace` с обычной строкой заменяет только **первое** вхождение, `replaceAll` — все.
- `slice(начало, конец)` принимает отрицательные индексы; `substring(3, 1)` меняет границы местами и вернёт `'el'`.
- `padStart`/`padEnd` дополняют до длины, `repeat` повторяет.

### Сравнение строк

```js
console.log('abc' < 'abd', 'a' < 'B', 'a'.localeCompare('B'));
console.log(['ä', 'a', 'z'].sort(), ['ä', 'a', 'z'].sort((x, y) => x.localeCompare(y, 'de')), 'ß'.toUpperCase());
```

```text
true false -1
[ 'a', 'z', 'ä' ] [ 'a', 'ä', 'z' ] SS
```

- Операторы `<`, `>` сравнивают **коды** символов: все заглавные идут раньше строчных (`'a' < 'B'` — `false`), а `'ä'` оказывается после `'z'`.
- `localeCompare` сравнивает по правилам языка и возвращает отрицательное число, `0` или положительное; для сортировки по алфавиту используйте его (или `Intl.Collator`).
- Преобразование регистра зависит от языка: `'ß'.toUpperCase()` — `'SS'`.

### Юникод: первое знакомство

```js
const e = '😀', acc = 'é';
console.log(e.length, [...e].length, e.codePointAt(0).toString(16), String.fromCodePoint(0x1F600));
console.log(acc.length, acc.normalize().length, acc === 'é', acc.normalize() === 'é');
```

```text
2 1 1f600 😀
2 1 false true
```

- Эмодзи занимает **две** кодовые единицы (`length` — `2`), но один символ (кодовую точку): `[...e].length` — `1`.
- Один и тот же видимый символ `é` можно записать как один символ или как `e` + «комбинирующий акцент»; `normalize()` приводит к одной форме, иначе сравнение `===` не сработает.

### Шаблонные строки

```js
const a = 1, b = 2;
console.log(`sum: ${a + b}`, `line1
line2`.split('\n').length);
```

```text
sum: 3 2
```

В обратных кавычках можно подставлять выражения `${...}` и писать многострочный текст.

## Числа

### Форматирование

```js
console.log((1234.5678).toFixed(2), (0.000001234).toExponential(2), (1234.5678).toPrecision(6), (255).toString(16), (255).toString(2), Number('0b101'));
console.log(Math.round(1.005 * 100) / 100, +(1.005).toFixed(2), 0.1 + 0.7, (0.1 + 0.7) * 10, Math.floor((0.1 + 0.7) * 10));
```

```text
1234.57 1.23e-6 1234.57 ff 11111111 5
1 1 0.7999999999999999 7.999999999999999 7
```

- `toFixed(n)` округляет до `n` знаков и **возвращает строку**; `toPrecision(n)` — до `n` значащих цифр; `toExponential(n)` — экспоненциальная запись.
- `toString(основание)` переводит в другую систему счисления (`'ff'`, `'11111111'`).
- Из-за двоичного представления `1.005` хранится как `1.00499…`, поэтому округление даёт `1.00`, а `(0.1 + 0.7) * 10` — `7.999…`, и `Math.floor` даёт `7`. Для денег считайте в целых минимальных единицах ([модуль 02](../02-types-and-values/expert.ru.md#числа-ieee-754)).

### Math

```js
console.log(Math.round(2.5), Math.round(-2.5), Math.trunc(-2.7), Math.floor(-2.7), Math.ceil(-2.2), Math.sign(-3), Math.hypot(3, 4), Math.cbrt(27));
console.log(Math.max(), Math.min(), Math.max(...[1, NaN]), 2 ** 10, 2 ** -1, (-8) ** (1 / 3), 5 % 3, -5 % 3, 5.5 % 2);
```

```text
3 -2 -2 -3 -2 -1 5 3
-Infinity Infinity NaN 1024 0.5 NaN 2 -2 1.5
```

- `Math.round` округляет половину **вверх** (к `+∞`): `2.5` → `3`, `-2.5` → `-2`.
- `trunc` отбрасывает дробную часть, `floor` — вниз, `ceil` — вверх.
- `Math.max()` без аргументов — `-Infinity`, `Math.min()` — `Infinity`; любой `NaN` даёт `NaN`.
- `%` сохраняет знак делимого: `-5 % 3` — `-2`.

## Intl: форматирование по языку

```js
console.log(new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(1234.5));
console.log(new Intl.NumberFormat('de-DE').format(1234567.891), (1234567.891).toLocaleString('en-US'));
console.log(new Intl.NumberFormat('en', { notation: 'compact' }).format(1234567));
```

```text
$1,234.50
1.234.567,891 1,234,567.891
1.2M
```

Правила разделителей и валют зависят от языка (`de-DE` — точка для тысяч и запятая для дробной части). Подробнее — в [продвинутой теории](advanced.ru.md#intl-подробнее).

## Date: основы

`Date` — момент времени в миллисекундах от `1970-01-01T00:00:00Z`:

```js
const d = new Date(Date.UTC(2024, 0, 31, 12, 30, 45, 123));
console.log(d.toISOString(), d.getTime(), d.getUTCDay(), d.getUTCMonth(), d.toJSON(), typeof Date.now());
const d2 = new Date(Date.UTC(2024, 0, 31)); d2.setUTCMonth(1);
console.log(d2.toISOString());
console.log(new Date(2024, 1, 0).getDate(), new Date(0).toISOString());
```

```text
2024-01-31T12:30:45.123Z 1706704245123 3 0 2024-01-31T12:30:45.123Z number
2024-03-02T00:00:00.000Z
31 1970-01-01T00:00:00.000Z
```

- Месяцы нумеруются **с нуля** (`getUTCMonth()` — `0` для января); `getUTCDay()` — день недели (`0` — воскресенье).
- `toISOString()` — стандартная строка в UTC; `getTime()` — миллисекунды; `Date.now()` — текущий момент.
- Выход за диапазон «переливается»: `setUTCMonth(1)` для 31 января даёт `2 марта` (в феврале 2024 нет 31-го числа); `new Date(2024, 1, 0)` — «нулевой день» февраля, то есть 31 января.

```js
console.log(new Date('nope').getTime(), String(new Date(NaN)));
console.log(new Date('2024-03-10T12:00:00Z') - new Date('2024-03-09T12:00:00Z'));
```

```text
NaN Invalid Date
86400000
```

- Некорректная дата — `Invalid Date` с `getTime()` равным `NaN`.
- Разность дат — число миллисекунд (`86400000` — одни сутки).

## Регулярные выражения: основы

```js
const re = /(\d{4})-(\d{2})-(\d{2})/;
const m = '2024-05-17 and 2025-01-02'.match(re);
console.log(m[0], m[1], m.index, m.length);
console.log('a1b22c333'.match(/\d+/g), 'a1b22'.replace(/\d+/g, n => `<${n}>`), '2024-05-17'.replace(/(\d+)-(\d+)-(\d+)/, '$3.$2.$1'));
console.log('x'.match(/y/), 'x'.match(/y/g), 'a,b;c'.split(/[,;]/), 'abc'.search(/c/));
console.log(/^\d+$/.test('123'), /^\d+$/.test('12a'), /colou?r/i.test('COLOR'));
```

```text
2024-05-17 2024 0 4
[ '1', '22', '333' ] a<1>b<22> 17.05.2024
null null [ 'a', 'b', 'c' ] 2
true false true
```

- `/…/флаги` — литерал; `\d` — цифра, `+` — «один или больше», `(…)` — группа захвата.
- `match` без `g` возвращает первое совпадение с группами (`m[1]`) и `index`; с `g` — массив всех совпадений без групп; нет совпадений — `null`.
- `replace(re, строка)` понимает `$1`, `$2` (номера групп); можно передать функцию.
- `test` возвращает `true`/`false`, `split` принимает регулярное выражение, `search` — индекс или `-1`.
- Флаги: `g` — все совпадения, `i` — без учёта регистра.

## Аналогия: печатный станок и переводчик

Значение — это «сырой» ответ: число `1234.5` и момент времени. Его вид зависит от читателя: американский чек, немецкий счёт, японский календарь. `Intl` — переводчик, который знает правила каждой страны. Регулярное выражение — трафарет: накладывается на текст, и всё, что попало в прорези, достаётся. Дата — отметка на общей временной шкале, а часовой пояс — всего лишь способ её показать.

```mermaid
flowchart LR
    V["1234.5 EUR"] --> I["Intl.NumberFormat"]
    I --> A["en-US: €1,234.50"]
    I --> B["de-DE: 1.234,50 €"]
    X["2024-03-05T10:00:00Z"] --> F["Intl.DateTimeFormat"]
    F --> C["en-GB: 5 Mar 2024"]
    F --> E["de-DE, Tokyo: Dienstag, 5. März 2024"]
```

## Сценарий: текст чека: числа, строки, даты и разбор номеров

Файл `receipt.js` форматирует суммы для двух локалей, проверяет типичные неожиданности чисел и строк, разбирает номера заказов регулярным выражением с именованными группами и показывает поведение дат. Часовой пояс задан в первой строке (`Europe/Berlin`), чтобы вывод не зависел от компьютера:

```js
// Strings, numbers, dates and regular expressions on a receipt.
process.env.TZ = 'Europe/Berlin'; // fix the time zone so that the output is reproducible
const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'EUR' });
const moneyDe = new Intl.NumberFormat('de-DE', { style: 'currency', currency: 'EUR' });
console.log(money.format(1234.5), moneyDe.format(1234.5), (1.005).toFixed(2), (2.5).toFixed(0), Math.round(-2.5));
console.log(Number('12abc'), Number.parseFloat('12.5kg'), Number.parseInt('0x1f', 16), (255).toString(16), 0.1 * 3);

// strings
const sku = 'a-1';
console.log(sku.toUpperCase().padStart(6, '*'), 'tea '.repeat(2).trim(), ' x '.trim().length, 'a,b,,c'.split(','), 'abc'.at(-1));
console.log('naïve café'.length, [...'👍a'].length, '👍a'.length, 'é'.normalize('NFD').length, 'İ'.toLowerCase().length);
console.log('Order #A-1001, #B-2002'.replaceAll('#', 'no. '), 'x'.localeCompare('y'), 'a' < 'B', 'a'.localeCompare('B'));

// regular expressions
const text = 'Orders: #A-1001 (2024-03-05), #B-2002 (2024-12-31), bad: #1';
const re = /#(?<series>[A-Z])-(?<num>\d{4}) \((?<date>\d{4}-\d{2}-\d{2})\)/g;
for (const m of text.matchAll(re)) console.log(m.groups.series, Number(m.groups.num), m.groups.date, m.index);
console.log(text.match(/#\w+/g), /^\d+$/.test('12\n'), /^\d+$/m.test('ab\n12'));
const greedy = '<b>x</b><b>y</b>';
console.log(greedy.match(/<b>.*<\/b>/)[0], greedy.match(/<b>.*?<\/b>/)[0]);
const g = /a/g; console.log(g.test('aa'), g.lastIndex, g.test('aa'), g.lastIndex, g.test('aa'));

// dates
const d = new Date(2024, 0, 31); // month is 0-based
d.setMonth(1);
console.log(d.getMonth(), d.getDate(), new Date('2024-03-05').toISOString(), new Date('2024-03-05T00:00:00').toISOString());
console.log(new Date(0).toISOString(), new Date('garbage').getTime(), Date.UTC(2024, 11, 31) / 86400000);
const day = new Date('2024-03-05T10:00:00Z');
console.log(new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeZone: 'UTC' }).format(day), new Intl.DateTimeFormat('de-DE', { dateStyle: 'full', timeZone: 'Asia/Tokyo' }).format(day));
console.log(new Date(day.getTime() + 24 * 3600 * 1000).toISOString(), typeof Date.now(), new Date(2024, 1, 29).getDate());
```

```text
€1,234.50 1.234,50 € 1.00 3 -2
NaN 12.5 31 ff 0.30000000000000004
***A-1 tea tea 1 [ 'a', 'b', '', 'c' ] c
10 2 3 2 2
Order no. A-1001, no. B-2002 -1 false -1
A 1001 2024-03-05 8
B 2002 2024-12-31 30
[ '#A', '#B', '#1' ] false true
<b>x</b><b>y</b> <b>x</b>
true 1 true 2 false
2 2 2024-03-05T00:00:00.000Z 2024-03-04T23:00:00.000Z
1970-01-01T00:00:00.000Z NaN 20088
5 Mar 2024 Dienstag, 5. März 2024
2024-03-06T10:00:00.000Z number 29
```

### Разбор

- `Intl.NumberFormat` выводит `€1,234.50` для `en-US` и `1.234,50 €` для `de-DE`: разделители и положение знака валюты определяет локаль, а не код программы. Округление `toFixed` работает с двоичным представлением: `(1.005).toFixed(2)` даёт `1.00`, потому что `1.005` хранится как `1.00499999…`; `(2.5).toFixed(0)` даёт `3`, а `Math.round(-2.5)` — `-2` (округление к плюс бесконечности при равенстве).
- `Number("12abc")` — `NaN`, а `Number.parseFloat("12.5kg")` читает числовой префикс и даёт `12.5`; `parseInt("0x1f", 16)` равно `31`. Строгий разбор — `Number`, «выковыривание» числа из текста — `parseFloat`.
- Длина строки — число кодовых единиц UTF-16: `'👍a'.length` равно `3`, хотя символов два, а итерация `[...'👍a']` даёт `2` элемента. Буква `é` в разложенной форме NFD занимает два кодовых значения (`normalize('NFD').length` равно `2`), поэтому визуально одинаковые строки могут быть неравны, пока их не привести к одной форме через `normalize`. Даже `toLowerCase` может изменить длину (`'İ'` превращается в два значения).
- Сравнение `'a' < 'B'` ложно: коды заглавных букв меньше строчных. Для людей нужен `localeCompare`, который учитывает язык (`'a'.localeCompare('B')` равно `-1`).
- Регулярное выражение `/#(?<series>[A-Z])-(?<num>\d{4}) \((?<date>\d{4}-\d{2}-\d{2})\)/g` и метод `matchAll` возвращают по объекту на каждое совпадение: к группам обращаются по имени (`m.groups.series`), а `m.index` показывает позицию. Некорректный номер `#1` не подошёл. Жадный квантификатор `.*` захватил оба тега, ленивый `.*?` — только первый. Выражение с флагом `g` хранит `lastIndex`: повторные `test` на одной и той же строке дают `true`, `true`, `false`, поэтому объект с `g` нельзя переиспользовать в `test` без сброса. Якоря `^` и `$` без флага `m` относятся ко всей строке (`/^\d+$/.test('12\n')` ложно, потому что `$` не пропускает перевод строки).
- Месяц в `new Date(2024, 0, 31)` нумеруется с нуля. `setMonth(1)` на 31 января даёт 2 марта (`getMonth()` равно `2`, `getDate()` — `2`), потому что 31 февраля не существует и дата переливается в следующий месяц. Строка из одной даты `'2024-03-05'` разбирается как UTC (`...T00:00:00.000Z`), а `'2024-03-05T00:00:00'` без пояса — как локальное время (в Берлине на час раньше в UTC: `2024-03-04T23:00:00.000Z`). Некорректная строка даёт `Invalid Date` с `getTime()` равным `NaN`.
- Для показа даты читателю используют `Intl.DateTimeFormat` с явным `timeZone`: один момент `2024-03-05T10:00:00Z` в Токио выглядит как `Dienstag, 5. März 2024` на немецком. Хранить и передавать моменты надёжнее в ISO-строке в UTC (`toISOString`) или в числе миллисекунд (`getTime`).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| показать сумму или дату пользователю | `Intl.NumberFormat`, `Intl.DateTimeFormat` | локаль и пояс |
| хранить момент времени | ISO-строка UTC или миллисекунды | однозначно |
| строгое число из строки | `Number(s)` | `NaN` при мусоре |
| сравнить строки для людей | `localeCompare` | язык |
| сравнить строки с разной нормализацией | `normalize()` | `é` бывает в двух видах |
| найти все совпадения | `matchAll` с флагом `g` | группы и позиции |
| проверка формата целиком | `^...$` | иначе совпадёт часть |
| сложная арифметика дат, пояса | Temporal или библиотека | `Date` неудобен ([продвинутая теория](advanced.ru.md)) |

Сравнение: в C# и Python дата и время делятся на типы с поясом и без, а `Date` в JavaScript — всегда момент в UTC, который только отображается в локальном поясе; новый стандарт Temporal исправляет это (см. [продвинутую теорию](advanced.ru.md)). Регулярные выражения похожи на PCRE и `re` в Python ([Python: строки](../../../python/modules/02-types-and-data-structures/basics.ru.md)), но без рекурсии и атомарных групп.

## Попробуйте сами

1. Что выведет `'1,5'.replace(',', '.') * 2`?
2. Почему `new Date('2024-03-05').getDate()` может вернуть `4` в часовом поясе западнее UTC?
3. Как сделать выражение `/a/g` безопасным для повторных вызовов `test`?

<details>
<summary>Ответы</summary>

1. `3`: `replace` заменяет первую запятую, строка `'1.5'` при умножении приводится к числу.
2. Строка из одной даты разбирается как полночь UTC, а `getDate()` показывает локальный день: к западу от UTC полночь UTC — это ещё 4 марта.
3. Не использовать флаг `g` в `test` или создавать выражение заново перед каждой проверкой, либо сбрасывать `re.lastIndex = 0`.

</details>

## Ошибки новичка

- ❌ Сравнивать строки через `<` для сортировки по алфавиту → ✅ `localeCompare`.
- ❌ `'abc'.length` как число символов для эмодзи → ✅ `[...s].length` (и помнить о графемах, см. [продвинутую теорию](advanced.ru.md#юникод-подробнее)).
- ❌ `toFixed` для денег → ✅ целые минимальные единицы и `Intl.NumberFormat`.
- ❌ Месяц `1` для января в `Date` → ✅ месяцы с нуля.
- ❌ `new Date('2024-01-15')` и `new Date(2024, 0, 15)` как одно и то же → ✅ первое — UTC, второе — местное время.
- ❌ `str.replace('-', '+')` для замены всех → ✅ `replaceAll` или `/-/g`.
- ❌ Ждать от `match` массив с `g` и группами → ✅ для групп всех совпадений `matchAll`.

## Итоги

- Форматирование для пользователя делает `Intl`; хранят данные в нейтральном виде (ISO UTC, целые центы).
- Длина строки — кодовые единицы UTF-16; для символов нужна итерация, для сравнения — `normalize` и `localeCompare`.
- `toFixed` и `Math.round` работают с двоичным представлением; деньги считают целыми.
- Даты: месяц с нуля, дата без времени — UTC, переполнение дней; пояс задаётся при показе.
- Регулярные выражения: именованные группы, `matchAll`, жадные и ленивые квантификаторы, `lastIndex` у флага `g`.

**Дальше:** до сих пор весь код лежал в одном файле. Как разделять программу на модули, подключать и публиковать их, объясняет [модуль 09](../09-modules/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Юникод, `Intl`, `Date`, регулярные выражения подробно
- Ранее: [02 · Типы и значения](../02-types-and-values/overview.ru.md), [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md)

## Источники

- [MDN: String](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String)
- [MDN: Number](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number)
- [MDN: Math](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Math)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
- [MDN: Regular expressions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Regular_expressions)
