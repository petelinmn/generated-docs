"""Example: a small CLI with subcommands, errors on stderr and exit codes.

Module: python/recipes/cli-app (minimal)
Tests: uv run pytest -k cli
"""

import argparse
import sys


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(prog="textool")
    sub = parser.add_subparsers(dest="command", required=True)
    count = sub.add_parser("count", help="count lines, words and characters")
    count.add_argument("path")
    return parser


def main(argv: list[str] | None = None, out=sys.stdout, err=sys.stderr) -> int:
    args = build_parser().parse_args(argv)
    if args.command == "count":
        try:
            with open(args.path, encoding="utf-8") as handle:
                text = handle.read()
        except OSError as exc:
            print(f"error: {exc.strerror}: {args.path}", file=err)
            return 2
        print(f"{len(text.splitlines())} {len(text.split())} {len(text)}", file=out)
        return 0
    return 1


if __name__ == "__main__":
    sys.exit(main())
