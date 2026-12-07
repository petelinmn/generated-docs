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
updated: 2026-12-07
---

# Квиз: Поиск по каталогу товаров

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда поместить условие «есть в наличии»?

- A) `highlight`
- B) `filter`
- C) `must`
- D) `should`

<details><summary>Ответ</summary>

**B.** Это отсечение без оценки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему `Notebook Air` найден по `laptop`?

- A) Fuzziness
- B) Случайность
- C) Синонимы поискового анализатора
- D) Стемминг

<details><summary>Ответ</summary>

**C.** `laptop, notebook`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что защищает от лишних полей в документе?

- A) `number_of_replicas`
- B) `scaling_factor`
- C) Алиас
- D) `dynamic: strict`

<details><summary>Ответ</summary>

**D.** Документ будет отклонён.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Счётчики брендов не должны меняться при выборе бренда. Как?

- A) `post_filter`
- B) `filter` в `bool`
- C) `min_score`
- D) `collapse`

<details><summary>Ответ</summary>

**A.** Агрегации считаются до него.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что сломается, если `edge_ngram` применить и к запросу?

- A) Подсветка исчезнет
- B) Совпадений станет слишком много
- C) Ничего не найдётся
- D) Ошибка отображения

<details><summary>Ответ</summary>

**B.** Запрос распадётся на короткие префиксы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как переключить поиск на новый индекс без простоя?

- A) Переименовать индекс
- B) Перезапустить узел
- C) Атомарно переключить алиас
- D) Удалить старый и создать заново

<details><summary>Ответ</summary>

**C.** `_aliases` выполняет действия вместе.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `fuzziness: AUTO` для слова из двух букв:

- A) Одна
- B) Две
- C) Любое число
- D) Ни одной правки

<details><summary>Ответ</summary>

**D.** Короткие слова должны совпасть точно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что вернёт `hits.total` при `collapse`?

- A) Все совпавшие документы
- B) Число групп
- C) Размер страницы
- D) Ноль

<details><summary>Ответ</summary>

**A.** Группировка не влияет на total.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как проверить, что новый вес не ухудшил поиск?

- A) Проверить `green`
- B) Прогнать оценённые запросы
- C) Посмотреть на `took`
- D) Увеличить шарды

<details><summary>Ответ</summary>

**B.** Нужна метрика качества.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему нельзя принимать `query_string` от пользователя?

- A) Он устарел и удалён
- B) Он только для чисел
- C) Ошибки синтаксиса и дорогие запросы
- D) Он не умеет поиск

<details><summary>Ответ</summary>

**C.** Нужен контролируемый запрос.
→ [Экспертная теория](expert.ru.md)

</details>
