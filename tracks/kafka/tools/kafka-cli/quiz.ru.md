---
title: "Квиз: Kafka CLI"
lang: ru
track: kafka
kind: library
doc: quiz
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Квиз: Kafka CLI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая команда показывает отставание группы?

- A) `kafka-features.sh`
- B) `kafka-consumer-groups.sh --describe`
- C) `kafka-topics.sh --list`
- D) `kafka-log-dirs.sh`

<details><summary>Ответ</summary>

**B.** Колонка LAG.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как создать тему с 6 партициями?

- A) `kafka-console-producer.sh --partitions 6`
- B) `kafka-acls.sh --create`
- C) `kafka-topics.sh --create --partitions 6`
- D) `kafka-configs.sh --add-config partitions=6`

<details><summary>Ответ</summary>

**C.** Это задача kafka-topics.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает консольный потребитель без `--from-beginning` и группы?

- A) Читает всё
- B) Читает первые 10
- C) Удаляет прочитанное
- D) Читает только новые записи

<details><summary>Ответ</summary>

**D.** `auto.offset.reset=latest`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Внутри чего гарантирован порядок?

- A) Партиции
- B) Темы
- C) Кластера
- D) Группы

<details><summary>Ответ</summary>

**A.** Партиции читаются независимо.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Перед сбросом смещений стоит:

- A) Ничего
- B) Остановить потребителей и сделать `--dry-run`
- C) Удалить тему
- D) Перезапустить брокер

<details><summary>Ответ</summary>

**B.** Группа должна быть неактивна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `--shift-by -1` означает:

- A) Удалить запись
- B) Сбросить в начало
- C) Вернуться на одну запись назад в каждой выбранной партиции
- D) Пропустить запись

<details><summary>Ответ</summary>

**C.** Сдвиг относительно текущей позиции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Попытка уменьшить число партиций:

- A) Объединит партиции
- B) Удалит лишние молча
- C) Перераспределит ключи
- D) Завершится ошибкой

<details><summary>Ответ</summary>

**D.** Это не поддерживается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Необратима ли `kafka-delete-records.sh`?

- A) Да
- B) Нет, есть корзина
- C) Отменяется `--dry-run`
- D) Отменяется сбросом смещений

<details><summary>Ответ</summary>

**A.** Данные ниже границы недоступны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Зачем `--throttle` при переносе партиций?

- A) Порядок записей
- B) Не забить сеть клиентам
- C) Ускорить перенос
- D) Шифрование

<details><summary>Ответ</summary>

**B.** Репликация конкурирует с нагрузкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем заменён `--property` у консольных утилит?

- A) `--env`
- B) Ничем
- C) `--reader-property` и `--formatter-property`
- D) `--set`

<details><summary>Ответ</summary>

**C.** Старые флаги помечены устаревшими.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Где хранить пароль для CLI?

- A) В аргументе команды
- B) В git
- C) В имени темы
- D) В защищённом файле для `--command-config`

<details><summary>Ответ</summary>

**D.** Аргументы видны в списке процессов и истории.
→ [Экспертная теория](expert.ru.md)

</details>
