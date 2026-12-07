---
title: "Квиз: Kafka в Kubernetes"
lang: ru
track: kafka
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-07
---

# Квиз: Kafka в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему брокеры нельзя поставить за один общий Service и всё?

- A) Это запрещено лицензией
- B) Клиенту нужен конкретный лидер партиции
- C) Service не поддерживает TCP
- D) Kafka работает только по UDP

<details><summary>Ответ</summary>

**B.** Запросы не взаимозаменяемы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Каким ресурсом Strimzi объявляют тему?

- A) `ConfigMap`
- B) `KafkaConnect`
- C) `KafkaTopic`
- D) `KafkaNodePool`

<details><summary>Ответ</summary>

**C.** Topic Operator синхронизирует его.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сколько контроллеров переживают отказ одного?

- A) 1
- B) 2
- C) Любое чётное
- D) 3

<details><summary>Ответ</summary>

**D.** Нужно большинство.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 RF=3, min.isr=2, одна реплика уже отстала. Перезапуск ещё одного брокера с репликой:

- A) Остановит запись с `acks=all`
- B) Пройдёт незаметно
- C) Удалит тему
- D) Увеличит ISR

<details><summary>Ответ</summary>

**A.** Останется одна синхронная реплика.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что делает `rack.topologyKey`?

- A) Увеличивает число партиций
- B) Распределяет реплики по зонам
- C) Создаёт зоны
- D) Шифрует трафик между зонами

<details><summary>Ответ</summary>

**B.** Через `broker.rack`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем `deleteClaim: false`?

- A) Отключает расширение
- B) Ускоряет диск
- C) Тома переживут удаление кластера
- D) Запрещает удалять темы

<details><summary>Ответ</summary>

**C.** Защита данных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что показывает пустой вывод `--under-replicated-partitions`?

- A) Тем нет
- B) Кластер недоступен
- C) Репликация отключена
- D) Все реплики синхронны

<details><summary>Ответ</summary>

**D.** Выводятся только проблемные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Добавили четвёртый брокер, нагрузка не изменилась. Почему?

- A) Партиции не перераспределены
- B) Нужен перезапуск клиентов
- C) Брокер всегда резервный
- D) Мешает контроллер

<details><summary>Ответ</summary>

**A.** Нужен rebalance.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Порядок обновления версии Kafka:

- A) Только metadataVersion
- B) Оператор, версия Kafka, затем metadataVersion
- C) metadataVersion первой
- D) Всё одновременно

<details><summary>Ответ</summary>

**B.** Сохраняет возможность отката.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасно удаление CRD Strimzi?

- A) Оператор обновится
- B) Ничем
- C) Удалятся все связанные ресурсы и кластеры
- D) Только пропадёт автодополнение

<details><summary>Ответ</summary>

**C.** Каскадное удаление.
→ [Экспертная теория](expert.ru.md)

</details>
