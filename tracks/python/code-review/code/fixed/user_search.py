import sqlite3
from contextlib import closing


def search_users(db: str, query: str, page: int, size: int = 20) -> list[tuple]:
    escaped = query.replace("\\", "\\\\").replace("%", "\\%").replace("_", "\\_")
    sql = (
        "SELECT id, name FROM users "
        "WHERE deleted = 0 AND (name LIKE ? ESCAPE '\\' OR email = ?) "
        "ORDER BY name, id "
        "LIMIT ? OFFSET ?"
    )
    with closing(sqlite3.connect(db)) as connection:
        return connection.execute(sql, (f"%{escaped}%", query, size, (page - 1) * size)).fetchall()
