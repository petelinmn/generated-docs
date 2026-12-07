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
updated: 2026-12-07
---

# Квиз: Kafka CLI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как создать тему с 6 партициями?

- A) `kafka-acls.sh --create`
- B) `kafka-topics.sh --create --partitions 6`
- C) `kafka-configs.sh --add-config partitions=6`
- D) `kafka-console-producer.sh --partitions 6`

<details><summary>Ответ</summary>

**B.** Это задача kafka-topics.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает консольный потребитель без `--from-beginning` и группы?

- A) Читает первые 10
- B) Удаляет прочитанное
- C) Читает только новые записи
- D) Читает всё

<details><summary>Ответ</summary>

**C.** `auto.offset.reset=latest`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Внутри чего гарантирован порядок?

- A) Темы
- B) Кластера
- C) Группы
- D) Партиции

<details><summary>Ответ</summary>

**D.** Партиции читаются независимо.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Перед сбросом смещений стоит:

- A) Остановить потребителей и сделать `--dry-run`
- B) Удалить тему
- C) Перезапустить брокер
- D) Ничего

<details><summary>Ответ</summary>

**A.** Группа должна быть неактивна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `--shift-by -1` означает:

- A) Сбросить в начало
- B) Вернуться на одну запись назад в каждой выбранной партиции
- C) Пропустить запись
- D) Удалить запись

<details><summary>Ответ</summary>

**B.** Сдвиг относительно текущей позиции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Попытка уменьшить число партиций:

- A) Удалит лишние молча
- B) Перераспределит ключи
- C) Завершится ошибкой
- D) Объединит партиции

<details><summary>Ответ</summary>

**C.** Это не поддерживается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Необратима ли `kafka-delete-records.sh`?

- A) Нет, есть корзина
- B) Отменяется `--dry-run`
- C) Отменяется сбросом смещений
- D) Да

<details><summary>Ответ</summary>

**D.** Данные ниже границы недоступны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Зачем `--throttle` при переносе партиций?

- A) Не забить сеть клиентам
- B) Ускорить перенос
- C) Шифрование
- D) Порядок записей

<details><summary>Ответ</summary>

**A.** Репликация конкурирует с нагрузкой.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Чем заменён `--property` у консольных утилит?

- A) Ничем
- B) `--reader-property` и `--formatter-property`
- C) `--set`
- D) `--env`

<details><summary>Ответ</summary>

**B.** Старые флаги помечены устаревшими.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где хранить пароль для CLI?

- A) В git
- B) В имени темы
- C) В защищённом файле для `--command-config`
- D) В аргументе команды

<details><summary>Ответ</summary>

**C.** Аргументы видны в списке процессов и истории.
→ [Экспертная теория](expert.ru.md)

</details>
