"""Example: password hashing and signed tokens with audience and role checks (stdlib only).

Module: python/recipes/fastapi-auth (minimal)
Tests: uv run pytest -k auth_core
"""

import base64
import hashlib
import hmac
import json
import os


def hash_password(password: str, salt: bytes | None = None) -> str:
    salt = salt or os.urandom(16)
    digest = hashlib.scrypt(password.encode(), salt=salt, n=2 ** 14, r=8, p=1)
    return f"{salt.hex()}${digest.hex()}"


def verify_password(password: str, stored: str) -> bool:
    salt_hex, digest_hex = stored.split("$")
    candidate = hash_password(password, bytes.fromhex(salt_hex)).split("$")[1]
    return hmac.compare_digest(candidate, digest_hex)


def _b64(data: bytes) -> str:
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()


def issue_token(claims: dict, secret: bytes) -> str:
    body = _b64(json.dumps(claims, sort_keys=True).encode())
    signature = _b64(hmac.new(secret, body.encode(), hashlib.sha256).digest())
    return f"{body}.{signature}"


def verify_token(token: str, secret: bytes, audience: str, now: int, required_role: str | None = None) -> dict:
    body, _, signature = token.partition(".")
    expected = _b64(hmac.new(secret, body.encode(), hashlib.sha256).digest())
    if not hmac.compare_digest(signature, expected):
        raise PermissionError("bad signature")
    claims = json.loads(base64.urlsafe_b64decode(body + "=" * (-len(body) % 4)))
    if claims.get("aud") != audience:
        raise PermissionError("wrong audience")
    if claims.get("exp", 0) <= now:
        raise PermissionError("expired")
    if required_role and required_role not in claims.get("roles", []):
        raise PermissionError("missing role")
    return claims


if __name__ == "__main__":
    stored = hash_password("secret")
    print(verify_password("secret", stored), verify_password("other", stored))
