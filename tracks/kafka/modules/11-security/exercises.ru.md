---
title: "Упражнения: безопасность Kafka"
lang: ru
track: kafka
kind: module
doc: exercises
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Упражнения: безопасность Kafka

🌐 **Русский** · [English](exercises.en.md)

> Работайте только на одноразовом брокере и учебных сертификатах. Стенд — в [основах](basics.ru.md#как-проверялся-код). По окончании: `docker rm -f kafkas`.

## 1. 🟢 Отказы подключения

**Задача:** подключитесь к защищённому порту с верным паролем, неверным паролем, без настроек безопасности и по `SSL` без SASL. Запишите, что видит клиент.

**Ожидаемый результат:** верный вход проходит; остальные три — `_TRANSPORT`, причём только неверный пароль называет причину в тексте ошибки.

<details><summary>Подсказка</summary>

Подключите `error_cb` и вызовите `poll` после ошибки.

</details>

<details><summary>Решение</summary>

См. функцию `probe` и пробы в [основах](basics.ru.md#подключение-и-его-отказы).

</details>

## 2. 🟢 Первые ACL

**Задача:** дайте `alice` право записи в тему `orders` командой `kafka-acls.sh` и убедитесь, что до этого запись давала `TOPIC_AUTHORIZATION_FAILED`.

**Ожидаемый результат:** сначала `TOPIC_AUTHORIZATION_FAILED`, после правила — запись проходит.

<details><summary>Подсказка</summary>

Ключ `--producer` выдаёт `Create`, `Write` и `Describe`.

</details>

<details><summary>Решение</summary>

См. код в [основах](basics.ru.md#acl-первые-правила).

</details>

## 3. 🟡 Тема и группа

**Задача:** дайте `bob` чтение темы, проверьте потребление, затем дайте право на группу и проверьте снова. Объясните две разные ошибки (если они были).

**Ожидаемый результат:** оба раза до выдачи права на группу — `GROUP_AUTHORIZATION_FAILED`; после — запись прочитана.

<details><summary>Подсказка</summary>

Проверка группы идёт раньше проверки темы.

</details>

<details><summary>Решение</summary>

См. код в [основах](basics.ru.md#чтение-тема-и-группа).

</details>

## 4. 🟡 Запрет и префикс

**Задача:** добавьте `bob` запрет `Read` на тему и проверьте, что он сильнее разрешения. Затем выдайте `alice` запись по префиксу `events-` и проверьте две темы.

**Ожидаемый результат:** запрет побеждает; тема с префиксом доступна, другая — нет.

<details><summary>Подсказка</summary>

`--deny-principal`, `--resource-pattern-type prefixed`.

</details>

<details><summary>Решение</summary>

См. код в [продвинутой теории](advanced.ru.md#запрещающие-правила-и-шаблоны).

</details>

## 5. 🔴 SCRAM и квота

**Задача:** создайте пользователя SCRAM командой `kafka-configs.sh`, подключитесь под ним и запишите сообщение. Затем ограничьте `alice` до 1 МБ/с и измерьте запись 10 МБ с квотой и без.

**Ожидаемый результат:** SCRAM-вход работает, PLAIN для этого пользователя — отказ; с квотой запись занимает секунды, без неё — доли секунды.

<details><summary>Подсказка</summary>

Квота считается за окно: тестируйте объёмами, заметно превышающими лимит.

</details>

<details><summary>Решение</summary>

См. код в [продвинутой теории](advanced.ru.md#scram) и [квотах](advanced.ru.md#квоты). Верните квоту: `--delete-config producer_byte_rate`.

</details>
