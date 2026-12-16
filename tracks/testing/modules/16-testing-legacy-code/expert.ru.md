---
title: "Тесты для унаследованного кода: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Тесты для унаследованного кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Почему эталон, а не ожидания

Когда правил много и они не документированы, перечислить ожидания вручную невозможно. Сгенерируйте много входов, в том числе по краям порогов, и сравните весь вывод. Недетерминированные части (дата, id, порядок) нормализуют или подменяют.

## Если найден баг

Characterization-тест закрепит и его. Не исправляйте молча: заведите задачу и меняйте поведение отдельным коммитом, обновив эталон осознанно.

## Где остановиться

Покрывают только то, что собираются менять. Полное покрытие старой системы редко окупается.

## Справочник

| Задача | Средство |
|---|---|
| зафиксировать вывод | golden master, ApprovalTests, `syrupy`, `Verify` (.NET) |
| подменить время | параметр, `TimeProvider`, шов |
| подменить модуль | `monkeypatch`, `patch` |
| найти пути выполнения | покрытие |
| проверить защиту | мутационное тестирование |
| сравнить старое и новое | параллельный (shadow) запуск |

## Подвохи

### Подвох 1. Эталон перезаписывают не глядя

Обновление эталона без чтения diff превращает тест в пустышку.

### Подвох 2. Мало входов

Без значений по краям порогов изменения проходят незамеченными.

### Подвох 3. Большой рефакторинг одним шагом

При расхождении непонятно, что виновато.

## Чек-лист code review

- [ ] Перед изменением есть тесты на поведение
- [ ] Входы покрывают пороги и пустые случаи
- [ ] Эталон прочитан и под контролем версий
- [ ] Правки для швов минимальны
- [ ] Изменение поведения отдельным коммитом
- [ ] Шаги маленькие

## Вопросы с собеседований

**1. Что такое legacy code по Фезерсу?**

<details><summary>Ответ</summary>

Код без тестов.

</details>

**2. Что такое characterization test?**

<details><summary>Ответ</summary>

Тест, описывающий текущее поведение.

</details>

**3. Что такое golden master?**

<details><summary>Ответ</summary>

Сохранённый эталонный вывод для сравнения.

</details>

**4. Что такое seam?**

<details><summary>Ответ</summary>

Место, где поведение можно подменить без правки этого места.

</details>

**5. Подвох: исправлять ли найденный баг сразу?**

<details><summary>Ответ</summary>

Нет, отдельно и осознанно.

</details>

**6. Что такое sprout method?**

<details><summary>Ответ</summary>

Новая логика в отдельной тестируемой функции.

</details>

**7. Что делать с текущим временем в эталоне?**

<details><summary>Ответ</summary>

Подменить.

</details>

**8. Сколько покрывать?**

<details><summary>Ответ</summary>

Что меняете и что вокруг.

</details>

**9. Чем поможет git?**

<details><summary>Ответ</summary>

Маленькие коммиты и быстрый откат.

</details>

**10. Как проверить качество защиты?**

<details><summary>Ответ</summary>

Мутациями или намеренной поломкой.

</details>

## Шпаргалка

```text
1 pin behaviour  2 find a seam  3 refactor in small steps
golden master: record -> read -> commit -> compare
behaviour change = separate commit
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
