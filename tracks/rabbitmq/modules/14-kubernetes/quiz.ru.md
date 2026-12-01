---
title: "Квиз: RabbitMQ в Kubernetes"
lang: ru
track: rabbitmq
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [rabbitmq,kubernetes,cluster-operator,statefulset,cert-manager,persistent-volume]
versions: "RabbitMQ 4.3.4 (образ оператора по умолчанию); Cluster Operator 2.23.3; Kubernetes 1.34 (k3s)"
status: draft
updated: 2026-12-01
---

# Квиз: RabbitMQ в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой ресурс описывает кластер?

- A) `HelmRelease`
- B) `RabbitmqCluster`
- C) `Deployment`
- D) `RabbitQueue`

<details><summary>Ответ</summary>

**B.** Cluster Operator следит за `RabbitmqCluster`; остальные — не его ресурсы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что должно быть установлено до оператора?

- A) Service mesh
- B) Ingress controller
- C) cert-manager
- D) Prometheus

<details><summary>Ответ</summary>

**C.** Манифест использует `Certificate` и `Issuer`; остальное необязательно.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где взять пароль пользователя по умолчанию?

- A) Всегда `guest`
- B) В ConfigMap конфигурации
- C) В статусе пода
- D) В секрете `<name>-default-user`

<details><summary>Ответ</summary>

**D.** Оператор генерирует учётные данные в секрет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что хранит данные узла между пересозданиями пода?

- A) PersistentVolumeClaim пода
- B) ConfigMap
- C) Секрет с cookie
- D) Слой образа

<details><summary>Ответ</summary>

**A.** Том переживает под; остальные объекты не хранят сообщения.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Вы изменили `replicas` с 3 на 1. Результат?

- A) Очереди переедут на один узел
- B) Отказ `UnsupportedOperation`, поды остаются
- C) Удалятся два пода
- D) Кластер пересоздастся

<details><summary>Ответ</summary>

**B.** Уменьшение не поддерживается, никакого переноса нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произошло с PVC после удаления ресурса кластера?

- A) Стали снимками
- B) Перешли новому кластеру
- C) Удалились вместе с кластером
- D) Остались навсегда

<details><summary>Ответ</summary>

**C.** В опыте PVC перешли в `Terminating`. Привычка из обычных StatefulSet, где тома остаются, здесь подводит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой образ получил кластер без `spec.image`?

- A) Всегда самый свежий
- B) Без management
- C) Никакой: поле обязательно
- D) Заданный оператором (в опыте 4.3.4)

<details><summary>Ответ</summary>

**D.** Версия зависит от оператора, а не от того, что сегодня лежит в реестре.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем у пода `preStop`?

- A) Дождаться кворума и вывести узел из обслуживания
- B) Удалить очереди
- C) Сделать копию сообщений
- D) Перевыпустить cookie

<details><summary>Ответ</summary>

**A.** Выполняются `await_online_quorum_plus_one` и `drain`; копий он не делает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем опасен том меньше порога свободного диска?

- A) Ничем
- B) Тревога по диску блокирует публикации
- C) Под не запланируется
- D) Том расширится сам

<details><summary>Ответ</summary>

**B.** Порог оператора — 2GB: том смонтируется, но свободного места меньше порога.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какие очереди остаются доступны после потери одного узла из трёх?

- A) Exclusive
- B) Любые
- C) Quorum и streams
- D) Classic

<details><summary>Ответ</summary>

**C.** Реплицируются quorum и streams; classic и exclusive живут на одном узле.
→ [Экспертная теория](expert.ru.md)

</details>
