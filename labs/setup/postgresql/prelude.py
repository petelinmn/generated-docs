import os

import psycopg

# Always the lab server: an inherited DATABASE_URL could point at a database that matters.
os.environ.update(PGHOST="127.0.0.1", PGPORT="__PG_PORT__", PGUSER="postgres", PGPASSWORD="learn", PGDATABASE="lab")
os.environ["DATABASE_URL"] = "postgresql://postgres:learn@127.0.0.1:__PG_PORT__/lab"

# Every file starts from an empty database "lab".
with psycopg.connect(dbname="learn", autocommit=True) as _admin:
    if _admin.execute("SELECT current_setting('learn.lab', true)").fetchone()[0] != "on":
        raise SystemExit("This is not the lab server. Start it with: python labs/lab.py up postgresql")
    _admin.execute("DROP DATABASE IF EXISTS lab WITH (FORCE)")
    _admin.execute("CREATE DATABASE lab")
