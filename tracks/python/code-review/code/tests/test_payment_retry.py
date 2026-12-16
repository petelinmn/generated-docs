# Task 07: each problem is shown on the original code and checked on the fixed one.
import pytest

from fixed import payment_retry as new
from original import payment_retry as old


def failing(error):
    calls = []

    def send(payload):
        calls.append(payload)
        raise error

    return send, calls


def run_old(send, pauses):
    return old.pay(send, 100, sleep=pauses.append)


def test_four_attempts_instead_of_three():
    send, calls = failing(TimeoutError())
    assert run_old(send, []) is None
    assert len(calls) == 4

    send, calls = failing(TimeoutError())
    with pytest.raises(TimeoutError):
        new.pay(send, 100, sleep=lambda s: None)
    assert len(calls) == 3


def test_new_key_on_every_attempt():
    send, calls = failing(TimeoutError())
    run_old(send, [])
    assert len({c["key"] for c in calls}) == 4

    send, calls = failing(TimeoutError())
    with pytest.raises(TimeoutError):
        new.pay(send, 100, sleep=lambda s: None)
    assert len({c["key"] for c in calls}) == 1


def test_rejected_payment_is_retried():
    send, calls = failing(ValueError("bad card"))
    run_old(send, [])
    assert len(calls) == 4

    send, calls = failing(ValueError("bad card"))
    with pytest.raises(ValueError):
        new.pay(send, 100, sleep=lambda s: None)
    assert len(calls) == 1


def test_pauses():
    old_pauses, new_pauses = [], []
    run_old(failing(TimeoutError())[0], old_pauses)
    with pytest.raises(TimeoutError):
        new.pay(failing(TimeoutError())[0], 100, sleep=new_pauses.append)
    assert old_pauses == [1, 2, 3, 4]
    assert new_pauses == [1, 2]
