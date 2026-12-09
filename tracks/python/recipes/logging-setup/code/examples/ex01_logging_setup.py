"""Example: two handlers with different levels and a filter that masks secrets.

Module: python/recipes/logging-setup (minimal)
Tests: uv run pytest -k logging_setup
"""

import logging
import re

SECRET = re.compile(r"(password|token)=\S+", re.I)


class MaskSecrets(logging.Filter):
    def filter(self, record: logging.LogRecord) -> bool:
        record.msg = SECRET.sub(r"\1=***", record.getMessage())
        record.args = ()
        return True


def build_logger(name: str, console_stream, file_stream) -> logging.Logger:
    logger = logging.getLogger(name)
    logger.handlers.clear()
    logger.setLevel(logging.DEBUG)
    logger.propagate = False
    fmt = logging.Formatter("%(levelname)s %(message)s")
    for stream, level in ((console_stream, logging.WARNING), (file_stream, logging.DEBUG)):
        handler = logging.StreamHandler(stream)
        handler.setLevel(level)
        handler.setFormatter(fmt)
        handler.addFilter(MaskSecrets())
        logger.addHandler(handler)
    return logger


if __name__ == "__main__":
    import sys
    build_logger("demo", sys.stdout, sys.stderr).warning("login password=hunter2")
