"""Solution: exercise 4, collect every validation error with an ExceptionGroup.

Module: python/06-exceptions-and-context-managers (exercises)
Tests: uv run pytest -k validate_all
"""

def validate(record: dict) -> None:
    errors: list[Exception] = []
    if not isinstance(record.get("name"), str) or not record["name"]:
        errors.append(ValueError("name is required"))
    if not isinstance(record.get("age"), int) or record["age"] < 0:
        errors.append(ValueError("age must be a non-negative int"))
    if errors:
        raise ExceptionGroup("invalid record", errors)


if __name__ == "__main__":
    try:
        validate({"name": "", "age": -1})
    except* ValueError as group:
        print([str(e) for e in group.exceptions])
