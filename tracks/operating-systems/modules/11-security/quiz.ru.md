---
title: "Квиз: защита и безопасность ОС"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 11-security
part: 3
tags: [computer-science, operating-systems, access-control, least-privilege, sandbox, memory-protection]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: защита и безопасность ОС

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает режим `640`?

- A) владелец rw, группа r, остальные ничего
- B) все могут читать
- C) владелец только исполняет

<details><summary>Ответ</summary>

**A.** 6 = rw, 4 = r, 0 = ничего. B требует бита чтения у остальных, C — значения 1.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая модель не даёт владельцу ослабить правила?

- A) DAC
- B) MAC
- C) никакая

<details><summary>Ответ</summary>

**B.** Политика обязательная. В DAC владелец сам раздаёт права.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import stat

print(stat.filemode(0o040755))
```

<details><summary>Ответ</summary>

```text
drwxr-xr-x
```

Это каталог с правами 755.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое запрет по умолчанию?

<details><summary>Ответ</summary>

Всё, что явно не разрешено, запрещено.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем службе сбрасывать привилегии?

<details><summary>Ответ</summary>

Чтобы уязвимость не дала лишних прав.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди уязвимость: `subprocess.run("convert " + name, shell=True)`

<details><summary>Ответ</summary>

Внедрение команд. Передавать список аргументов без `shell`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему секрет в переменной окружения не полностью скрыт?

<details><summary>Ответ</summary>

Он наследуется дочерними процессами и может попасть в дампы и логи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое seccomp?

<details><summary>Ответ</summary>

Фильтр системных вызовов процесса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как проявляется confused deputy?

<details><summary>Ответ</summary>

Сервис с широкими правами читает или меняет то, к чему у заказчика нет доступа.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как настроить права веб-сервиса, принимающего загрузки файлов?

<details><summary>Ключевые пункты ответа</summary>

- Отдельный пользователь без root.
- Запись только в каталог загрузок без права исполнения.
- Генерировать имена самим.
- Проверять размер и тип.
- Изолировать обработку файлов.

→ [Экспертная теория](expert.ru.md)

</details>
