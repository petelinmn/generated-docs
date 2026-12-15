---
title: "Glossary: Identity and access management"
lang: en
track: identity
kind: track
doc: glossary
slug: identity
tags: [identity, authentication, authorization, glossary]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# Glossary: Identity and access management

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Authentication

<!-- match: authentication, authn, sign-in, login -->

The process of proving who a subject is: a password, a code, a key. The answer to "who are you?". [More](modules/01-authn-vs-authz/basics.en.md)

## Authorization

<!-- match: authorization, authz -->

Deciding what an already identified subject may do with a resource. The answer to "what are you allowed to do?". [More](modules/01-authn-vs-authz/basics.en.md)

## MFA

<!-- match: MFA, 2FA, multi-factor, two-factor -->

Authentication with factors of different kinds (something you know, have, are), so that stealing one is not enough. [More](modules/02-passwords-and-mfa/basics.en.md)

## TOTP

<!-- match: TOTP, HOTP -->

A one-time code computed from a shared secret and the current time (RFC 6238); HOTP uses a counter instead (RFC 4226). [More](modules/02-passwords-and-mfa/basics.en.md)

## Passkey

<!-- match: passkey, passkeys, WebAuthn -->

A phishing-resistant credential based on a public-key pair held on the user's device (WebAuthn). [More](modules/02-passwords-and-mfa/basics.en.md)

## Session

<!-- match: session, sessions -->

A server-side record of a signed-in user, referred to by an opaque identifier kept in a cookie. [More](modules/03-sessions-and-cookies/basics.en.md)

## Session fixation

<!-- match: session fixation, fixation -->

An attack where the victim signs in using an identifier chosen by the attacker. Defence: a new identifier after sign-in. [More](modules/03-sessions-and-cookies/basics.en.md)

## HttpOnly

<!-- match: `HttpOnly` -->

A cookie attribute that hides the cookie from scripts (`document.cookie`). [More](modules/03-sessions-and-cookies/basics.en.md)

## SameSite

<!-- match: `SameSite` -->

A cookie attribute (Strict, Lax, None) that controls whether the cookie is sent in cross-site requests. [More](modules/03-sessions-and-cookies/basics.en.md)
