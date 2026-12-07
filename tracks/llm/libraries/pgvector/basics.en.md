---
title: "pgvector: basics"
lang: en
track: llm
kind: library
doc: basics
slug: pgvector
part: 2
tags: [pgvector, postgresql, vector-database, semantic-search, hnsw]
versions: "pgvector 0.8, PostgreSQL 17, psycopg 3.3.9"
status: draft
updated: 2026-12-07
---

# pgvector: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A server for experiments and the client:

```bash
docker run -d --name learn-pgvector -e POSTGRES_PASSWORD=learn -p 127.0.0.1:55439:5432 pgvector/pgvector:pg17
uv add "psycopg[binary]" pgvector numpy
```

## Connection and table

```python
# common.py
import os
import psycopg
from pgvector.psycopg import register_vector

conn = psycopg.connect(os.environ["PG_DSN"], autocommit=True)
conn.execute("CREATE EXTENSION IF NOT EXISTS vector")
register_vector(conn)


def q(sql, *args):
    cur = conn.execute(sql, args or None)
    return cur.fetchall() if cur.description else cur.statusmessage
```

```python
# seed.py
import numpy as np
from common import conn, q

q("DROP TABLE IF EXISTS docs")
q("CREATE TABLE docs (id int PRIMARY KEY, team text, body text, embedding vector(3))")
for row in [(1, "a", "reset password", [0.9, 0.1, 0.0]), (2, "a", "change email", [0.8, 0.2, 0.1]),
            (3, "b", "refund timing", [0.0, 0.9, 0.4]), (4, "b", "shipping to the EU", [0.1, 0.0, 0.9])]:
    q("INSERT INTO docs VALUES (%s, %s, %s, %s)", *row[:3], np.array(row[3]))
```

## Nearest-neighbour search

```python
import numpy as np
import seed
from common import q

query = np.array([1.0, 0.0, 0.0])
for row in q("SELECT id, body, round((embedding <=> %s)::numeric, 3) FROM docs ORDER BY embedding <=> %s LIMIT 3",
             query, query):
    print(row[0], row[1], row[2])
```

```text
1 reset password 0.006
2 change email 0.037
4 shipping to the EU 0.890
```

## Distance operators

```python
from common import q

for op in ("<->", "<#>", "<=>", "<+>"):
    print(op, round(q(f"SELECT '[1,2]'::vector {op} '[2,4]'::vector")[0][0], 4))
```

```text
<-> 2.2361
<#> -10.0
<=> 0.0
<+> 3.0
```

| Operator | Distance | Index operator class |
|---|---|---|
| `<->` | Euclidean (L2) | `vector_l2_ops` |
| `<#>` | negated inner product | `vector_ip_ops` |
| `<=>` | cosine | `vector_cosine_ops` |
| `<+>` | Manhattan (L1) | `vector_l1_ops` |

```python
import psycopg
from common import q

try:
    q("SELECT '[1,2]'::vector <-> '[1,2,3]'::vector")
except psycopg.Error as e:
    print(e.diag.message_primary)
```

```text
different vector dimensions 2 and 3
```

## Related materials

- [Advanced theory](advanced.en.md)
- [06 · Embeddings and vector search](../../modules/06-embeddings/overview.en.md)
- [07 · RAG](../../modules/07-rag/overview.en.md)
- [Qdrant](../../libraries/qdrant/overview.en.md)
- [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)

## Sources

- [pgvector README](https://github.com/pgvector/pgvector)
- [pgvector-python](https://github.com/pgvector/pgvector-python)
- [PostgreSQL full-text search](https://www.postgresql.org/docs/17/textsearch.html)
- [CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
