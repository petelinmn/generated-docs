---
title: "Развёртывание микросервисов: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Развёртывание микросервисов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): плавное обновление, blue-green, канарейка, выключатель функции, GitOps.

## Миграции базы данных: expand / contract

Развёртывание версий идёт постепенно, поэтому одновременно работают старая и новая версии кода с одной базой. Несовместимая миграция («переименовать столбец») ломает старую. Решение — **expand/contract** (параллельные изменения):

1. **Expand**: добавить новый столбец, оставив старый; код пишет в оба.
2. Перенести данные и перевести чтение на новый.
3. **Contract**: после выпуска всех версий удалить старый столбец.

Каждый шаг совместим с предыдущей и следующей версиями кода.

## Проверки готовности и пробы

Платформа решает, пускать ли трафик на экземпляр, по **readiness** и перезапускать ли по **liveness** ([09 · Наблюдаемость](../09-observability/overview.ru.md)). При плавном обновлении новый экземпляр получает трафик только после успешной readiness; медленная инициализация без пробы приводит к ошибкам при выпуске.

## Автоматический откат

Выпуск сопровождается автоматическими проверками: доля ошибок, задержка, метрики бизнеса. При нарушении порога откат запускается без участия человека. Для канарейки используют анализ метрик за окно времени.

## Конвейер доставки

Типичный путь: сборка → модульные и контрактные тесты ([11 · Тестирование](../11-testing/overview.ru.md)) → образ → развёртывание в тестовую среду → канарейка в промышленной → полный выпуск. Один и тот же образ проходит все стадии. Подробности — в [треке CI/CD](../../../cicd/overview.ru.md).

## Выключатели функций: виды

| Вид | Срок жизни | Пример |
|---|---|---|
| выпуск (release) | короткий | включить новое оформление заказа |
| эксперимент | на время A/B-теста | сравнение двух вариантов |
| операционный | долгий | отключить тяжёлую функцию при перегрузке |
| права | долгий | функция только для платного тарифа |

Выключатели выпуска удаляют после полного включения: иначе накапливается условный код.

## Expand/contract по шагам на SQLite

Переименование колонки при поэтапной выкладке требует, чтобы старый и новый код работали одновременно. Модель прогоняет обе версии после каждого шага миграции.

```python
# Expand / contract: rename a column while old and new code run together.
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")

def old_code():
    db.execute("INSERT INTO users (name) VALUES ('old')")
    db.execute("SELECT name FROM users").fetchall()

def new_code():
    db.execute("INSERT INTO users (full_name) VALUES ('new')")
    db.execute("SELECT full_name FROM users").fetchall()

def status(step):
    result = []
    for label, code in (("old", old_code), ("new", new_code)):
        try:
            code()
            result.append(f"{label}=ok")
        except sqlite3.OperationalError:
            result.append(f"{label}=FAIL")
    print(f"{step:<22}", *result)

status("before")
db.execute("ALTER TABLE users ADD COLUMN full_name TEXT")
# Triggers keep the two columns equal whichever code writes.
db.execute("""CREATE TRIGGER fill_new AFTER INSERT ON users WHEN NEW.full_name IS NULL
              BEGIN UPDATE users SET full_name = NEW.name WHERE id = NEW.id; END""")
db.execute("""CREATE TRIGGER fill_old AFTER INSERT ON users WHEN NEW.name IS NULL
              BEGIN UPDATE users SET name = NEW.full_name WHERE id = NEW.id; END""")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
status("expanded")
print("rows out of sync:",
      db.execute("SELECT count(*) FROM users WHERE name IS NOT full_name").fetchone()[0])
db.execute("DROP TRIGGER fill_new")
db.execute("DROP TRIGGER fill_old")
db.execute("ALTER TABLE users DROP COLUMN name")
status("contracted")
```

Вывод:

```text
before                 old=ok new=FAIL
expanded               old=ok new=ok
rows out of sync: 0
contracted             old=FAIL new=ok
```

До расширения новый код не работает, после сжатия не работает старый, а между ними работают оба: выкладку и откат делают именно в этом промежутке. Триггеры копируют значение, какой бы код ни писал. Пример покрывает только вставку; для обновлений нужны такие же триггеры.

На большой таблице заполнение одним `UPDATE` надолго блокирует строки, поэтому его делают порциями. Шаг сжатия выполняют отдельным выпуском, когда убедились, что старая версия нигде не работает, включая фоновые задачи и отчёты.

## Когда использовать

| Ситуация | Подход |
|---|---|
| меняется схема базы | expand/contract |
| медленный старт сервиса | readiness-проба |
| нужен откат без человека | автоматические проверки и порог |
| долгоживущий флаг | вынести в конфигурацию прав |
| не подходит: несовместимая миграция одним шагом | ломает работающие версии |

## Попробуйте сами

1. Какие три шага у expand/contract?
2. Зачем readiness-проба при плавном обновлении?
3. Когда выключатель выпуска нужно удалить?

<details><summary>Ответы</summary>

1. Добавить новое (expand), перенести данные и перевести чтение, удалить старое (contract).
2. Чтобы новый экземпляр не получал трафик, пока не готов, иначе при выпуске будут ошибки.
3. После полного включения функции и подтверждения стабильности.

</details>

## Типичные ошибки

- ❌ Переименование столбца одной миграцией.
- ❌ Экземпляр без readiness-пробы.
- ❌ Откат кода без отката совместимой миграции данных.

## Связанные материалы

- [Предыдущий модуль: тестирование](../11-testing/overview.ru.md)
- Следующий модуль: [13 · Миграция с монолита](../13-migration/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Kubernetes. Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [Martin Fowler. BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler. CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler. Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [OpenGitOps. Principles](https://opengitops.dev/)
