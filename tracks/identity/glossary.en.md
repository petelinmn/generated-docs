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

## JWT

<!-- match: JWT, JWS, JSON Web Token -->

Signed token of three Base64url parts (header, payload, signature) carrying claims. The payload is readable by anyone; the signature protects integrity. [More](modules/04-tokens-and-jwt/basics.en.md)

## JWKS

<!-- match: JWKS, JWK, kid -->

A published set of the issuer's public keys; the token header's `kid` says which one verifies the signature. [More](modules/04-tokens-and-jwt/basics.en.md)

## Refresh token

<!-- match: refresh token, refresh tokens -->

A long-lived credential exchanged for a new access token; rotated on each use with reuse detection. [More](modules/04-tokens-and-jwt/basics.en.md)

## RBAC

<!-- match: RBAC, role-based access control -->

Authorization by roles: users get roles, roles carry permissions. [More](modules/05-authorization-models/basics.en.md)

## ABAC

<!-- match: ABAC, attribute-based access control -->

Authorization by a rule over attributes of the subject, resource, action and context. [More](modules/05-authorization-models/basics.en.md)

## ReBAC

<!-- match: ReBAC, relationship-based access control, Zanzibar -->

Authorization derived from relationships in a graph (team → folder → document). [More](modules/05-authorization-models/basics.en.md)

## IDOR

<!-- match: IDOR -->

Access to another person's object by changing the identifier in a request because ownership is not checked. [More](modules/05-authorization-models/basics.en.md)

## OAuth 2.0

<!-- match: OAuth, OAuth 2.0 -->

A protocol of delegated access: an application gets a limited token from an authorization server. [More](modules/06-oauth2/basics.en.md)

## PKCE

<!-- match: PKCE, code_verifier, code_challenge -->

Binds the authorization-code exchange to the client that started the flow, so a stolen code is useless. [More](modules/06-oauth2/basics.en.md)

## redirect_uri

<!-- match: `redirect_uri` -->

The address the server returns the user to with a code; it must match the registered one exactly. [More](modules/06-oauth2/basics.en.md)

## OpenID Connect

<!-- match: OpenID Connect, OIDC, ID token -->

An identity layer over OAuth 2.0: the ID token tells the application who signed in. [More](modules/07-openid-connect/basics.en.md)

## Identity provider

<!-- match: identity provider, IdP, Keycloak, Entra ID, Auth0 -->

A service that stores accounts, authenticates users and issues tokens (Keycloak, Microsoft Entra ID, Auth0). [More](modules/08-identity-providers/basics.en.md)

## SSO

<!-- match: SSO, single sign-on, SAML -->

One sign-in at the IdP accepted by many applications (SAML or OIDC). [More](modules/09-sso-and-federation/basics.en.md)

## SCIM

<!-- match: SCIM, provisioning -->

A protocol to create, update and disable accounts in applications automatically. [More](modules/09-sso-and-federation/basics.en.md)

## mTLS

<!-- match: mTLS, mutual TLS -->

TLS where the client also presents a certificate; tokens can be bound to it (`cnf`). [More](modules/10-service-authentication/basics.en.md)

## Token exchange

<!-- match: token exchange, RFC 8693 -->

Swapping a token for another one for a different recipient or with narrower rights. [More](modules/10-service-authentication/basics.en.md)

## Workload identity

<!-- match: workload identity -->

A short-lived token issued by the platform to a service instead of a long-lived secret. [More](modules/10-service-authentication/basics.en.md)

## Mix-up

<!-- match: mix-up -->

An attack where the response of one provider is accepted as another's; defended by checking `iss`. [More](modules/13-oauth-attacks-and-defences/basics.en.md)

## Zero Trust

<!-- match: Zero Trust, PDP, PEP -->

Do not trust by network location: verify every request, give the minimum access. [More](modules/14-zero-trust-and-authz-at-scale/basics.en.md)

## JIT access

<!-- match: JIT, just-in-time, PAM -->

Privileged access granted for a limited time with a recorded reason. [More](modules/15-identity-lifecycle/basics.en.md)

## Joiner-mover-leaver

<!-- match: joiner, mover, leaver -->

The lifecycle events of an account: hire, transfer, termination; each changes rights. [More](modules/15-identity-lifecycle/basics.en.md)
