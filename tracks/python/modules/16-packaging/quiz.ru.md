---
title: "Квиз: Упаковка и публикация"
lang: ru
track: python
kind: module
doc: quiz
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Упаковка и публикация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что получается после `uv build`?

- A) Виртуальное окружение
- B) sdist (`.tar.gz`) и wheel (`.whl`) в `dist/`
- C) Только `.exe`
- D) `uv.lock`

<details><summary>Ответ</summary>

**B.** Оба архива — для публикации.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где задаётся консольная команда пакета?

- A) `__main__.py` обязательно
- B) `uv.lock`
- C) `[project.scripts]`
- D) `[build-system]`

<details><summary>Ответ</summary>

**C.** Установщик создаёт исполняемый файл.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как в коде узнать версию установленного пакета `greet`?

- A) `greet.__version__` есть всегда
- B) `sys.version`
- C) Прочитать `pyproject.toml`
- D) `importlib.metadata.version("greet")`

<details><summary>Ответ</summary>

**D.** Метаданные установки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем wheel отличается от sdist?

- A) Wheel ставится без сборки
- B) Wheel содержит только тесты
- C) sdist быстрее ставится
- D) Ничем

<details><summary>Ответ</summary>

**A.** sdist сначала собирается в wheel.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что указывает `[build-system]`?

- A) Адрес PyPI
- B) Бэкенд сборки и его зависимости
- C) Зависимости приложения
- D) Версию Python

<details><summary>Ответ</summary>

**B.** PEP 517/518.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какие версии подходят под `~=1.4.2`?

- A) Только 1.4.2
- B) 1.4.1 и выше
- C) 1.4.2 и 1.4.9, но не 1.5.0
- D) Любая 1.x

<details><summary>Ответ</summary>

**C.** `>=1.4.2, ==1.4.*`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Куда поместить `pytest` в проекте-библиотеке?

- A) В `dependencies`
- B) В extras `test` обязательно
- C) В `[build-system] requires`
- D) В группу зависимостей `dev`

<details><summary>Ответ</summary>

**D.** Группы не попадают в метаданные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Попадает ли `uv.lock` в опубликованный wheel?

- A) Нет, пользователи получают диапазоны из `dependencies`
- B) Да, всегда
- C) Только в sdist
- D) Только при `--locked`

<details><summary>Ответ</summary>

**A.** Lock — для среды проекта.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как читать файл шаблона, лежащий внутри пакета?

- A) `sys.path[0]`
- B) `importlib.resources.files("pkg")`
- C) `open("templates/x.txt")`
- D) `os.getcwd()`

<details><summary>Ответ</summary>

**B.** Не зависит от текущего каталога и способа установки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Версия 1.0.0 опубликована с ошибкой. Что делать?

- A) Перезаписать файл
- B) Ничего нельзя сделать
- C) Выпустить 1.0.1
- D) Удалить и загрузить 1.0.0 заново

<details><summary>Ответ</summary>

**C.** Версии на PyPI неизменяемы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что значит тег `cp315-cp315-win_amd64` в имени wheel?

- A) Чистый Python для всех платформ
- B) Исходный архив
- C) Тестовая версия
- D) Сборка для CPython 3.15 на 64-битной Windows

<details><summary>Ответ</summary>

**D.** Тег Python, ABI и платформы.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Какой PEP описывает метаданные внутри одиночного скрипта?

- A) PEP 723
- B) PEP 621
- C) PEP 517
- D) PEP 735

<details><summary>Ответ</summary>

**A.** Блок `# /// script`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему библиотеке обычно не ставят `requests<3`?

- A) Верхние границы не поддерживаются
- B) Это мешает пользователям обновляться и вызывает конфликты
- C) Так запрещает PyPI
- D) Это замедляет установку

<details><summary>Ответ</summary>

**B.** Совместимость проверяют в CI.
→ [Экспертная теория](expert.ru.md)

</details>
