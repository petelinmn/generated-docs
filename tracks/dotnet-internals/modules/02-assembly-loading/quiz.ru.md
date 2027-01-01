---
title: "Квиз: 02 · Загрузка сборок"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Загрузка сборок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где записано, какая версия .NET нужна программе?

- A) `app.deps.json`
- B) `app.runtimeconfig.json`
- C) `app.pdb`
- D) в реестре

<details>
<summary>Ответ</summary>


**B.** В `deps.json` — библиотеки. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Когда обнаружится отсутствие библиотеки, загружаемой по имени?

- A) при сборке
- B) при входе в метод, который её использует
- C) через минуту
- D) никогда

<details>
<summary>Ответ</summary>


**B.** Загрузка ленивая. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `try/catch` внутри метода не поймал `FileNotFoundException`. Почему?

<details>
<summary>Ответ</summary>


Метод не скомпилировался, и до `try` дело не дошло. Ловят в вызывающем методе. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Нужен .NET 11.0.0, установлен 11.0.7. Запустится ли программа?

<details>
<summary>Ответ</summary>


Да: исправления подходят автоматически. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 `BadImageFormatException` — скорее всего…

- A) нет файла
- B) файл не сборка .NET или другой разрядности
- C) не хватает памяти
- D) устаревший пакет

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему плагин не показал ни скидки, ни ошибки?

- A) контекст выгружен
- B) контракт лежит в его папке, и интерфейсы — разные типы
- C) плагин собран в Release
- D) не хватает прав

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вернуть из `Load` для общей сборки?

- A) исключение
- B) `null`
- C) сборку из папки плагина
- D) пустую сборку

<details>
<summary>Ответ</summary>


**B.** Её найдёт основной контекст, и тип будет общим. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `Unload` вызван, а память не освободилась. Назовите две причины.

<details>
<summary>Ответ</summary>


Подписка на событие, работающий поток или таймер, статический кэш, переменная в активном методе. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Плагин пришёл от незнакомой компании. Достаточно ли контекста?

<details>
<summary>Ответ</summary>


Нет: код имеет все права процесса. Нужен отдельный процесс или контейнер. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Библиотека загружена в два контекста. Сколько у неё статических счётчиков?

<details>
<summary>Ответ</summary>


Два, по одному на контекст. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Какой вызов создаёт новый контекст на каждый путь?

- A) `Assembly.Load`
- B) `Assembly.LoadFrom`
- C) `Assembly.LoadFile`
- D) `Type.GetType`

<details>
<summary>Ответ</summary>


**C.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Чем безопасно заменить `Assembly.Location` для поиска файлов рядом с программой?

<details>
<summary>Ответ</summary>


`AppContext.BaseDirectory`: `Location` пуст в однофайловой публикации. → [Экспертная теория](expert.ru.md)


</details>
