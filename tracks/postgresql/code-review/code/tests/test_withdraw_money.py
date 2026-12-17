# Task 02: each problem is shown on the original SQL and checked on the fixed one.
import threading
import time

import psycopg
import pytest

import helpers

pytestmark = pytest.mark.integration

SETUP = """
CREATE TABLE accounts (id integer PRIMARY KEY, balance numeric(12, 2) NOT NULL CHECK (balance >= 0));
CREATE TABLE ledger (id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY, account_id integer NOT NULL, amount numeric(12, 2) NOT NULL);
INSERT INTO accounts VALUES (1, 100);
"""


def balance(conn):
    return conn.execute("SELECT balance FROM accounts WHERE id = 1").fetchone()[0]


def journal(conn):
    return conn.execute("SELECT COALESCE(sum(amount), 0) FROM ledger").fetchone()[0]


def service_original(conn, amount, account=1, between=None):
    """The service of the PR: three statements, the arithmetic is done in the application."""
    select, update, insert = helpers.statements(helpers.sql("original", "withdraw_money"))
    row = conn.execute(select, {"id": account}).fetchone()
    if row is None or row[0] < amount:
        return False
    if between:
        between()
    conn.execute(update, {"id": account, "new_balance": row[0] - amount})
    conn.execute(insert, {"id": account, "amount": amount})
    return True


def withdraw_fixed(conn, amount, account=1):
    rows = conn.execute(helpers.sql("fixed", "withdraw_money"), {"id": account, "amount": amount}).fetchall()
    return bool(rows)


def test_two_withdrawals_both_succeed_and_one_is_lost(make_db):
    db = make_db(SETUP)
    a, b = db.conn(), db.conn()
    # B reads the balance before A has written: the classic lost update
    select = helpers.statements(helpers.sql("original", "withdraw_money"))[0]
    seen_by_b = b.execute(select, {"id": 1}).fetchone()[0]
    assert service_original(a, 80)
    update, insert = helpers.statements(helpers.sql("original", "withdraw_money"))[1:]
    b.execute(update, {"id": 1, "new_balance": seen_by_b - 80})
    b.execute(insert, {"id": 1, "amount": 80})
    # 160 was withdrawn according to the journal, yet the account lost only 80
    assert balance(a) == 20
    assert journal(a) == -160


def test_a_negative_amount_adds_money(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    assert service_original(conn, -50)
    assert balance(conn) == 150


def test_a_failure_between_the_statements_loses_the_record(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    break_journal = lambda: conn.execute("ALTER TABLE ledger RENAME TO ledger_gone")
    with pytest.raises(psycopg.errors.UndefinedTable):
        # the journal becomes unavailable after the check and before the insert
        service_original(conn, 30, between=break_journal)
    assert balance(conn) == 70  # the money is gone, there is no record of it


def test_fixed_withdraws_and_records(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    assert withdraw_fixed(conn, 30)
    assert balance(conn) == 70
    assert journal(conn) == -30


def test_fixed_refuses_a_negative_amount_and_too_much(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    assert not withdraw_fixed(conn, -50)
    assert not withdraw_fixed(conn, 100.01)
    assert (balance(conn), journal(conn)) == (100, 0)


def test_fixed_refuses_a_missing_account_without_a_journal_record(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    assert not withdraw_fixed(conn, 10, account=99)
    assert journal(conn) == 0


def test_fixed_is_atomic_when_the_journal_fails(make_db):
    db = make_db(SETUP)
    conn = db.conn()
    conn.execute("ALTER TABLE ledger RENAME TO ledger_gone")
    with pytest.raises(psycopg.errors.UndefinedTable):
        withdraw_fixed(conn, 30)
    assert balance(conn) == 100


def test_fixed_second_concurrent_withdrawal_waits_and_is_refused(make_db):
    db = make_db(SETUP)
    a, b = db.conn(autocommit=False), db.conn()
    results = []
    assert withdraw_fixed(a, 80)  # A holds the row lock until it commits
    worker = threading.Thread(target=lambda: results.append(withdraw_fixed(b, 80)))
    worker.start()
    time.sleep(0.3)
    assert results == []  # B is waiting for the lock
    a.commit()
    worker.join(5)
    # B re-checks the guard against the committed balance of 20
    assert results == [False]
    assert (balance(b), journal(b)) == (20, -80)
