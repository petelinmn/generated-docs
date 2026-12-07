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
updated: 2026-12-07
---

# Квиз: 05 · Сети

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 VNet ограничена:

- A) Ничем
- B) Одним регионом
- C) Одной зоной
- D) Одной подсетью

<details><summary>Ответ</summary>

**B.** Зоны региона она охватывает.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Меньшее число приоритета в NSG означает:

- A) Это только метка
- B) Правило отключено
- C) Правило проверяется раньше
- D) Позже

<details><summary>Ответ</summary>

**C.** Первое совпадение решает.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что запрещено по умолчанию?

- A) Исходящий внутри VNet
- B) Трафик между подсетями VNet
- C) Проверки балансировщика
- D) Входящий трафик из интернета

<details><summary>Ответ</summary>

**D.** Действует `DenyAllInbound`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 A↔B и B↔C связаны пирингом. A видит C?

- A) Нет
- B) Да
- C) Только по DNS
- D) Только в одном регионе

<details><summary>Ответ</summary>

**A.** Пиринг не транзитивен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 После создания private endpoint публичный доступ:

- A) Требует SAS
- B) Остаётся, пока его не отключить
- C) Отключается сам
- D) Переходит на другой порт

<details><summary>Ответ</summary>

**B.** Это отдельная настройка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нужна HTTP-маршрутизация по пути и WAF в одном регионе:

- A) Traffic Manager
- B) NAT gateway
- C) Application Gateway
- D) Load Balancer

<details><summary>Ответ</summary>

**C.** Это L7 регионального уровня.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой балансировщик работает через DNS?

- A) Front Door
- B) Load Balancer
- C) Application Gateway
- D) Traffic Manager

<details><summary>Ответ</summary>

**D.** Трафик через него не идёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Новая сеть 2026 года: машина без публичного IP не выходит в интернет. Почему?

- A) Подсеть приватна по умолчанию
- B) NSG запрещает всё исходящее
- C) Нужен пиринг
- D) DNS отключён

<details><summary>Ответ</summary>

**A.** Задайте исходящий путь явно.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 NSG на подсети разрешает, на интерфейсе запрещает. Входящий трафик:

- A) Зависит от порядка создания
- B) Блокируется
- C) Проходит
- D) Зависит от приоритета между NSG

<details><summary>Ответ</summary>

**B.** Разрешить должны оба.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Две VNet с `10.0.0.0/16`. Пиринг:

- A) Работает в одну сторону
- B) Переназначит адреса
- C) Невозможен
- D) Работает с NAT автоматически

<details><summary>Ответ</summary>

**C.** Адреса не должны пересекаться.
→ [Экспертная теория](expert.ru.md)

</details>
