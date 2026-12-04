---
title: "Квиз: Исключения и контекстные менеджеры"
lang: ru
track: python
kind: module
doc: quiz
slug: 06-exceptions-and-context-managers
part: 1
tags: [exceptions,error-handling,exception-chaining,exception-groups,context-managers,contextlib]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Исключения и контекстные менеджеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `def f(): try: return "try" finally: print("finally")`. Что выведет `print(f())`?

- A) Только `finally`
- B) `finally`, затем `try`
- C) `try`, затем `finally`
- D) Только `try`

<details><summary>Ответ</summary>

**B.** `finally` выполняется до возврата значения вызывающему.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда выполняется `else` у `try`?

- A) Всегда
- B) После `finally`
- C) Если в `try` не было исключения
- D) Если исключение не перехвачено

<details><summary>Ответ</summary>

**C.** `finally` — всегда, `else` — только при успехе.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как читать traceback?

- A) Сверху вниз: первая строка — причина
- B) Только первую строку
- C) Порядок не важен
- D) Снизу вверх: последняя строка — тип и сообщение

<details><summary>Ответ</summary>

**D.** Выше — цепочка вызовов.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 От какого класса наследовать своё исключение?

- A) `Exception`
- B) `BaseException`
- C) `object`
- D) `RuntimeError` — всегда

<details><summary>Ответ</summary>

**A.** `BaseException` — для системных.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что гарантирует `with open(...) as f:`?

- A) Файл не будет создан
- B) Файл закроется при выходе из блока, даже при исключении
- C) Исключения внутри блока подавляются
- D) Файл откроется только для чтения

<details><summary>Ответ</summary>

**B.** `__exit__` вызывается всегда.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Чем `raise B from a` отличается от `raise B` внутри `except`?

- A) `from` подавляет `a`
- B) Без `from` исключение `a` теряется полностью
- C) `from` задаёт явную причину `__cause__`
- D) Ничем

<details><summary>Ответ</summary>

**C.** Без `from` остаётся неявный `__context__`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `__exit__` вернул `True`. Что с исключением из блока?

- A) Пробрасывается дальше
- B) Превращается в `RuntimeError`
- C) Блок выполняется заново
- D) Подавлено, выполнение идёт после `with`

<details><summary>Ответ</summary>

**D.** Истинное значение подавляет исключение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `try/finally` вокруг `yield` в `@contextmanager`?

- A) Чтобы код выхода выполнился и при исключении в блоке
- B) Иначе генератор не запустится
- C) Для скорости
- D) Это необязательно

<details><summary>Ответ</summary>

**A.** Исключение возникает в точке `yield`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `except* ValueError` с `ExceptionGroup` из ValueError и TypeError?

- A) `SyntaxError`
- B) Обрабатывает ValueError, TypeError распространяется дальше
- C) Обрабатывает всю группу
- D) Не срабатывает

<details><summary>Ответ</summary>

**B.** Необработанная часть группы идёт дальше.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что делает голый `raise` в `except`?

- A) `SyntaxError`
- B) Подавляет исключение
- C) Пробрасывает то же исключение с исходным traceback
- D) Поднимает `RuntimeError`

<details><summary>Ответ</summary>

**C.** Удобно после логирования.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Цикл с `except:` вызывает `sys.exit(0)`. Что будет?

- A) Программа завершится
- B) `SyntaxError`
- C) Бесконечная рекурсия
- D) `SystemExit` перехвачен, программа не завершится

<details><summary>Ответ</summary>

**D.** Голый `except` ловит `BaseException`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что выведет `print(e)` после блока `except ZeroDivisionError as e:`?

- A) `NameError`: имя удалено
- B) Сообщение исключения
- C) `None`
- D) Пустую строку

<details><summary>Ответ</summary>

**A.** Python делает `del e`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `assert` не подходит для проверки входных данных?

- A) Он не работает в функциях
- B) С `-O` проверки удаляются
- C) Он медленный
- D) Он ловит только `TypeError`

<details><summary>Ответ</summary>

**B.** Используйте `if … raise`.
→ [Экспертная теория](expert.ru.md)

</details>
