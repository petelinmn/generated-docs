---
title: "Квиз: CLI-приложение"
lang: ru
track: python
kind: recipe
doc: quiz
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# Квиз: CLI-приложение

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда писать результат команды и куда ошибки?

- A) В файл
- B) Результат в stdout, ошибки в stderr
- C) Всё в stdout
- D) Всё в stderr

<details><summary>Ответ</summary>

**B.** Иначе `| jq` получит и ошибки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает код выхода 0?

- A) Неверное использование
- B) Прервано
- C) Успех
- D) Ошибка

<details><summary>Ответ</summary>

**C.** Любой ненулевой — неуспех.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему функцию-команду `list` лучше назвать `list_`?

- A) Это требование Typer
- B) Для скорости
- C) Нет разницы
- D) Чтобы не затенять встроенный `list`

<details><summary>Ответ</summary>

**D.** Имя команды задаёт `@app.command("list")`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `no_args_is_help=True`?

- A) Справку при запуске без аргументов
- B) Отключает справку
- C) Запрещает аргументы
- D) Включает цвет

<details><summary>Ответ</summary>

**A.** Иначе пользователь увидит ошибку.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что создаёт `[project.scripts] notes = "notes_cli.main:app"`?

- A) Переменную окружения
- B) Команду `notes` при установке пакета
- C) Импорт `notes`
- D) Тест

<details><summary>Ответ</summary>

**B.** Точка входа — `модуль:объект`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как в тесте подменить путь к данным?

- A) Удалять файл вручную
- B) Запускать только на CI
- C) `monkeypatch.setenv("NOTES_FILE", ...)`
- D) Править исходник

<details><summary>Ответ</summary>

**C.** Путь берётся из окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем режим `--json`?

- A) Для красоты
- B) Для ускорения
- C) Для цвета
- D) Для скриптов: стабильный машинный формат

<details><summary>Ответ</summary>

**D.** Таблица для человека, JSON для программ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой код выхода у неверных параметров в Typer?

- A) 2
- B) 1
- C) 0
- D) 255

<details><summary>Ответ</summary>

**A.** Ошибка использования.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как ускорить `--help` у CLI с тяжёлыми зависимостями?

- A) Ничего нельзя
- B) Импортировать тяжёлое внутри команд
- C) Отключить Rich
- D) Использовать `-O`

<details><summary>Ответ</summary>

**B.** Измерять — `-X importtime`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что произойдёт при двух одновременных `notes add`?

- A) ОС заблокирует
- B) Ничего
- C) Один может перезаписать другой — нужна блокировка или БД
- D) Typer поставит их в очередь

<details><summary>Ответ</summary>

**C.** Чтение-изменение-запись не атомарно.
→ [Экспертная теория](expert.ru.md)

</details>
