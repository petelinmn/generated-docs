---
title: "Квиз: 11 · Native AOT и обрезка"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 11 · Native AOT и обрезка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что оставляет обрезка?

- A) все открытые типы
- B) код, достижимый от точки входа
- C) код, покрытый тестами
- D) только код программы без библиотек

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Чего нет в программе Native AOT?

- A) сборщика мусора
- B) JIT-компилятора
- C) исключений
- D) потоков

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Кому AOT полезнее всего?

- A) сервису, который работает неделями
- B) утилите, которую запускают тысячи раз в день
- C) приложению WPF
- D) программе с подключаемыми модулями

<details>
<summary>Ответ</summary>


**B.** Главный выигрыш — запуск. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 После обрезки `Type.GetType("Winter")` вернул `null`. Почему?

<details>
<summary>Ответ</summary>


Ни одна строка кода не упоминала `Winter`, и класс удалён. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Тесты прошли, предупреждение IL2057 осталось. Можно выпускать?

<details>
<summary>Ответ</summary>


Нет: тесты проверили одни имена, у пользователя будут другие. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что обещает `[DynamicallyAccessedMembers(PublicProperties)]` на параметре `Type`?

- A) тип будет загружен
- B) открытые свойства переданного типа сохранятся
- C) свойства станут быстрее
- D) предупреждение будет скрыто

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем заменить `new Regex(pattern)` с постоянным образцом?

<details>
<summary>Ответ</summary>


`[GeneratedRegex]`: код поиска создаётся при сборке. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Метод нельзя исправить. Какой атрибут поставить?

- A) `[UnconditionalSuppressMessage]`
- B) `[RequiresUnreferencedCode]`
- C) `[Obsolete]`
- D) никакой

<details>
<summary>Ответ</summary>


**B.** Вызывающий узнает об опасности. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Почему файловая программа показывает предупреждения AOT без публикации?

<details>
<summary>Ответ</summary>


В ней по умолчанию `PublishAot=true`, и анализаторы включены. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Библиотека компилирует деревья выражений. Что будет под AOT?

- A) исключение
- B) правильный результат, но медленно
- C) неверный результат
- D) ошибка сборки

<details>
<summary>Ответ</summary>


**B.** Выражение интерпретируется. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Зачем проверять `RuntimeFeature.IsDynamicCodeSupported`?

<details>
<summary>Ответ</summary>


Чтобы с JIT создавать код, а без него идти другим путём; при сборке AOT лишняя ветка удаляется. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему библиотеке мало анализатора?

<details>
<summary>Ответ</summary>


Он видит только её код. Зависимости целиком проверяет публикация тестовой программы. → [Экспертная теория](expert.ru.md)


</details>
