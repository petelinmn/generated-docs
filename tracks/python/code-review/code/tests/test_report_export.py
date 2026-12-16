# Task 06: each problem is shown on the original code and checked on the fixed one.
import pytest

from fixed import report_export as new
from original import report_export as old


def test_dot_dot_escapes_the_folder(tmp_path):
    base = tmp_path / "reports"
    base.mkdir()
    old.export_report(str(base), "../evil.csv", [["a"]])
    assert (tmp_path / "evil.csv").exists()
    with pytest.raises(ValueError):
        new.export_report(str(base), "../evil2.csv", [["a"]])


def test_count_of_a_generator(tmp_path):
    assert old.export_report(str(tmp_path), "a.csv", (["x"] for _ in range(3))) == 0
    assert new.export_report(str(tmp_path), "b.csv", (["x"] for _ in range(3))) == 3


def test_failure_destroys_the_old_report(tmp_path):
    def broken():
        yield ["new"]
        raise RuntimeError("connection lost")

    for module, expected in ((old, "new\n"), (new, "old\n")):
        report = tmp_path / "r.csv"
        report.write_text("old\n", encoding="utf-8")
        with pytest.raises(RuntimeError):
            module.export_report(str(tmp_path), "r.csv", broken())
        assert report.read_text(encoding="utf-8") == expected
    assert list(tmp_path.glob("*.tmp")) == []


def test_delimiter_inside_a_value(tmp_path):
    old.export_report(str(tmp_path), "a.csv", [["a;b", "c"]])
    assert (tmp_path / "a.csv").read_text(encoding="utf-8") == "a;b;c\n"
    new.export_report(str(tmp_path), "b.csv", [["a;b", "c"]])
    assert (tmp_path / "b.csv").read_text(encoding="utf-8") == '"a;b";c\n'
