---
title: "Квиз: файлы и пути"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: файлы и пути

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое path traversal?

- A) перебор паролей
- B) выход за пределы разрешённого каталога
- C) подмена DNS
- D) переполнение диска

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```python
import posixpath
print(posixpath.join("/srv/files", "/etc/passwd"))
```

<details><summary>Ответ</summary>

```text
/etc/passwd
```

Абсолютный аргумент отбрасывает предыдущие. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```csharp
var full = Path.GetFullPath(Path.Combine(root, name));
if (full.StartsWith(root)) return File.OpenRead(full);
```

<details><summary>Ответ</summary>

Подойдёт соседний каталог, например `files-old`. Сравнивай с `root + Path.DirectorySeparatorChar`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Чему можно доверять при загрузке?

- A) `Content-Type` от клиента
- B) расширению
- C) имени файла
- D) ничему из этого

<details><summary>Ответ</summary>

**D.** Всё это задаёт клиент. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернёт `Path.GetExtension("shell.php.jpg")`?

<details><summary>Ответ</summary>

`.jpg` — только последнее расширение. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что такое zip slip?

<details><summary>Ответ</summary>

Запись `../` в архиве, из-за которой файл пишется вне каталога распаковки. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какие лимиты нужны при распаковке? Выбери все

- [ ] A) объём распакованных данных
- [ ] B) число записей
- [ ] C) вложенность
- [ ] D) только размер самого архива

<details><summary>Ответ</summary>

**A, B, C.** Размер архива ничего не говорит об объёме после распаковки. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какие заголовки ставить при выдаче пользовательского файла?

<details><summary>Ответ</summary>

`Content-Disposition: attachment` и `X-Content-Type-Options: nosniff`. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Раскрывает ли `Path.GetFullPath` символические ссылки?

<details><summary>Ответ</summary>

Нет; для этого есть `ResolveLinkTarget`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что вернёт `posixpath.basename(r"..\..\boot.ini")`?

<details><summary>Ответ</summary>

Всю строку: в Linux `\` не разделитель. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что такое TOCTOU применительно к файлам?

<details><summary>Ответ</summary>

Файл подменяют между проверкой и открытием. → [Экспертная теория](expert.ru.md)

</details>
