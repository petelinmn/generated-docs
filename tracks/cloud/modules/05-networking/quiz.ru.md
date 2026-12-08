---
title: "Квиз: 05 · Сети"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 05-networking
part: 1
tags: [networking, vnet, network-security-group, private-endpoint, load-balancing]
versions: "Azure Virtual Network; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: 05 · Сети

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько адресов Azure резервирует в подсети?

- A) 0
- B) 5
- C) 2
- D) 3

<details><summary>Ответ</summary>

**B.** Четыре первых и последний.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 VNet ограничена:

- A) Одной подсетью
- B) Ничем
- C) Одним регионом
- D) Одной зоной

<details><summary>Ответ</summary>

**C.** Зоны региона она охватывает.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Меньшее число приоритета в NSG означает:

- A) Позже
- B) Это только метка
- C) Правило отключено
- D) Правило проверяется раньше

<details><summary>Ответ</summary>

**D.** Первое совпадение решает.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что запрещено по умолчанию?

- A) Входящий трафик из интернета
- B) Исходящий внутри VNet
- C) Трафик между подсетями VNet
- D) Проверки балансировщика

<details><summary>Ответ</summary>

**A.** Действует `DenyAllInbound`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 A↔B и B↔C связаны пирингом. A видит C?

- A) Только в одном регионе
- B) Нет
- C) Да
- D) Только по DNS

<details><summary>Ответ</summary>

**B.** Пиринг не транзитивен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После создания private endpoint публичный доступ:

- A) Переходит на другой порт
- B) Требует SAS
- C) Остаётся, пока его не отключить
- D) Отключается сам

<details><summary>Ответ</summary>

**C.** Это отдельная настройка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Нужна HTTP-маршрутизация по пути и WAF в одном регионе:

- A) Load Balancer
- B) Traffic Manager
- C) NAT gateway
- D) Application Gateway

<details><summary>Ответ</summary>

**D.** Это L7 регионального уровня.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой балансировщик работает через DNS?

- A) Traffic Manager
- B) Front Door
- C) Load Balancer
- D) Application Gateway

<details><summary>Ответ</summary>

**A.** Трафик через него не идёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Новая сеть 2026 года: машина без публичного IP не выходит в интернет. Почему?

- A) DNS отключён
- B) Подсеть приватна по умолчанию
- C) NSG запрещает всё исходящее
- D) Нужен пиринг

<details><summary>Ответ</summary>

**B.** Задайте исходящий путь явно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 NSG на подсети разрешает, на интерфейсе запрещает. Входящий трафик:

- A) Зависит от приоритета между NSG
- B) Зависит от порядка создания
- C) Блокируется
- D) Проходит

<details><summary>Ответ</summary>

**C.** Разрешить должны оба.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Две VNet с `10.0.0.0/16`. Пиринг:

- A) Работает с NAT автоматически
- B) Работает в одну сторону
- C) Переназначит адреса
- D) Невозможен

<details><summary>Ответ</summary>

**D.** Адреса не должны пересекаться.
→ [Экспертная теория](expert.ru.md)

</details>
