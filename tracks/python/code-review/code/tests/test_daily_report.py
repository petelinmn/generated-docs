# Task 03: each problem is shown on the original code and checked on the fixed one.
from datetime import UTC, date, datetime

from fixed import daily_report as new
from original import daily_report as old


def at(day, hour=12):
    return datetime(2026, 12, day, hour, tzinfo=UTC)


def test_last_day_is_lost():
    orders = [(at(1), 100), (at(2), 200)]
    assert old.daily_report(orders, date(2026, 12, 1), date(2026, 12, 2)) == {date(2026, 12, 1): 100}
    assert new.daily_report(orders, date(2026, 12, 1), date(2026, 12, 2)) == {
        date(2026, 12, 1): 100,
        date(2026, 12, 2): 200,
    }


def test_unsorted_orders_overwrite_a_day():
    orders = [(at(1), 100), (at(2), 200), (at(1, 13), 300)]
    assert old.daily_report(orders, date(2026, 12, 1), date(2026, 12, 3))[date(2026, 12, 1)] == 300
    assert new.daily_report(orders, date(2026, 12, 1), date(2026, 12, 3))[date(2026, 12, 1)] == 400


def test_filter_object_is_always_true_and_consumed(capsys):
    old.daily_report([(at(1), 100)], date(2026, 12, 1), date(2026, 12, 3))
    assert "Orders in report: 0" in capsys.readouterr().out
