---
title: "Квиз: виртуализация и контейнеры"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: виртуализация и контейнеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что у контейнера общее с хостом?

- A) ничего
- B) ядро
- C) все процессы видны друг другу

<details><summary>Ответ</summary>

**B.** Отдельного ядра нет. Процессы при этом разделены namespaces.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что ограничивает память контейнера?

- A) namespaces
- B) cgroups
- C) overlayfs

<details><summary>Ответ</summary>

**B.** Namespaces определяют видимость, overlayfs — файлы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
from collections import ChainMap

m = ChainMap({}, {"x": 1})
m["x"] = 2
print(m["x"], m.maps[1]["x"])
```

<details><summary>Ответ</summary>

```text
2 1
```

Запись попадает в верхний словарь, нижний не меняется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая технология Intel даёт аппаратную виртуализацию?

<details><summary>Ответ</summary>

VT-x.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем virtio?

<details><summary>Ответ</summary>

Эффективные устройства без полной эмуляции железа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди проблему: секрет удалён отдельной командой `RUN rm` в Dockerfile

<details><summary>Ответ</summary>

Он остаётся в предыдущем слое образа. Не добавлять его вовсе (build secrets).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему сервис с низкой средней загрузкой троттлится?

<details><summary>Ответ</summary>

Всплеск расходует квоту периода раньше срока.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `--privileged`?

<details><summary>Ответ</summary>

Снимает большинство ограничений изоляции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему обход вложенных таблиц дороже?

<details><summary>Ответ</summary>

Каждый адрес гостевой таблицы сам требует перевода по таблице хоста.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как запускать код пользователей на своей платформе безопасно?

<details><summary>Ключевые пункты ответа</summary>

- Отдельная лёгкая VM на задание.
- Без сети или с жёсткими правилами.
- Лимиты CPU, памяти, времени, диска.
- Нет секретов внутри.
- Одноразовое окружение и мониторинг.

→ [Экспертная теория](expert.ru.md)

</details>
