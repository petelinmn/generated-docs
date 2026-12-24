---
title: "Strings, numbers, dates, regular expressions: basics"
lang: en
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

# Strings, numbers, dates, regular expressions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and values](../02-types-and-values/overview.en.md), [07 · Arrays and collections](../07-arrays-and-collections/overview.en.md) · **Time:** ~3 h

All examples were run on Node.js 24.15 in an ES module file. The machine's time zone in the experiments is UTC+4 (`Asia/Yerevan`): results that depend on local time are noted with a caveat.

## What this module is about

A receipt, a letter to a customer and log parsing are work with strings, numbers, dates and patterns. The module explains strings as sequences of UTF-16 code units, formatting numbers and dates through `Intl`, the design of `Date` and the basics of regular expressions. Converting strings to numbers and rounding from [module 02](../02-types-and-values/basics.en.md) are supplemented here with formatting; the formatted results go into the order lines from [module 07](../07-arrays-and-collections/basics.en.md).

By the end of the module the reader can:

- format amounts and dates for different languages through `Intl`;
- take into account that a string length is counted in code units, not characters;
- create and parse dates without falling into time-zone traps;
- write regular expressions with named groups and find all matches.

## Why it matters

Text, numbers, dates and patterns appear in every program: input handling, output formatting, logs, APIs.

## Strings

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

- Strings are immutable: `trim`, `replace` and others return a **new** string.
- `replace` with a plain string replaces only the **first** occurrence, `replaceAll` replaces all.
- `slice(start, end)` accepts negative indexes; `substring(3, 1)` swaps the bounds and returns `'el'`.
- `padStart`/`padEnd` pad to a length, `repeat` repeats.

### Comparing strings

```js
console.log('abc' < 'abd', 'a' < 'B', 'a'.localeCompare('B'));
console.log(['ä', 'a', 'z'].sort(), ['ä', 'a', 'z'].sort((x, y) => x.localeCompare(y, 'de')), 'ß'.toUpperCase());
```

```text
true false -1
[ 'a', 'z', 'ä' ] [ 'a', 'ä', 'z' ] SS
```

- The operators `<`, `>` compare character **codes**: all capitals come before lowercase letters (`'a' < 'B'` is `false`), and `'ä'` ends up after `'z'`.
- `localeCompare` compares by language rules and returns a negative number, `0` or a positive number; use it (or `Intl.Collator`) to sort alphabetically.
- Case conversion depends on the language: `'ß'.toUpperCase()` is `'SS'`.

### Unicode: a first look

```js
const e = '😀', acc = 'é';
console.log(e.length, [...e].length, e.codePointAt(0).toString(16), String.fromCodePoint(0x1F600));
console.log(acc.length, acc.normalize().length, acc === 'é', acc.normalize() === 'é');
```

```text
2 1 1f600 😀
2 1 false true
```

- An emoji takes **two** code units (`length` is `2`) but one character (code point): `[...e].length` is `1`.
- The same visible character `é` can be written as one character or as `e` + a "combining accent"; `normalize()` brings them to one form, otherwise `===` will not work.

### Template literals

```js
const a = 1, b = 2;
console.log(`sum: ${a + b}`, `line1
line2`.split('\n').length);
```

```text
sum: 3 2
```

In backticks you can substitute expressions `${...}` and write multi-line text.

## Numbers

### Formatting

```js
console.log((1234.5678).toFixed(2), (0.000001234).toExponential(2), (1234.5678).toPrecision(6), (255).toString(16), (255).toString(2), Number('0b101'));
console.log(Math.round(1.005 * 100) / 100, +(1.005).toFixed(2), 0.1 + 0.7, (0.1 + 0.7) * 10, Math.floor((0.1 + 0.7) * 10));
```

```text
1234.57 1.23e-6 1234.57 ff 11111111 5
1 1 0.7999999999999999 7.999999999999999 7
```

