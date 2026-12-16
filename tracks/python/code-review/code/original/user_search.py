import sqlite3


def search_users(db: str, query: str, page: int, size: int = 20) -> list[tuple]:
    with sqlite3.connect(db) as connection:
        sql = (
            "SELECT id, name FROM users "
            f"WHERE deleted = 0 AND name LIKE '%{query}%' OR email = '{query}' "
            "ORDER BY name "
            f"LIMIT {size} OFFSET {page * size}"
        )
        return connection.execute(sql).fetchall()
