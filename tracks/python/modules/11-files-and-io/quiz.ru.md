---
title: "Квиз: Файлы и ввод-вывод"
lang: ru
track: python
kind: module
doc: quiz
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Файлы и ввод-вывод

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сделает `open("log.txt", "w")` с существующим файлом?

- A) Откроет только для чтения
- B) Очистит его
- C) Допишет в конец
- D) Поднимет `FileExistsError`

<details><summary>Ответ</summary>

**B.** Для дописывания — `"a"`, для «только создать» — `"x"`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как лучше читать большой текстовый файл?

- A) `f.readlines()`
- B) `list(f)`
- C) `for line in f`
- D) `f.read()`

<details><summary>Ответ</summary>

**C.** Остальные варианты загружают всё в память.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет `Path("a.tar.gz").suffix`?

- A) `.tar.gz`
- B) `tar.gz`
- C) `a`
- D) `.gz`

<details><summary>Ответ</summary>

**D.** Все суффиксы — `.suffixes`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что выведет `json.dumps({"a": (1, 2)})`?

- A) `{"a": [1, 2]}`
- B) `{"a": (1, 2)}`
- C) `TypeError`
- D) `{a: [1, 2]}`

<details><summary>Ответ</summary>

**A.** Кортеж становится массивом.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Зачем `newline=""` при открытии файла для `csv`?

- A) Это необязательно нигде
- B) `csv` сам обрабатывает переводы строк
- C) Чтобы файл был в UTF-8
- D) Для скорости

<details><summary>Ответ</summary>

**B.** Иначе на Windows появятся пустые строки.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что вернёт `f.read(4)` для файла, открытого в `"rb"`?

- A) Список
- B) `int`
- C) `bytes` длиной до 4
- D) `str` из 4 символов

<details><summary>Ответ</summary>

**C.** Бинарный режим не декодирует.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему временный файл для атомарной записи создают в том же каталоге?

- A) Так быстрее писать
- B) Иначе не хватит прав
- C) Это требование `tempfile`
- D) `os.replace` атомарен только в пределах одной файловой системы

<details><summary>Ответ</summary>

**D.** Между ФС переименование — это копирование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 В каком режиме `tomllib.load` ожидает файл?

- A) Бинарном (`"rb"`)
- B) Текстовом
- C) Любом
- D) `"r+"`

<details><summary>Ответ</summary>

**A.** TOML всегда UTF-8, декодирует сам модуль.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что выведет `b = io.StringIO(); print("x", file=b); print(repr(b.getvalue()))`?

- A) `None`
- B) `'x\n'`
- C) `'x'`
- D) `''`

<details><summary>Ответ</summary>

**B.** `print` добавляет перевод строки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как сериализовать `date` через `json.dumps`?

- A) `ensure_ascii=False`
- B) `indent=2`
- C) Параметр `default=`, возвращающий строку
- D) Никак

<details><summary>Ответ</summary>

**C.** Иначе `TypeError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что выведет `Path("/etc") / "/tmp"` на Linux?

- A) `/etc/tmp`
- B) `/etc//tmp`
- C) `ValueError`
- D) `/tmp`

<details><summary>Ответ</summary>

**D.** Абсолютная часть сбрасывает путь.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему нельзя выполнять `pickle.loads` для данных из сети?

- A) Может выполниться произвольный код
- B) Это медленно
- C) Теряется точность чисел
- D) Не работает с Unicode

<details><summary>Ответ</summary>

**A.** Через `__reduce__`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что гарантирует запись данных на носитель?

- A) Выход из `with`
- B) `os.fsync`
- C) `f.write`
- D) `f.flush`

<details><summary>Ответ</summary>

**B.** `flush` и `close` передают данные ОС, но не носителю.
→ [Экспертная теория](expert.ru.md)

</details>
