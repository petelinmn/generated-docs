import time
import uuid
from collections.abc import Callable

RETRIES = 3


def pay(send: Callable[[dict], str], amount: int, sleep=time.sleep) -> str | None:
    attempt = 0
    while attempt <= RETRIES:
        payload = {"amount": amount, "key": str(uuid.uuid4())}
        try:
            return send(payload)
        except Exception as error:
            print(f"attempt {attempt} failed: {error}")
            attempt += 1
            sleep(attempt)
    return None