- `toFixed(n)` rounds to `n` digits and **returns a string**; `toPrecision(n)` — to `n` significant digits; `toExponential(n)` — exponential notation.
- `toString(radix)` converts to another number system (`'ff'`, `'11111111'`).
- Because of the binary representation `1.005` is stored as `1.00499…`, so rounding gives `1.00`, and `(0.1 + 0.7) * 10` is `7.999…`, so `Math.floor` gives `7`. For money count in integer minimal units ([module 02](../02-types-and-values/expert.en.md#numbers-ieee-754)).

### Math

```js
console.log(Math.round(2.5), Math.round(-2.5), Math.trunc(-2.7), Math.floor(-2.7), Math.ceil(-2.2), Math.sign(-3), Math.hypot(3, 4), Math.cbrt(27));
console.log(Math.max(), Math.min(), Math.max(...[1, NaN]), 2 ** 10, 2 ** -1, (-8) ** (1 / 3), 5 % 3, -5 % 3, 5.5 % 2);
```

```text
3 -2 -2 -3 -2 -1 5 3
-Infinity Infinity NaN 1024 0.5 NaN 2 -2 1.5
```

- `Math.round` rounds a half **up** (toward `+∞`): `2.5` → `3`, `-2.5` → `-2`.
- `trunc` drops the fractional part, `floor` rounds down, `ceil` rounds up.
- `Math.max()` with no arguments is `-Infinity`, `Math.min()` is `Infinity`; any `NaN` gives `NaN`.
- `%` keeps the sign of the dividend: `-5 % 3` is `-2`.

## Intl: formatting by language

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

The rules for separators and currencies depend on the language (`de-DE` — a dot for thousands and a comma for the fractional part). More in the [advanced theory](advanced.en.md#intl-in-detail).

## Date: the basics

`Date` is a moment in time in milliseconds from `1970-01-01T00:00:00Z`:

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

- Months are numbered **from zero** (`getUTCMonth()` is `0` for January); `getUTCDay()` is the weekday (`0` is Sunday).
- `toISOString()` is the standard string in UTC; `getTime()` is milliseconds; `Date.now()` is the current moment.
- Going out of range "overflows": `setUTCMonth(1)` for 31 January gives `2 March` (February 2024 has no 31st); `new Date(2024, 1, 0)` is the "zero day" of February, that is, 31 January.

```js
console.log(new Date('nope').getTime(), String(new Date(NaN)));
console.log(new Date('2024-03-10T12:00:00Z') - new Date('2024-03-09T12:00:00Z'));
```

```text
NaN Invalid Date
86400000
```

- An invalid date is `Invalid Date` with `getTime()` equal to `NaN`.
- The difference of dates is a number of milliseconds (`86400000` is one day).

## Regular expressions: the basics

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

- `/…/flags` is a literal; `\d` is a digit, `+` is "one or more", `(…)` is a capture group.
- `match` without `g` returns the first match with groups (`m[1]`) and `index`; with `g` an array of all matches without groups; no match gives `null`.
- `replace(re, string)` understands `$1`, `$2` (group numbers); a function can be passed.
- `test` returns `true`/`false`, `split` accepts a regular expression, `search` returns an index or `-1`.
- Flags: `g` — all matches, `i` — case-insensitive.

## An analogy: a printing press and a translator

A value is a "raw" answer: the number `1234.5` and a moment in time. Its look depends on the reader: an American receipt, a German invoice, a Japanese calendar. `Intl` is a translator who knows the rules of every country. A regular expression is a stencil: laid over text, everything that falls into the slots is extracted. A date is a mark on a shared timeline, and a time zone is merely a way to show it.

```mermaid
flowchart LR
    V["1234.5 EUR"] --> I["Intl.NumberFormat"]
    I --> A["en-US: €1,234.50"]
    I --> B["de-DE: 1.234,50 €"]
    X["2024-03-05T10:00:00Z"] --> F["Intl.DateTimeFormat"]
    F --> C["en-GB: 5 Mar 2024"]
    F --> E["de-DE, Tokyo: Dienstag, 5. März 2024"]
```

## A scenario: receipt text: numbers, strings, dates and order number parsing

The file `receipt.js` formats amounts for two locales, checks typical surprises of numbers and strings, parses order numbers with a regular expression with named groups and shows the behaviour of dates. The time zone is set in the first line (`Europe/Berlin`) so that the output does not depend on the computer:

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

### Walkthrough

- `Intl.NumberFormat` prints `€1,234.50` for `en-US` and `1.234,50 €` for `de-DE`: separators and the position of the currency sign are determined by the locale, not the program code. `toFixed` rounding works with the binary representation: `(1.005).toFixed(2)` gives `1.00` because `1.005` is stored as `1.00499999…`; `(2.5).toFixed(0)` gives `3` while `Math.round(-2.5)` gives `-2` (rounding toward positive infinity on a tie).
- `Number("12abc")` is `NaN` while `Number.parseFloat("12.5kg")` reads the numeric prefix and gives `12.5`; `parseInt("0x1f", 16)` equals `31`. Strict parsing is `Number`, "picking out" a number from text is `parseFloat`.
- A string length is the number of UTF-16 code units: `'👍a'.length` equals `3` although there are two characters, and iteration `[...'👍a']` gives `2` elements. The letter `é` in decomposed NFD form takes two code values (`normalize('NFD').length` equals `2`), so visually identical strings can be unequal until they are brought to one form with `normalize`. Even `toLowerCase` can change the length (`'İ'` turns into two values).
- The comparison `'a' < 'B'` is false: codes of capital letters are smaller than lowercase ones. For people `localeCompare` is needed, which takes the language into account (`'a'.localeCompare('B')` equals `-1`).
- The regular expression `/#(?<series>[A-Z])-(?<num>\d{4}) \((?<date>\d{4}-\d{2}-\d{2})\)/g` and the `matchAll` method return an object for each match: groups are accessed by name (`m.groups.series`) and `m.index` shows the position. The invalid number `#1` did not fit. The greedy quantifier `.*` grabbed both tags, the lazy `.*?` only the first. An expression with the `g` flag keeps `lastIndex`: repeated `test` calls on the same string give `true`, `true`, `false`, so an object with `g` cannot be reused in `test` without a reset. The anchors `^` and `$` without the `m` flag refer to the whole string (`/^\d+$/.test('12\n')` is false because `$` does not skip a line break).
- The month in `new Date(2024, 0, 31)` is numbered from zero. `setMonth(1)` on 31 January gives 2 March (`getMonth()` equals `2`, `getDate()` equals `2`) because 31 February does not exist and the date overflows into the next month. A date-only string `'2024-03-05'` is parsed as UTC (`...T00:00:00.000Z`) while `'2024-03-05T00:00:00'` without a zone is parsed as local time (in Berlin one hour earlier in UTC: `2024-03-04T23:00:00.000Z`). An invalid string gives `Invalid Date` with `getTime()` equal to `NaN`.
- To show a date to a reader `Intl.DateTimeFormat` with an explicit `timeZone` is used: the same moment `2024-03-05T10:00:00Z` in Tokyo looks like `Dienstag, 5. März 2024` in German. Storing and passing moments is more reliable as an ISO string in UTC (`toISOString`) or as a number of milliseconds (`getTime`).

## When to use what

| Task | Solution | Why |
|---|---|---|
| show an amount or a date to a user | `Intl.NumberFormat`, `Intl.DateTimeFormat` | locale and zone |
| store a moment in time | an ISO UTC string or milliseconds | unambiguous |
| a strict number from a string | `Number(s)` | `NaN` on garbage |
| compare strings for people | `localeCompare` | language |
| compare strings with different normalization | `normalize()` | `é` comes in two forms |
| find all matches | `matchAll` with the `g` flag | groups and positions |
| a whole-format check | `^...$` | otherwise a part matches |
| complex date arithmetic, zones | Temporal or a library | `Date` is awkward ([advanced theory](advanced.en.md)) |

Comparison: in C# and Python date and time are split into types with and without a zone, while `Date` in JavaScript is always a moment in UTC that is merely displayed in a local zone; the new Temporal standard fixes this (see the [advanced theory](advanced.en.md)). Regular expressions resemble PCRE and `re` in Python ([Python: strings](../../../python/modules/02-types-and-data-structures/basics.en.md)) but without recursion and atomic groups.

## Try it yourself

1. What will `'1,5'.replace(',', '.') * 2` print?
2. Why can `new Date('2024-03-05').getDate()` return `4` in a time zone west of UTC?
3. How to make the expression `/a/g` safe for repeated `test` calls?

<details>
<summary>Answers</summary>

1. `3`: `replace` replaces the first comma and the string `'1.5'` is converted to a number on multiplication.
2. A date-only string is parsed as midnight UTC while `getDate()` shows the local day: west of UTC midnight UTC is still 4 March.
3. Do not use the `g` flag with `test`, or create the expression anew before each check, or reset `re.lastIndex = 0`.

</details>

## Beginner mistakes

- ❌ Comparing strings with `<` to sort alphabetically → ✅ `localeCompare`.
- ❌ `'abc'.length` as the number of characters for an emoji → ✅ `[...s].length` (and remember graphemes, see the [advanced theory](advanced.en.md#unicode-in-detail)).
- ❌ `toFixed` for money → ✅ integer minimal units and `Intl.NumberFormat`.
- ❌ Month `1` for January in `Date` → ✅ months from zero.
- ❌ `new Date('2024-01-15')` and `new Date(2024, 0, 15)` as the same thing → ✅ the first is UTC, the second is local time.
- ❌ `str.replace('-', '+')` to replace all → ✅ `replaceAll` or `/-/g`.
- ❌ Expecting `match` with `g` and groups to return an array of them → ✅ for the groups of all matches use `matchAll`.

## Summary

- Formatting for the user is done by `Intl`; data is stored in a neutral form (ISO UTC, whole cents).
- A string length is UTF-16 code units; characters need iteration, comparison needs `normalize` and `localeCompare`.
- `toFixed` and `Math.round` work with the binary representation; money is calculated in integers.
- Dates: months from zero, a date without time is UTC, day overflow; the zone is set when displaying.
- Regular expressions: named groups, `matchAll`, greedy and lazy quantifiers, `lastIndex` with the `g` flag.

**Next:** so far all the code has lain in one file. How to divide a program into modules, connect and publish them is explained by [module 09](../09-modules/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — Unicode, `Intl`, `Date`, regular expressions in detail
- Earlier: [02 · Types and values](../02-types-and-values/overview.en.md), [07 · Arrays and collections](../07-arrays-and-collections/overview.en.md)

## Sources

- [MDN: String](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/String)
- [MDN: Number](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Number)
- [MDN: Math](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Math)
- [MDN: Date](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Date)
- [MDN: Regular expressions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Regular_expressions)
