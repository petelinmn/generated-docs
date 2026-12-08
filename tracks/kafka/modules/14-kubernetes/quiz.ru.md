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
updated: 2026-12-08
---

# Квиз: Kafka в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что получает клиент от bootstrap-сервера?

- A) Сертификат CA
- B) Метаданные с адресами брокеров
- C) Все данные темы
- D) Только свой offset

<details><summary>Ответ</summary>

**B.** Дальше он идёт к лидерам напрямую.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему брокеры нельзя поставить за один общий Service и всё?

- A) Kafka работает только по UDP
- B) Это запрещено лицензией
- C) Клиенту нужен конкретный лидер партиции
- D) Service не поддерживает TCP

<details><summary>Ответ</summary>

**C.** Запросы не взаимозаменяемы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Каким ресурсом Strimzi объявляют тему?

- A) `KafkaNodePool`
- B) `ConfigMap`
- C) `KafkaConnect`
- D) `KafkaTopic`

<details><summary>Ответ</summary>

**D.** Topic Operator синхронизирует его.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько контроллеров переживают отказ одного?

- A) 3
- B) 1
- C) 2
- D) Любое чётное

<details><summary>Ответ</summary>

**A.** Нужно большинство.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 RF=3, min.isr=2, одна реплика уже отстала. Перезапуск ещё одного брокера с репликой:

- A) Увеличит ISR
- B) Остановит запись с `acks=all`
- C) Пройдёт незаметно
- D) Удалит тему

<details><summary>Ответ</summary>

**B.** Останется одна синхронная реплика.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `rack.topologyKey`?

- A) Шифрует трафик между зонами
- B) Увеличивает число партиций
- C) Распределяет реплики по зонам
- D) Создаёт зоны

<details><summary>Ответ</summary>

**C.** Через `broker.rack`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `deleteClaim: false`?

- A) Запрещает удалять темы
- B) Отключает расширение
- C) Ускоряет диск
- D) Тома переживут удаление кластера

<details><summary>Ответ</summary>

**D.** Защита данных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что показывает пустой вывод `--under-replicated-partitions`?

- A) Все реплики синхронны
- B) Тем нет
- C) Кластер недоступен
- D) Репликация отключена

<details><summary>Ответ</summary>

**A.** Выводятся только проблемные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Добавили четвёртый брокер, нагрузка не изменилась. Почему?

- A) Мешает контроллер
- B) Партиции не перераспределены
- C) Нужен перезапуск клиентов
- D) Брокер всегда резервный

<details><summary>Ответ</summary>

**B.** Нужен rebalance.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Порядок обновления версии Kafka:

- A) Всё одновременно
- B) Только metadataVersion
- C) Оператор, версия Kafka, затем metadataVersion
- D) metadataVersion первой

<details><summary>Ответ</summary>

**C.** Сохраняет возможность отката.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем опасно удаление CRD Strimzi?

- A) Только пропадёт автодополнение
- B) Оператор обновится
- C) Ничем
- D) Удалятся все связанные ресурсы и кластеры

<details><summary>Ответ</summary>

**D.** Каскадное удаление.
→ [Экспертная теория](expert.ru.md)

</details>
