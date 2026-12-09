"""Solution: exercise 4, a lazy log pipeline.

Module: python/07-iterators-and-generators (exercises)
Tests: uv run pytest -k log_pipeline
"""

def parse(lines):
    for line in lines:
        level, _, message = line.partition(" ")
        yield level, message


def only(level: str, records):
    return (r for r in records if r[0] == level)


def messages(records):
    return (message for _, message in records)


if __name__ == "__main__":
    logs = ["INFO start", "ERROR disk full", "ERROR timeout", "INFO done"]
    print(list(messages(only("ERROR", parse(logs)))))
