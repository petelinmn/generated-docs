---
title: "Управление конфигурацией: масштаб и грани"
lang: ru
track: python
kind: recipe
doc: expert
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Управление конфигурацией: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2, pydantic-settings 2.16.4.

## Секреты в кластере

В Kubernetes секреты монтируют как файлы в каталог (например, `/run/secrets`) — тогда `secrets_dir="/run/secrets"` читает их без переменных окружения, а значения не видны в `docker inspect`/описании пода и не наследуются дочерними процессами. Не-секретные настройки идут из ConfigMap как переменные окружения. Файл секрета часто заканчивается переводом строки — pydantic-settings его обрезает (в примере выше `from-a-file` без `\n`).

## Грани и подвохи

- **Пустая строка — значение.** `APP_TOKEN=""` даёт пустую строку, а не значение по умолчанию; `env_ignore_empty=True` игнорирует пустые переменные.
- **`.env` ищется относительно текущей папки**, а не файла с кодом: запуск из другой папки «теряет» файл. В проде файл не нужен; для разработки задавайте абсолютный путь.
- **Список через запятую не работает по умолчанию:** `APP_HOSTS=a,b` → `SettingsError`; используйте JSON или `NoDecode` с собственным валидатором.
- **Булевы строки:** `yes`, `on`, `1`, `true` → `True`; `no`, `off`, `0`, `false` → `False`; всё остальное — ошибка.
- **Кэш `get_settings()` в тестах.** Если не сбросить кэш, значения прошлого теста останутся.
- **Побочные эффекты при импорте.** `settings = Settings()` на уровне модуля падает при импорте (в том числе в тестах и при сборке документации); предпочтите фабрику.
- **Утечка в логах и ошибках.** `hide_input_in_errors`, `SecretStr`, и не логируйте `model_dump()` целиком.
- **Регистр.** Имена переменных не чувствительны к регистру по умолчанию (`case_sensitive=False`); на Linux при `case_sensitive=True` `APP_x` и `APP_X` — разные переменные.

## Горячая перезагрузка

`Settings` читаются при создании. Менять настройки на лету можно, но это отдельная задача: нужен сигнал (`SIGHUP`), опрос файла или внешний сервис; уже созданные объекты (пулы соединений) надо пересоздавать. Чаще надёжнее перезапуск: Kubernetes делает его бесплатно при изменении Deployment.

## Альтернативы

- **`os.environ`/`os.getenv`**: ноль зависимостей для маленьких скриптов.
- **Dynaconf**: много форматов, профили, слои.
- **Hydra/OmegaConf**: иерархическая конфигурация с композицией, популярна в ML.
- **python-decouple, environs**: лёгкие библиотеки для `.env` и преобразования типов.
- **Конфигурационные сервисы** (Consul, etcd, Parameter Store): общие настройки для многих сервисов.

## Вопросы с собеседований

<details><summary>1. Что такое конфигурация по принципам 12-factor?</summary>

Настройки, которые меняются между окружениями (адреса, ключи), хранятся в переменных окружения, а не в коде; один и тот же артефакт запускается в dev, тесте и проде.

→ [basics](basics.ru.md#задача)

</details>

<details><summary>2. В каком порядке pydantic-settings берёт значения?</summary>

Аргументы конструктора, переменные окружения, файл `.env`, файлы секретов, значения по умолчанию — раньше стоящий источник перекрывает позже стоящие.

→ [advanced](advanced.ru.md#порядок-источников)

</details>

<details><summary>3. Что произойдёт при отсутствии обязательной настройки?</summary>

`ValidationError` при создании `Settings()` — приложение падает при старте, а не посреди работы. Это желаемое поведение (fail fast).

→ [basics](basics.ru.md#ошибки-конфигурации)

</details>

<details><summary>4. Зачем `SecretStr`?</summary>

Значение не попадает в `repr`, логи и сообщения; получить его можно только явно через `get_secret_value()`.

→ [advanced](advanced.ru.md#секреты)

</details>

<details><summary>5. Как передать вложенные настройки через переменные окружения?</summary>

`env_nested_delimiter="__"`: `APP_DB__PORT=6543` попадает в `settings.db.port`; списки и словари — JSON-строкой.

→ [advanced](advanced.ru.md#вложенные-настройки)

</details>

<details><summary>6. Зачем `lru_cache` на `get_settings()`?</summary>

Настройки читаются один раз и разделяются между вызовами (удобно как зависимость FastAPI). В тестах кэш сбрасывают `cache_clear()`.

→ [advanced](advanced.ru.md#кэш-и-тесты)

</details>

<details><summary>7. Почему `Settings()` падает с `extra_forbidden`, когда в `.env` есть чужие ключи?</summary>

У `BaseSettings` по умолчанию `extra="forbid"`: неизвестные ключи из `.env` — ошибка. Лечится `extra="ignore"` или префиксом.

→ [advanced](advanced.ru.md#подвохи-источников)

</details>

<details><summary>8. Как не хранить секреты в переменных окружения?</summary>

Файлы секретов (`secrets_dir`, например смонтированные из Kubernetes Secret): имя файла — имя поля, содержимое — значение.

→ [expert](expert.ru.md#секреты-в-кластере)

</details>

<details><summary>9. Можно ли менять настройки без перезапуска?</summary>

Обычно нет: `Settings` читаются при старте. Горячая перезагрузка требует отдельного механизма (сигнал, опрос, внешний сервис конфигурации) и осторожности с уже созданными объектами.

→ [expert](expert.ru.md#горячая-перезагрузка)

</details>

<details><summary>10. Когда pydantic-settings — не лучший выбор?</summary>

Нужна иерархическая конфигурация со слоями и композицией (Hydra), много форматов и профилей (Dynaconf), либо достаточно нескольких `os.environ.get` в маленьком скрипте.

→ [expert](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [Pydantic](../../libraries/pydantic/overview.ru.md)
- [Kubernetes: ConfigMap и Secret](../../../kubernetes/overview.ru.md)

## Источники

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [pydantic-settings: Parsing environment variable values](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#parsing-environment-variable-values)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [The Twelve-Factor App: Config](https://12factor.net/config)
