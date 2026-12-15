---
title: "Sessions and cookies: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Sessions and cookies: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Session fixation

The attacker obtains an anonymous identifier, slips it to the victim (a link, a neighbouring subdomain) and waits for the victim to sign in: if the server kept the same identifier, the attacker already holds a signed-in session. The defence is to **issue a new identifier after sign-in** (and after any privilege increase); OWASP calls this mandatory.

Verified on a model (an in-memory store):

```python
def login(self, old_sid, user, rotate=True):
    if not rotate:                                        # vulnerable: keeps the ID the client brought
        self.data[old_sid]["user"] = user
        return old_sid
    self.data.pop(old_sid, None)
    return self.create(user)                              # new ID after the privilege change
```

```text
fixation, no rotation: True ada        # the planted ID now belongs to a signed-in ada
with rotation:         False None ada  # the planted ID is dead, ada has a new one
```

The second rule: the server does not accept an identifier it did not issue (`get` returns `None` for an unknown one).

## Timeouts

A session has two limits:

- **an idle timeout** — how long it may go unused;
- **an absolute timeout** — the maximum age regardless of activity.

Verified on the model (900 s of idleness, 28800 s absolute): at moment 800 the session is alive; after 901 seconds of idleness it is deleted; a session kept alive by constant activity still expired once 28900 seconds had passed since its creation.

The values are chosen by the value of the resource. OWASP gives examples for idleness: 2–5 minutes for high-value applications and 15–30 minutes for low-risk ones (examples, not limits). NIST SP 800-63B-4 sets for re-authentication: AAL1 — 30 days overall; AAL2 — 24 hours overall and 1 hour of inactivity; AAL3 — 12 hours overall and 15 minutes of inactivity.

## Sign-out

Sign-out must at least **delete the session on the server**; deleting the cookie in the browser is a supplement. Verified: after `logout` the record disappears (`get` returned `None`) and a stolen identifier stops working. If the client only erased the cookie, a stolen copy of the identifier keeps working until the timeout.

## Where to keep the identifier on the client

In a cookie with `HttpOnly`. OWASP explicitly advises not to keep authentication tokens, session identifiers, JWTs and refresh tokens in `localStorage` and `sessionStorage`: any script on the page (XSS) will read them. Responses with a session identifier are sent with `Cache-Control: no-store`.

## SameSite and CSRF

`SameSite=Lax` does not send the cookie in most cross-site subrequests, `Strict` in no cross-site navigation; this lowers the CSRF risk but does not replace tokens: see more in the [cross-site requests module](../../../application-security/modules/04-cross-site-requests/advanced.en.md). Set `SameSite` explicitly instead of relying on the default.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Redis as a session store](../../../redis/overview.en.md).

## Sources

- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [NIST SP 800-63B-4, section 2](https://pages.nist.gov/800-63-4/sp800-63b.html)
