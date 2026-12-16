import time
import uuid
from collections.abc import Callable

ATTEMPTS = 3


def pay(send: Callable[[dict], str], amount: int, sleep=time.sleep) -> str:
    payload = {"amount": amount, "key": str(uuid.uuid4())}
    for attempt in range(1, ATTEMPTS + 1):
        try:
            return send(payload)
        except (TimeoutError, ConnectionError):
            if attempt == ATTEMPTS:
                raise
            sleep(2 ** (attempt - 1))
    raise AssertionError("unreachable")
