"""Helpers shared by the tests: a throwaway schema on a real PostgreSQL server."""
import os
import uuid
from pathlib import Path

import psycopg

ROOT = Path(__file__).resolve().parent.parent


def dsn():
    """Connection string: REVIEW_PG_DSN or the container from the setup section."""
    return os.environ.get(
        "REVIEW_PG_DSN", "host=127.0.0.1 port=5432 user=postgres password=review dbname=postgres connect_timeout=2"
    )


def sql(kind, name):
    """The text of original/<name>.sql or fixed/<name>.sql."""
    return (ROOT / kind / f"{name}.sql").read_text(encoding="utf-8")


def statements(text):
    """Statements of a script: comment lines removed, split on semicolons."""
    lines = [l for l in text.splitlines() if not l.strip().startswith("--")]
    return [s.strip() for s in "\n".join(lines).split(";") if s.strip()]


class Db:
    """A schema of its own; every connection of the test sees only it."""

    def __init__(self, setup_sql):
        self.name = "review_" + uuid.uuid4().hex[:10]
        self.connections = []
        with psycopg.connect(dsn(), autocommit=True) as admin:
            admin.execute(f"CREATE SCHEMA {self.name}")
        self.conn().execute(setup_sql)

    def conn(self, autocommit=True):
        c = psycopg.connect(dsn(), autocommit=autocommit, options=f"-c search_path={self.name} -c TimeZone=UTC")
        self.connections.append(c)
        return c

    def close(self):
        for c in self.connections:
            c.close()
        with psycopg.connect(dsn(), autocommit=True) as admin:
            admin.execute(f"DROP SCHEMA {self.name} CASCADE")
