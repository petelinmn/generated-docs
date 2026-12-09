"""Solution: exercises 2 to 4, decorators with arguments, validation and TTL cache.

Module: python/10-decorators-and-closures (exercises)
Tests: uv run pytest -k decorators
"""

import functools
import time


def rate_limit(max_calls: int, per_seconds: float, clock=time.monotonic):
    """Allow max_calls per sliding window; the clock is injectable for deterministic tests."""
    def decorator(func):
        stamps: list[float] = []

        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            now = clock()
            while stamps and now - stamps[0] >= per_seconds:
                stamps.pop(0)
            if len(stamps) >= max_calls:
                raise RuntimeError("rate limit exceeded")
            stamps.append(now)
            return func(*args, **kwargs)
        return wrapper
    return decorator


def validate_args(**checks):
    def decorator(func):
        names = func.__code__.co_varnames[: func.__code__.co_argcount]

        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            bound = dict(zip(names, args)) | kwargs
            for name, check in checks.items():
                if name in bound and not check(bound[name]):
                    raise ValueError(f"invalid {name}: {bound[name]!r}")
            return func(*args, **kwargs)
        return wrapper
    return decorator


def ttl_cache(ttl: float, clock=time.monotonic):
    def decorator(func):
        store: dict = {}

        @functools.wraps(func)
        def wrapper(*args):
            now = clock()
            hit = store.get(args)
            if hit is not None and now - hit[0] < ttl:
                return hit[1]
            value = func(*args)
            store[args] = (now, value)
            return value
        return wrapper
    return decorator


if __name__ == "__main__":
    @ttl_cache(10)
    def square(x):
        return x * x
    print(square(3), square(3))
