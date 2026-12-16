---
title: "MongoDB в приложениях: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 16-mongodb-in-applications
part: 3
tags: [mongodb, drivers, connection-pool, idempotency, optimistic-concurrency, transactions]
versions: "MongoDB 8.3, PyMongo 4.20, MongoDB.Driver 3"
status: draft
updated: 2026-12-16
---

# MongoDB в приложениях: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Пул соединений

Драйвер держит пул на каждый сервер кластера (`maxPoolSize` по умолчанию 100). Клиент на каждый запрос заново устанавливает TCP, TLS и проходит аутентификацию и быстро исчерпывает соединения сервера.

## Повторы

Retryable writes и retryable reads включены по умолчанию в современных драйверах: одна повторная попытка после смены primary или обрыва сети. Это не заменяет идемпотентность на уровне приложения: повторный запрос пользователя — для драйвера новая операция.

## Слои поверх драйвера

| Язык | Что есть |
|---|---|
| Python | `AsyncMongoClient` в PyMongo (замена Motor), ODM Beanie, MongoEngine |
| C# | LINQ в драйвере, провайдер `MongoDB.EntityFrameworkCore` |
| JavaScript | Mongoose |

Эти библиотеки здесь не запускались.

## Справочник

| Задача | PyMongo | C# |
|---|---|---|
| Клиент | `MongoClient(uri)` | `new MongoClient(uri)` (singleton) |
| Фильтр | словарь | `Builders<T>.Filter` или LINQ |
| Обновление | `{"$set": ...}` | `Builders<T>.Update` |
| Транзакция | `session.with_transaction` | `session.WithTransactionAsync` |
| Дубликат ключа | `DuplicateKeyError` | `MongoWriteException` с категорией `DuplicateKey` |

| Параметр строки подключения | Смысл |
|---|---|
| `maxPoolSize` | размер пула |
| `serverSelectionTimeoutMS` | ожидание подходящего сервера (30 с) |
| `w`, `readPreference` | гарантии записи и выбор узла |
| `appName` | имя приложения в логах сервера |

## Подвохи

### Подвох 1. Клиент на каждый запрос

Пул не переиспользуется, сервер получает шквал соединений.

### Подвох 2. Прочитать, изменить в памяти, сохранить целиком

Без версии или атомарного оператора параллельные изменения теряются.

### Подвох 3. Забытый `session=`

Операция выполняется вне транзакции и не откатится вместе с ней.

### Подвох 4. Пользовательский словарь прямо в фильтр

Значение `{"$ne": None}` меняет смысл запроса; проверяйте типы.

## Чек-лист code review

- [ ] Клиент один на процесс
- [ ] Пароль в строке подключения берётся из секрета
- [ ] Уникальные индексы защищают от повторов
- [ ] Конкурентные изменения атомарны или с версией
- [ ] Все операции транзакции получают сессию
- [ ] Выборки ограничены и с проекцией
- [ ] Таймауты заданы осознанно

## Пример code review 1: Списание со счёта

Плохо:

```python
client = MongoClient(uri)                       # inside the request handler
account = client.bank.accounts.find_one({"_id": user_input})
if account["balance"] >= amount:
    account["balance"] -= amount
    client.bank.accounts.replace_one({"_id": account["_id"]}, account)
```

Замечания ревьюера: клиент создаётся на каждый запрос; `user_input` может оказаться словарём с операторами; два параллельных запроса оба пройдут проверку, и одно списание потеряется; `replace_one` затирает чужие изменения других полей.

Исправлено (тот же приём, что в `tx.py`):

```python
result = db.accounts.update_one(
    {"_id": str(user_input), "balance": {"$gte": amount}},
    {"$inc": {"balance": -amount}})
if result.modified_count != 1:
    raise ValueError("not enough money")
```

## Вопросы с собеседований

**1. Сколько нужно экземпляров `MongoClient`?**

<details><summary>Ответ</summary>

Один на процесс (на кластер и набор настроек).

</details>

**2. Что такое connection pool?**

<details><summary>Ответ</summary>

Набор переиспользуемых соединений.

</details>

**3. Как защититься от повторной обработки запроса?**

<details><summary>Ответ</summary>

Уникальный индекс по идентификатору запроса или upsert по нему.

</details>

**4. Что такое оптимистичная блокировка?**

<details><summary>Ответ</summary>

Обновление с условием по прочитанной версии.

</details>

**5. Подвох: создание клиента с неверным адресом падает?**

<details><summary>Ответ</summary>

Нет, ошибка возникнет на первой операции.

</details>

**6. Что делает `with_transaction`?**

<details><summary>Ответ</summary>

Начинает, коммитит и повторяет транзакцию при временных ошибках.

</details>

**7. Подвох: заменяют ли retryable writes идемпотентность?**

<details><summary>Ответ</summary>

Нет: повтор от пользователя — новая операция.

</details>

**8. Где хранить деньги?**

<details><summary>Ответ</summary>

В `Decimal128`.

</details>

**9. Зачем проекция?**

<details><summary>Ответ</summary>

Меньше данных по сети и памяти.

</details>

**10. Что даёт `appName`?**

<details><summary>Ответ</summary>

Видно, какое приложение шлёт запросы.

</details>

## Шпаргалка

```text
one MongoClient per process (pool inside)
unique index = idempotency; version filter = no lost updates
transaction: pass the session to every operation
connection is lazy: errors appear on the first operation
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PyMongo documentation](https://www.mongodb.com/docs/languages/python/pymongo-driver/current/)
- [MongoDB .NET/C# Driver](https://www.mongodb.com/docs/drivers/csharp/current/)
- [MongoDB Manual: Connection pool overview](https://www.mongodb.com/docs/manual/administration/connection-pool-overview/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
- [MongoDB EF Core Provider](https://www.mongodb.com/docs/entity-framework/current/)
