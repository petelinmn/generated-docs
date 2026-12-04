---
title: "Квиз: Модули и пакеты"
lang: ru
track: python
kind: module
doc: quiz
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Квиз: Модули и пакеты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Модуль печатает строку на верхнем уровне. Его импортируют дважды. Сколько раз выведется строка?

- A) Зависит от `__all__`
- B) Один
- C) Два
- D) Ни разу

<details><summary>Ответ</summary>

**B.** Второй импорт берёт модуль из `sys.modules`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чему равен `__name__` в модуле `tools`, если его импортировали?

- A) `None`
- B) Путь к файлу
- C) `"tools"`
- D) `"__main__"`

<details><summary>Ответ</summary>

**C.** `"__main__"` — только при прямом запуске.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что связывает `import os.path` в текущем модуле?

- A) Имя `path`
- B) Имена `os` и `path`
- C) Ничего
- D) Имя `os`

<details><summary>Ответ</summary>

**D.** Доступ — `os.path`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `python shop/report.py` падает с `No module named 'shop'`, а `python -m shop.report` работает. Почему?

- A) При запуске по пути в `sys.path[0]` попадает `shop/`, а не корень проекта
- B) `-m` устанавливает пакет
- C) Нет `__init__.py`
- D) Нужен `PYTHONPATH`

<details><summary>Ответ</summary>

**A.** Для `-m` первым в `sys.path` стоит текущий каталог.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 В проекте есть файл `random.py`. Что будет при `import random; random.randint(1, 6)` из того же каталога?

- A) Предупреждение и стандартный модуль
- B) `AttributeError`: импортирован свой файл
- C) Работает стандартный модуль
- D) `ImportError`

<details><summary>Ответ</summary>

**B.** Каталог скрипта — первый в `sys.path`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что значит `ImportError: attempted relative import with no known parent package`?

- A) Пакет не установлен в site-packages
- B) Циклический импорт
- C) Модуль с относительным импортом запущен как скрипт по пути
- D) Нет файла `..`

<details><summary>Ответ</summary>

**C.** Запускать через `python -m`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `__all__ = ["Circle"]` в `__init__.py`. Что даст `import geometry; geometry.units`?

- A) `AttributeError` из-за `__all__`
- B) `ImportError`
- C) `None`
- D) Подмодуль `units`, если он импортирован в `__init__.py`

<details><summary>Ответ</summary>

**D.** `__all__` влияет только на `import *`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `orders` и `customers` делают `from … import` друг из друга. Что увидите?

- A) `ImportError: cannot import name … partially initialized module`
- B) Бесконечную рекурсию
- C) Всё работает
- D) `SyntaxError`

<details><summary>Ответ</summary>

**A.** Модуль уже в `sys.modules`, но не выполнен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Зачем src-раскладка?

- A) Она запрещает относительные импорты
- B) Чтобы тесты шли против установленного пакета, а не файлов из корня
- C) Так быстрее импорт
- D) Без неё нельзя `pyproject.toml`

<details><summary>Ответ</summary>

**B.** Ошибки упаковки видны сразу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Чем namespace-пакет отличается от обычного?

- A) Он только для стандартной библиотеки
- B) Он всегда ленивый
- C) Нет `__init__.py`, может состоять из нескольких каталогов
- D) Его нельзя импортировать

<details><summary>Ответ</summary>

**C.** `__file__` у него нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `from config import DEBUG; config.DEBUG = True; print(DEBUG)` (было `False`). Что выведет?

- A) `True`
- B) `NameError`
- C) `None`
- D) `False`

<details><summary>Ответ</summary>

**D.** `from import` копирует ссылку.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Где можно писать `lazy import m` в Python 3.15?

- A) Только на верхнем уровне модуля, не в `try`
- B) Где угодно
- C) Только в функциях
- D) Только в `__init__.py`

<details><summary>Ответ</summary>

**A.** В функции — `SyntaxError`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Когда модуль попадает в `sys.modules` при первом импорте?

- A) Никогда для пакетов
- B) До выполнения его кода
- C) После выполнения кода
- D) Только при `reload`

<details><summary>Ответ</summary>

**B.** Поэтому цикл видит частично инициализированный модуль.
→ [Экспертная теория](expert.ru.md)

</details>
