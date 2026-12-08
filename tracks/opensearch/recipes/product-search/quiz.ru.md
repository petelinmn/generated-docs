---
title: "Квиз: Поиск по каталогу товаров"
lang: ru
track: opensearch
kind: recipe
doc: quiz
slug: product-search
part: 2
tags: [opensearch, product-search, faceted-search, autocomplete, relevance]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-08
---

# Квиз: Поиск по каталогу товаров

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `name^3`?

- A) Ищет три поля
- B) Увеличивает вес совпадений в `name`
- C) Требует три совпадения
- D) Ограничивает тремя хитами

<details><summary>Ответ</summary>

**B.** Это boost поля.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда поместить условие «есть в наличии»?

- A) `should`
- B) `highlight`
- C) `filter`
- D) `must`

<details><summary>Ответ</summary>

**C.** Это отсечение без оценки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему `Notebook Air` найден по `laptop`?

- A) Стемминг
- B) Fuzziness
- C) Случайность
- D) Синонимы поискового анализатора

<details><summary>Ответ</summary>

**D.** `laptop, notebook`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что защищает от лишних полей в документе?

- A) `dynamic: strict`
- B) `number_of_replicas`
- C) `scaling_factor`
- D) Алиас

<details><summary>Ответ</summary>

**A.** Документ будет отклонён.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Счётчики брендов не должны меняться при выборе бренда. Как?

- A) `collapse`
- B) `post_filter`
- C) `filter` в `bool`
- D) `min_score`

<details><summary>Ответ</summary>

**B.** Агрегации считаются до него.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что сломается, если `edge_ngram` применить и к запросу?

- A) Ошибка отображения
- B) Подсветка исчезнет
- C) Совпадений станет слишком много
- D) Ничего не найдётся

<details><summary>Ответ</summary>

**C.** Запрос распадётся на короткие префиксы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как переключить поиск на новый индекс без простоя?

- A) Удалить старый и создать заново
- B) Переименовать индекс
- C) Перезапустить узел
- D) Атомарно переключить алиас

<details><summary>Ответ</summary>

**D.** `_aliases` выполняет действия вместе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `fuzziness: AUTO` для слова из двух букв:

- A) Ни одной правки
- B) Одна
- C) Две
- D) Любое число

<details><summary>Ответ</summary>

**A.** Короткие слова должны совпасть точно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что вернёт `hits.total` при `collapse`?

- A) Ноль
- B) Все совпавшие документы
- C) Число групп
- D) Размер страницы

<details><summary>Ответ</summary>

**B.** Группировка не влияет на total.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как проверить, что новый вес не ухудшил поиск?

- A) Увеличить шарды
- B) Проверить `green`
- C) Прогнать оценённые запросы
- D) Посмотреть на `took`

<details><summary>Ответ</summary>

**C.** Нужна метрика качества.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему нельзя принимать `query_string` от пользователя?

- A) Он не умеет поиск
- B) Он устарел и удалён
- C) Он только для чисел
- D) Ошибки синтаксиса и дорогие запросы

<details><summary>Ответ</summary>

**D.** Нужен контролируемый запрос.
→ [Экспертная теория](expert.ru.md)

</details>
