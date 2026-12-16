---
title: "Упражнения: балансировка и прокси"
lang: ru
track: grpc-and-protobuf
kind: module
doc: exercises
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
status: draft
updated: 2026-12-16
---

# Упражнения: балансировка и прокси

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Четвёртый сервер

Добавьте `d` и предскажите вывод.

<details><summary>Подсказка</summary>

Список адресов.

</details>

<details><summary>Решение</summary>

При `round_robin` — все четыре по кругу (с какого начнётся, заранее не известно); `pick_first` не изменится.

</details>

## 2. Отказ

Что будет с `pick_first`, если `a` остановлен?

<details><summary>Подсказка</summary>

Переход к следующему.

</details>

<details><summary>Решение</summary>

Канал подключится к следующему адресу из списка; вызовы в момент отказа могут получить `Unavailable`.

</details>

## 3. Kubernetes

Опишите адрес канала для headless-сервиса `greeter` на порту 5000.

<details><summary>Подсказка</summary>

Схема `dns`.

</details>

<details><summary>Решение</summary>

`dns:///greeter:5000` с `RoundRobinConfig`.

</details>
