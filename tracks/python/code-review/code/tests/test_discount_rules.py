# Task 05: each problem is shown on the original code and checked on the fixed one.
import pytest

from fixed import discount_rules as new
from original import discount_rules as old


def test_all_rules_use_the_last_percent():
    assert [r(100) for r in old.build_rules([10, 50])] == [50, 50]
    assert [r(100) for r in new.build_rules([10, 50])] == [90, 50]


def test_cached_dictionary_is_shared():
    old.tier_for(1)["perks"].append("free shipping")
    assert old.tier_for(1)["perks"] == ["free shipping"]
    new.tier_for(1)["perks"].append("free shipping")
    assert new.tier_for(1)["perks"] == []


def test_zero_price_is_not_missing():
    rules = [lambda p: 0, lambda p: 50]
    assert old.best_price(100, rules) == 50
    assert new.best_price(100, rules) == 0


def test_no_rules():
    with pytest.raises(TypeError):
        old.best_price(100)
    assert new.best_price(100) == 100
