---
title: "pgvector: продвинутая теория"
lang: ru
track: llm
kind: library
doc: advanced
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## HNSW и точность

Таблица на 20 000 случайных векторов с индексом:

```python
# big.py
import numpy as np
from common import conn, q

q("DROP TABLE IF EXISTS items")
q("CREATE TABLE items (id int PRIMARY KEY, tenant int, embedding vector(32))")
rng = np.random.default_rng(0)
with conn.cursor().copy("COPY items (id, tenant, embedding) FROM STDIN") as copy:
    for i in range(20000):
        copy.write_row((i, i % 100, "[" + ",".join(f"{x:.4f}" for x in rng.random(32)) + "]"))
q("CREATE INDEX ON items USING hnsw (embedding vector_cosine_ops)")
q("ANALYZE items")
query = rng.random(32)
```

```python
from big import query
from common import q

sql = "EXPLAIN (COSTS OFF) SELECT id FROM items ORDER BY embedding <=> %s LIMIT 5"
for (line,) in q(sql, query):
    print(line[:60])
q("SET enable_indexscan = off")
exact = [r[0] for r in q("SELECT id FROM items ORDER BY embedding <=> %s LIMIT 10", query)]
q("SET enable_indexscan = on")
for ef in (10, 200):
    q(f"SET hnsw.ef_search = {ef}")
    found = [r[0] for r in q("SELECT id FROM items ORDER BY embedding <=> %s LIMIT 10", query)]
    print(f"ef_search={ef}: {len(set(found) & set(exact))}/10 of the exact neighbours")
```

```text
Limit
  ->  Index Scan using items_embedding_idx on items
        Order By: (embedding <=> '[0.09837836,0.41203502,0.1
ef_search=10: 7/10 of the exact neighbours
ef_search=200: 10/10 of the exact neighbours
```

`ef_search` — сколько кандидатов просматривает поиск: больше — точнее и медленнее. Случайные векторы — трудный случай; на своих данных числа будут другими.

## Фильтр и приближённый поиск

```python
from big import query
from common import q

sql = "SELECT id FROM items WHERE tenant = 7 ORDER BY embedding <=> %s LIMIT 10"
print("default:", len(q(sql, query)), "rows")
q("SET hnsw.iterative_scan = relaxed_order")
print("iterative scan:", len(q(sql, query)), "rows")
print("rows that match the filter:", q("SELECT count(*) FROM items WHERE tenant = 7")[0][0])
```

```text
default: 2 rows
iterative scan: 10 rows
rows that match the filter: 200
```

Индекс отдаёт ограниченное число кандидатов, а фильтр применяется после, поэтому строк может оказаться меньше `LIMIT`, хотя подходящих много. Помогают iterative scan (pgvector 0.8+), больший `ef_search`, partial-индекс или партиционирование.

## Гибридный поиск в SQL

```python
import numpy as np
import seed
from common import q

sql = """
WITH semantic AS (
    SELECT id, row_number() OVER (ORDER BY embedding <=> %(v)s) AS rank FROM docs LIMIT 10
), keyword AS (
    SELECT id, row_number() OVER (ORDER BY ts_rank(to_tsvector('english', body), query) DESC) AS rank
    FROM docs, plainto_tsquery('english', %(t)s) query WHERE to_tsvector('english', body) @@ query LIMIT 10
)
SELECT d.id, d.body, round(coalesce(1.0 / (60 + s.rank), 0) + coalesce(1.0 / (60 + k.rank), 0), 4) AS score
FROM docs d LEFT JOIN semantic s USING (id) LEFT JOIN keyword k USING (id)
ORDER BY score DESC, d.id LIMIT 3
"""
from common import conn
for row in conn.execute(sql, {"v": np.array([1.0, 0.0, 0.0]), "t": "shipping"}):
    print(*row)
```

```text
4 shipping to the EU 0.0323
1 reset password 0.0164
2 change email 0.0161
```

Векторный и полнотекстовый поиски объединены reciprocal rank fusion: «shipping» поднялся наверх благодаря совпадению слова.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Эмбеддинги и векторный поиск](../../modules/06-embeddings/overview.ru.md)
- [07 · RAG](../../modules/07-rag/overview.ru.md)
- [Qdrant](../../libraries/qdrant/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)

## Источники

- [pgvector README](https://github.com/pgvector/pgvector)
- [pgvector-python](https://github.com/pgvector/pgvector-python)
- [PostgreSQL full-text search](https://www.postgresql.org/docs/17/textsearch.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
