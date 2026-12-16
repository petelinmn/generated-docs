# Task 04: each problem is shown on the original code and checked on the fixed one.
from decimal import Decimal

import pytest

from fixed import price_import as new
from original import price_import as old


def csv_file(tmp_path, *rows, encoding="utf-8"):
    path = tmp_path / "prices.csv"
    path.write_text("sku,name,price\n" + "".join(r + "\n" for r in rows), encoding=encoding)
    return str(path)


def test_comma_in_the_name(tmp_path):
    path = csv_file(tmp_path, 'A,"Cable, 2 m",10.50')
    assert old.import_prices(path) == {}
    assert new.import_prices(path) == {"A": Decimal("10.50")}


def test_price_goes_through_float(tmp_path):
    path = csv_file(tmp_path, "A,x,0.1")
    assert old.import_prices(path)["A"] != Decimal("0.1")
    assert new.import_prices(path)["A"] == Decimal("0.1")


def test_bad_row_is_silently_dropped(tmp_path):
    path = csv_file(tmp_path, "A,x,ten")
    assert old.import_prices(path) == {}
    with pytest.raises(ValueError, match="line 2"):
        new.import_prices(path)


def test_duplicate_sku(tmp_path):
    path = csv_file(tmp_path, "A,x,1", "A,x,2")
    assert old.import_prices(path)["A"] == 2
    with pytest.raises(ValueError, match="duplicate"):
        new.import_prices(path)
