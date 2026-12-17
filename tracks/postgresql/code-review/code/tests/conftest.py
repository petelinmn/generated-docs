import pytest
import psycopg

import helpers


@pytest.fixture
def make_db():
    """Creates a schema from a setup script; skipped when no server is running."""
    made = []

    def make(setup_sql=""):
        try:
            db = helpers.Db(setup_sql)
        except psycopg.OperationalError as error:
            pytest.skip(f"no PostgreSQL server: {error}")
        made.append(db)
        return db

    yield make
    for db in made:
        db.close()
