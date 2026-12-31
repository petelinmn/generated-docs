---
title: "08 · Миграции Alembic: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Миграции Alembic: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [блокировки в PostgreSQL](../../../postgresql/modules/06-transactions/overview.ru.md) · **Время:** ~1,5 ч

## Та же история на PostgreSQL

Нужна пустая база `teas`. Те же файлы без изменений:

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic upgrade head 2>&1 | grep Running
alembic upgrade 0001:0002 --sql 2>/dev/null
```

```text
INFO  [alembic.runtime.migration] Running upgrade  -> 0001, create tea
INFO  [alembic.runtime.migration] Running upgrade 0001 -> 0002, add price
BEGIN;

-- Running upgrade 0001 -> 0002

ALTER TABLE tea ADD COLUMN price INTEGER DEFAULT '0' NOT NULL;

UPDATE alembic_version SET version_num='0002' WHERE alembic_version.version_num = '0001';

COMMIT;
```

`--sql` печатает команды, не выполняя их: такой файл отдают администратору или прикладывают к ревью. Схема и номер версии меняются в одной транзакции: при ошибке PostgreSQL отменит всё.

## Переименование

В модели `name` стал `title`, а у цены появился индекс. Черновик:

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic revision --autogenerate --rev-id draft -m "rename" 2>&1 | grep Detected
grep "    op\.\(add\|drop\)_column" migrations/versions/draft_rename.py | head -n 2
rm migrations/versions/draft_rename.py  # this draft would lose all the names
```

```text
INFO  [alembic.ddl.postgresql] Detected sequence named 'tea_id_seq' as owned by integer column 'tea(id)', assuming SERIAL and omitting
INFO  [alembic.autogenerate.compare.tables] Detected added column 'tea.title'
INFO  [alembic.autogenerate.compare.constraints] Detected added index 'ix_tea_price' on '('price',)'
INFO  [alembic.autogenerate.compare.tables] Detected removed column 'tea.name'
    op.add_column('tea', sa.Column('title', sa.String(), nullable=False))
    op.drop_column('tea', 'name')
```

Для сравнения «было и стало» переименование неотличимо от удаления и добавления. Все названия пропали бы. Правильная ревизия написана руками:

```python
"""rename name to title, index price"""

from alembic import op

revision = "0003"
down_revision = "0002"


def upgrade() -> None:
    op.execute("SET LOCAL lock_timeout = '2s'")  # better to fail than to stop the whole shop
    op.alter_column("tea", "name", new_column_name="title")
    with op.get_context().autocommit_block():  # CONCURRENTLY is impossible in a transaction
        op.create_index("ix_tea_price", "tea", ["price"], postgresql_concurrently=True, if_not_exists=True)


def downgrade() -> None:
    with op.get_context().autocommit_block():
        op.drop_index("ix_tea_price", "tea", postgresql_concurrently=True, if_exists=True)
    op.alter_column("tea", "title", new_column_name="name")
```

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
alembic upgrade head --sql 2>/dev/null | sed -n '/-> 0003/,$p'
alembic upgrade head 2>&1 | grep Running
alembic check 2>&1 | tail -n 1
```

```text
-- Running upgrade 0002 -> 0003

SET LOCAL lock_timeout = '2s';

ALTER TABLE tea RENAME name TO title;

COMMIT;

CREATE INDEX CONCURRENTLY IF NOT EXISTS ix_tea_price ON tea (price);

BEGIN;

UPDATE alembic_version SET version_num='0003' WHERE alembic_version.version_num = '0002';

COMMIT;

INFO  [alembic.runtime.migration] Running upgrade 0002 -> 0003, rename name to title, index price
No new upgrade operations detected.
```

- `lock_timeout`: `ALTER TABLE` ждёт долгий запрос, а за ним встают все остальные. Лучше отказаться через две секунды и повторить.
- `CREATE INDEX CONCURRENTLY` не останавливает запись, но не работает в транзакции: `autocommit_block` закрывает её и открывает новую.
- `if_not_exists` позволяет повторить ревизию, прерванную посередине.

> ⚠️ Прерванный `CONCURRENTLY` оставляет негодный индекс (`INVALID`). `IF NOT EXISTS` его пропустит, поэтому сначала удалите его.

## Изменение данных

```python
"""add slug and fill it in portions"""

import sqlalchemy as sa
from alembic import op

revision = "0004"
down_revision = "0003"

# a copy of only what the migration needs: the models of the application will change later
tea = sa.table("tea", sa.column("id", sa.Integer), sa.column("title", sa.String), sa.column("slug", sa.String))


def upgrade() -> None:
    op.add_column("tea", sa.Column("slug", sa.String(), nullable=True))
    connection = op.get_bind()
    portion = sa.select(tea.c.id).where(tea.c.slug.is_(None)).limit(1000).scalar_subquery()
    fill = sa.update(tea).where(tea.c.id.in_(portion)).values(slug=sa.func.lower(tea.c.title))
    while (changed := connection.execute(fill).rowcount) > 0:
        print("filled:", changed)
    op.alter_column("tea", "slug", nullable=False)


def downgrade() -> None:
    op.drop_column("tea", "slug")
```

Перед запуском таблица заполнена:

```python
import os

from sqlalchemy import create_engine, text

with create_engine(os.environ["DATABASE_URL"]).begin() as connection:
    connection.execute(text("INSERT INTO tea (title) SELECT 'Tea ' || n FROM generate_series(1, 2500) n"))
```

```bash
export DATABASE_URL=postgresql+psycopg://postgres:postgres@127.0.0.1:5432/teas
python seed.py  # 2500 teas
alembic upgrade head 2>/dev/null
alembic check 2>&1 | tail -n 1
```

```text
filled: 1000
filled: 1000
filled: 500
FAILED: New upgrade operations detected: [('remove_column', None, 'tea', Column('slug', VARCHAR(), table=<tea>, nullable=False))]
```

- Таблица описана заново, с нужными столбцами. Импорт `Tea` из приложения сломался бы через год, когда модель изменится.
- Порции по 1000 строк здесь в одной транзакции; на больших таблицах фиксируйте каждую порцию или выносите заполнение в отдельную задачу.
- `alembic check` заметил, что столбца нет в модели.

## Связанные материалы

- [Отображение ORM](../03-orm-mapping/overview.ru.md)
- [Модели и миграции Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Миграции EF Core](../../../entity-framework-core/modules/06-migrations/overview.ru.md)
- [Миграции в рабочей среде](../../../entity-framework-core/modules/18-migrations-in-production/overview.ru.md)
- [Миграции в Rust](../../../rust-databases/modules/04-migrations/overview.ru.md)

## Источники

- [Alembic: operations](https://alembic.sqlalchemy.org/en/latest/ops.html)
- [Alembic: autocommit_block](https://alembic.sqlalchemy.org/en/latest/api/runtime.html#alembic.runtime.migration.MigrationContext.autocommit_block)
- [PostgreSQL: building indexes concurrently](https://www.postgresql.org/docs/17/sql-createindex.html#SQL-CREATEINDEX-CONCURRENTLY)
