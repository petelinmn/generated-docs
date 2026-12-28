---
title: "Безопасность и эксплуатация"
lang: ru
track: redis
kind: module
doc: overview
slug: 14-security-and-operations
part: 3
levels: [1, 2, 3, 4]
tags: [redis, security, acl, tls, authentication, configuration, monitoring, operations, hotkeys]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# Безопасность и эксплуатация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Redis по умолчанию рассчитан на доверенную сеть: пользователь `default` без пароля может выполнять любые команды над любыми ключами. Перед боевым использованием его закрывают тремя слоями: **сетевая изоляция** (привязка к нужному интерфейсу, firewall), **аутентификация и права** (ACL — списки управления доступом: у каждого пользователя свои команды, ключи и каналы) и **шифрование** (TLS). Эксплуатация — это ещё и управление конфигурацией (`CONFIG`, `aclfile`), наблюдаемость (`INFO`, `CLIENT LIST`, `HOTKEYS`) и безопасные обновления.

## Ключевые идеи

- Сразу после запуска доступ открыт всем: `ACL LIST` показывает `user default on nopass ~* &* +@all`.
- **ACL** описывает пользователя правилами: `on`/`off`, пароль (`>пароль`), ключи (`~шаблон`), каналы (`&шаблон`), команды (`+@категория`, `-команда`).
- Отказ в праве — понятная ошибка: `No permissions to access a key` или `User app has no permissions to run the 'flushall' command`. `ACL DRYRUN` проверяет права без выполнения, `ACL LOG` хранит отказы.
- Пароли хранятся как SHA-256; список пользователей можно держать в файле (`aclfile`) и перечитывать (`ACL LOAD`, `ACL SAVE`).
- **TLS** включается параметрами `tls-*`; сервер может требовать клиентский сертификат (`tls-auth-clients yes`).
- Опасные возможности (`DEBUG`, часть `CONFIG`) по умолчанию выключены.
- Метрики берутся из `INFO`; в Redis 8 добавлены секции `Threads`, `Keysizes`, `Hotkeys` и команда `HOTKEYS`.

## Минимальный пример

```text
> ACL SETUSER app on >s3cret ~app:* +@read +@write -@dangerous
OK
> AUTH app s3cret
OK
> SET app:1 x
OK
> GET other
(error) NOPERM No permissions to access a key
> FLUSHALL
(error) NOPERM User app has no permissions to run the 'flushall' command
```

## Когда применять, а когда нет

- ✅ Любой сервер, доступный не только локально: отдельные пользователи с минимальными правами.
- ✅ Передача данных по недоверенной сети: TLS.
- ✅ Несколько приложений на одном Redis: свой пользователь и свой префикс ключей у каждого.
- ❌ ACL не заменяют сетевую изоляцию: Redis не должен быть доступен из интернета.
- ❌ ACL по ключам — не изоляция данных: пользователи делят одну память и одну очередь команд, и один может замедлить других.
- ❌ Не храните пароли в команде запуска или в репозитории: используйте файлы и секреты платформы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовый](basics.ru.md) | открытый доступ по умолчанию, пользователи ACL, проверка прав, `ACL LOG` |
| [2. Продвинутый](advanced.ru.md) | категории и селекторы, `aclfile`, TLS и клиентские сертификаты, конфигурация, мониторинг, `HOTKEYS` |
| [3. Экспертный](expert.ru.md) | справочник правил, устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn redis 14 level 5` |
| 6. Тесты | ещё не созданы — `/learn redis 14 level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы Redis](../01-redis-basics/overview.ru.md); [06 · Персистентность](../06-persistence/overview.ru.md); [09 · Репликация и Sentinel](../09-replication-and-sentinel/overview.ru.md).
- Рядом: [13 · Производительность и память](../13-performance-and-memory/overview.ru.md); дальше [15 · Внутреннее устройство](../15-internals/overview.ru.md).
- Аналоги в других треках: [Kubernetes](../../../kubernetes/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md).
Аутентификация и диагностика в [redis-cli](../../tools/redis-cli/overview.ru.md).
