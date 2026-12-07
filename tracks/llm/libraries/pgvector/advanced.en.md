---
title: "pgvector: advanced"
lang: en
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

# pgvector: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Indexes and their consequences.

## HNSW and accuracy

A table of 20,000 random vectors with an index:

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

`ef_search` is how many candidates the search examines: more is more accurate and slower. Random vectors are a hard case; your data will give different numbers.

## Filtering with an approximate index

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

The index yields a bounded number of candidates and the filter applies afterwards, so you may get fewer rows than `LIMIT` although many qualify. Iterative scans (pgvector 0.8+), a larger `ef_search`, a partial index or partitioning help.

## Hybrid search in SQL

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

Vector and full-text search are merged with reciprocal rank fusion: "shipping" rose to the top thanks to the word match.

## Related materials

- [Expert theory](expert.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)

## Sources

- [pgvector README](https://github.com/pgvector/pgvector)
- [pgvector-python](https://github.com/pgvector/pgvector-python)
- [PostgreSQL full-text search](https://www.postgresql.org/docs/17/textsearch.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
