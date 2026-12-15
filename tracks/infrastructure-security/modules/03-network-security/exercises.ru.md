---
title: "Упражнения: сетевая безопасность"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
status: draft
updated: 2026-12-15
---

# Упражнения: сетевая безопасность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Зоны

Разделите `10.30.0.0/21` на четыре подсети `/23` и проверьте отсутствие пересечений.

<details><summary>Подсказка</summary>

`subnets(new_prefix=23)`.

</details>

<details><summary>Решение</summary>

`list(ipaddress.ip_network('10.30.0.0/21').subnets(new_prefix=23))` даёт 4 подсети; `overlaps` между любой парой — `False`.

</details>

## 2. Правила

Добавьте в модель правило «mgmt → data 5432» и объясните, зачем лучше этого не делать.

<details><summary>Подсказка</summary>

Доступ администратора к данным.

</details>

<details><summary>Решение</summary>

Правило допустимо добавить, но лучше давать доступ через бастион с журналом и временными правами: прямой путь из mgmt расширяет риск.

</details>

## 3. Маршруты

Какой пир выберет маршрутизатор для `10.8.0.77` в примере?

<details><summary>Подсказка</summary>

Самый длинный префикс.

</details>

<details><summary>Решение</summary>

`office`: `10.8.0.77` не входит в `/32`, но входит в `/24`.

</details>

## 4. Ревизия

Составьте перечень вопросов для квартальной ревизии правил межсетевого экрана.

<details><summary>Подсказка</summary>

Владелец, срок, журнал.

</details>

<details><summary>Решение</summary>

У каждого правила: владелец, причина, срок; есть ли трафик по журналу; нет ли «любой → любой»; не открыты ли порты управления.

</details>
