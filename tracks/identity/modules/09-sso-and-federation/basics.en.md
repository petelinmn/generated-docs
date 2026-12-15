---
title: "SSO and federation: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
versions: "SAML 2.0, SCIM 2.0 (RFC 7643, RFC 7644), Python 3.14"
status: draft
updated: 2026-12-15
---

# SSO and federation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [identity providers](../08-identity-providers/basics.en.md), [OpenID Connect](../07-openid-connect/basics.en.md) · **Time:** ~1.5 h

## The idea of SSO

Without SSO every application has its own passwords. With SSO the user authenticates at the IdP and applications trust its confirmation. After verifying it, the application creates its own session ([sessions and cookies](../03-sessions-and-cookies/basics.en.md)).

```mermaid
sequenceDiagram
    participant U as Browser
    participant SP as Application (SP)
    participant IdP as Provider (IdP)
    U->>SP: open the application
    SP-->>U: redirect to the IdP with a request
    U->>IdP: sign-in request
    IdP-->>U: sign-in, a signed confirmation
    U->>SP: the confirmation
    SP-->>U: the application session
```

## SAML 2.0

SAML is an XML protocol. The roles: the principal (the user), the IdP, the SP. The IdP issues an **assertion** with authentication statements, attributes (for example a role) and authorization decisions. It travels through the browser by the bindings HTTP Redirect (GET), HTTP POST and HTTP Artifact.

Verified by running (Python 3.14, standard library). Parsing and checking an assertion: the issuer, the validity window, the recipient, replay:

```python
NS = {"saml": "urn:oasis:names:tc:SAML:2.0:assertion"}
ASSERTION = """<saml:Assertion xmlns:saml="urn:oasis:names:tc:SAML:2.0:assertion" ID="_a1" Version="2.0">
  <saml:Issuer>https://idp.example</saml:Issuer>
  <saml:Subject><saml:NameID>ada@example.com</saml:NameID></saml:Subject>
  <saml:Conditions NotBefore="2026-01-01T12:00:00Z" NotOnOrAfter="2026-01-01T12:05:00Z">
    <saml:AudienceRestriction><saml:Audience>https://sp.example</saml:Audience></saml:AudienceRestriction>
  </saml:Conditions>
  <saml:AttributeStatement><saml:Attribute Name="role"><saml:AttributeValue>admin</saml:AttributeValue></saml:Attribute></saml:AttributeStatement>
</saml:Assertion>"""
seen_ids = set()

def check_assertion(xml, *, sp, idp, now):
    a = ET.fromstring(xml)                                  # signature must be verified BEFORE this in real code
    if a.findtext("saml:Issuer", namespaces=NS) != idp: return "wrong issuer"
    c = a.find("saml:Conditions", NS)
    iso = lambda s: datetime.fromisoformat(s.replace("Z", "+00:00"))
    if now < iso(c.get("NotBefore")) or now >= iso(c.get("NotOnOrAfter")): return "outside validity window"
    if a.findtext("saml:Conditions/saml:AudienceRestriction/saml:Audience", namespaces=NS) != sp: return "wrong audience"
    if a.get("ID") in seen_ids: return "replayed assertion"
    seen_ids.add(a.get("ID"))
    return "OK " + a.findtext("saml:Subject/saml:NameID", namespaces=NS)
```

Result (four calls: valid, replay, outside the window, the wrong recipient):

```text
OK ada@example.com
replayed assertion
outside validity window
wrong audience
```

> In real code the IdP's signature is verified **before** parsing and using the content, by a proven library; the model shows the other checks.

## SCIM — the account lifecycle

SCIM 2.0 (RFC 7643, 7644): the IdP creates, updates and disables users in the application. The resources are `User` and `Group` at the paths `/Users` and `/Groups`, the media type is `application/scim+json`. Changes go through PATCH with the operations `add`, `remove`, `replace`.

```python
import json
user = {"schemas": ["urn:ietf:params:scim:schemas:core:2.0:User"], "id": "u1", "userName": "ada", "active": True,
        "emails": [{"value": "ada@example.com", "primary": True}]}
def patch(res, ops):
    for op in ops:
        o = op["op"].lower()
        if o == "replace": res[op["path"]] = op["value"]
        elif o == "remove": res.pop(op["path"], None)
        elif o == "add": res[op["path"]] = op["value"]
        else: raise ValueError("bad op")
    return res
```

Disabling a user:

```text
deprovision -> False
```

That is, `active` became `False`: the application stops admitting the user. Without such a channel disabling in the IdP does not reach applications.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [OpenID Connect](../07-openid-connect/basics.en.md).

## Sources

- [RFC 7644: SCIM Protocol](https://www.rfc-editor.org/rfc/rfc7644)
- [RFC 7643: SCIM Core Schema](https://www.rfc-editor.org/rfc/rfc7643)
- [SAML 2.0 (OASIS specifications)](https://docs.oasis-open.org/security/saml/v2.0/)
- [OWASP: SAML Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SAML_Security_Cheat_Sheet.html)
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
