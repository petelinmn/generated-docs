---
title: "Квиз: Typer"
lang: ru
track: python
kind: library
doc: quiz
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Typer

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем станет параметр `name: str` без значения по умолчанию?

- A) Переменной окружения
- B) Обязательным позиционным аргументом
- C) Опцией `--name`
- D) Флагом

<details><summary>Ответ</summary>

**B.** Со значением по умолчанию — опция.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Во что превращается `shout: bool = False`?

- A) Аргумент
- B) Ошибку
- C) Флаги `--shout/--no-shout`
- D) `--shout true`

<details><summary>Ответ</summary>

**C.** Булевы опции — флаги.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой код выхода при неверном типе опции?

- A) 1
- B) 0
- C) 127
- D) 2

<details><summary>Ответ</summary>

**D.** Ошибка использования.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как завершить команду с кодом 3?

- A) `raise typer.Exit(code=3)`
- B) `return 3`
- C) `typer.echo(3)`
- D) `raise typer.Abort(3)`

<details><summary>Ответ</summary>

**A.** `return` не меняет код.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Где обработать `--verbose` для всех подкоманд?

- A) Нельзя
- B) В `@app.callback()`
- C) В каждой команде
- D) В `__main__`

<details><summary>Ответ</summary>

**B.** Callback выполняется до подкоманды.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как протестировать команду без запуска процесса?

- A) `app.test()`
- B) Только вручную
- C) `CliRunner().invoke(app, [...])`
- D) `subprocess.run` обязательно

<details><summary>Ответ</summary>

**C.** Проверяются `exit_code` и `output`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как ограничить выбор формата `text`/`json`?

- A) `str` и `if`
- B) `min`/`max`
- C) `Path`
- D) Тип `Enum`

<details><summary>Ответ</summary>

**D.** Enum → варианты в справке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что верно для Typer 0.26+?

- A) Включает собственную копию кода Click и не зависит от пакета `click`
- B) Требует пакет `click` 8.x
- C) Построен на argparse
- D) Построен на docopt

<details><summary>Ответ</summary>

**A.** Плагины Click с ним не работают; классы — из `typer._click`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Зачем `is_eager=True` у `--version`?

- A) Взять из окружения
- B) Обработать раньше остальных параметров
- C) Сделать обязательной
- D) Скрыть из справки

<details><summary>Ответ</summary>

**B.** Работает даже без обязательных параметров.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какой код у `typer.Abort()`?

- A) 0
- B) 130
- C) 1
- D) 2

<details><summary>Ответ</summary>

**C.** Отмена — 1.
→ [Экспертная теория](expert.ru.md)

</details>
