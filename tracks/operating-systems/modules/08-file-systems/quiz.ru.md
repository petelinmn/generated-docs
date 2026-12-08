---
title: "Квиз: файловые системы"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: файловые системы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что хранит каталог?

- A) содержимое файлов
- B) соответствие имён и inode
- C) права всех пользователей

<details><summary>Ответ</summary>

**B.** Содержимое и права описывает inode каждого файла.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что будет с данными после удаления одного из двух жёстких имён?

- A) удалятся
- B) останутся
- C) станут пустыми

<details><summary>Ответ</summary>

**B.** Счётчик ссылок стал 1, а не 0.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
from pathlib import PurePosixPath

p = PurePosixPath("/var/log/app.tar.gz")
print(p.name, p.suffix, p.parent)
```

<details><summary>Ответ</summary>

```text
app.tar.gz .gz /var/log
```

`suffix` — только последнее расширение.

→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где оказываются данные сразу после `write`?

<details><summary>Ответ</summary>

В буфере процесса или кеше ядра, не обязательно на диске.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как атомарно обновить конфиг?

<details><summary>Ответ</summary>

Записать временный файл рядом, `fsync`, `os.replace`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди уязвимость: `open(base + "/" + name)` с именем от пользователя

<details><summary>Ответ</summary>

Path traversal: `../` выводит за `base`. Разрешить путь и проверить принадлежность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем журнал, если есть `fsck`?

<details><summary>Ответ</summary>

Восстановление по журналу быстрое, а не полный обход диска.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем символическая ссылка отличается от жёсткой?

<details><summary>Ответ</summary>

Хранит путь и может «повиснуть».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему после `os.replace` может понадобиться `fsync` каталога?

<details><summary>Ответ</summary>

Чтобы изменение имени тоже пережило сбой питания.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Диск заполнился, а `du` показывает мало. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- `lsof +L1`: удалённые открытые файлы.
- `df -i`: inode.
- Файлы под точкой монтирования.
- Зарезервированные блоки и снимки.
- Перезапустить процесс или усечь через дескриптор.

→ [Экспертная теория](expert.ru.md)

</details>
