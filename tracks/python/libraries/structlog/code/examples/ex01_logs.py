"""Example: structured logs with a processor that masks secrets.

Module: python/libraries/structlog (basics)
Run: uv run python examples/ex01_logs.py
"""

import structlog

SENSITIVE = {"password", "token"}


def mask_secrets(logger, method_name, event_dict):
    for key in SENSITIVE & event_dict.keys():
        event_dict[key] = "***"
    return event_dict


def make_logger(sink: list):
    def capture(logger, method_name, event_dict):
        sink.append(dict(event_dict))
        raise structlog.DropEvent        # nothing is printed, tests read the sink

    structlog.configure(processors=[structlog.contextvars.merge_contextvars, mask_secrets, capture])
    return structlog.get_logger()


if __name__ == "__main__":
    out: list = []
    make_logger(out).info("login", user="ann", password="x")
    print(out)
