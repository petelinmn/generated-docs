# Task 01: each problem is shown on the original code and checked on the fixed one.
from datetime import date
from decimal import Decimal

import pytest

from fixed import cart_total as new
from original import cart_total as old

DAY = date(2026, 12, 1)


def test_code_in_another_case():
    assert old.cart_total([(Decimal("100"), 1)], "sale10", DAY) == Decimal("100")
    assert new.cart_total([(Decimal("100"), 1)], "sale10", DAY) == Decimal("90")


def test_last_day_of_the_code():
    last = date(2026, 12, 31)
    assert old.cart_total([(Decimal("100"), 1)], "SALE10", last) == Decimal("100")
    assert new.cart_total([(Decimal("100"), 1)], "SALE10", last) == Decimal("90")


def test_half_a_cent():
    assert old.cart_total([(Decimal("0.125"), 1)], None, DAY) == Decimal("0.12")
    assert new.cart_total([(Decimal("0.125"), 1)], None, DAY) == Decimal("0.13")


def test_invalid_quantity_makes_the_order_free():
    assert old.cart_total([(Decimal("100"), -1)], None, DAY) == 0
    with pytest.raises(ValueError):
        new.cart_total([(Decimal("100"), -1)], None, DAY)
