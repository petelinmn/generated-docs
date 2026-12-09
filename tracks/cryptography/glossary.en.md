---
title: "Glossary: Cryptography"
lang: en
track: cryptography
kind: track
doc: glossary
slug: cryptography
tags: [cryptography, glossary]
versions: "Python 3.15, cryptography 51"
status: verified
updated: 2026-12-09
---

# Glossary: Cryptography

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Cipher

<!-- match: cipher, ciphers -->

An algorithm that turns plaintext into ciphertext and back using a key. [More](modules/01-crypto-basics/basics.en.md)

## Kerckhoffs's principle

<!-- match: kerckhoffs -->

A system's security should depend only on the secrecy of the key, not of the algorithm. [More](modules/01-crypto-basics/basics.en.md)

## Hash function

<!-- match: hash function, hash functions, hash -->

Turns data of any length into a short fixed-length fingerprint; it cannot be reversed. [More](modules/02-hashes-and-mac/basics.en.md)

## SHA-256

<!-- match: sha-256, sha256, sha-2, sha-3 -->

A widely used cryptographic hash function with a 256-bit output. [More](modules/02-hashes-and-mac/basics.en.md)

## Collision

<!-- match: collision, collisions -->

Two different inputs with the same hash; for a strong hash function finding them is practically impossible. [More](modules/02-hashes-and-mac/basics.en.md)

## MAC and HMAC

<!-- match: =MAC, =HMAC, message authentication code -->

A tag computed from a message and a secret key; it proves integrity and authenticity. [More](modules/02-hashes-and-mac/basics.en.md)

## Symmetric encryption

<!-- match: symmetric encryption -->

The same key for encryption and decryption. [More](modules/03-symmetric-encryption/basics.en.md)

## AES

<!-- match: =AES -->

The standard block cipher with a 128-bit block and a 128-, 192- or 256-bit key. [More](modules/03-symmetric-encryption/basics.en.md)

## Mode of operation

<!-- match: mode of operation, cbc, ctr, `ecb` -->

How to apply a block cipher to data longer than one block; security depends on the mode. [More](modules/03-symmetric-encryption/basics.en.md)

## AEAD

<!-- match: =AEAD, aes-gcm, chacha20-poly1305, gcm -->

Authenticated encryption: gives both confidentiality and tamper protection. [More](modules/03-symmetric-encryption/basics.en.md)

## Nonce и IV

<!-- match: nonce, nonces, initialization vector, =IV -->

A per-encryption value; repeating a nonce with the same key breaks security. [More](modules/03-symmetric-encryption/basics.en.md)

## Salt

<!-- match: salt, salts, salted -->

A random addition to a password before hashing; makes equal passwords hash differently. [More](modules/04-password-storage/basics.en.md)

## Password hashing

<!-- match: bcrypt, scrypt, argon2, argon2id, pbkdf2, password hashing -->

Deliberately slow, memory-hungry functions for storing passwords. [More](modules/04-password-storage/basics.en.md)

## Asymmetric encryption

<!-- match: asymmetric encryption, public key, private key, public-key cryptography -->

A key pair: the public key encrypts or verifies, the private key decrypts or signs. [More](modules/05-asymmetric-encryption/basics.en.md)

## RSA

<!-- match: =RSA, rsa-oaep -->

An asymmetric system based on the difficulty of factoring a large number. [More](modules/05-asymmetric-encryption/basics.en.md)

## Elliptic curves

<!-- match: elliptic curve, elliptic curves, ecc, ed25519, x25519 -->

Asymmetric cryptography on elliptic curves: shorter keys at the same strength. [More](modules/05-asymmetric-encryption/basics.en.md)

## Digital signature

<!-- match: digital signature, digital signatures -->

A value made with the private key that anyone can check with the public key; proves the author and integrity. [More](modules/06-digital-signatures/basics.en.md)

## ECDSA

<!-- match: =ECDSA, =EdDSA -->

Elliptic-curve signature families; EdDSA (Ed25519) is more robust against implementation mistakes. [More](modules/06-digital-signatures/basics.en.md)

## Key exchange

<!-- match: key exchange, diffie-hellman, ecdh, dhe -->

Two parties derive a shared secret over an open channel without sending it. [More](modules/07-key-exchange/basics.en.md)

## Forward secrecy

<!-- match: forward secrecy, perfect forward secrecy, pfs -->

Compromising a long-term key does not reveal previously recorded traffic. [More](modules/07-key-exchange/basics.en.md)

## Certificate

<!-- match: certificate, certificates, x.509, x509 -->

A signed document binding a public key to its owner's name. [More](modules/08-pki-and-certificates/basics.en.md)

## Certificate authority

<!-- match: certificate authority, =CA -->

An organisation that signs certificates and is trusted by clients. [More](modules/08-pki-and-certificates/basics.en.md)

## PKI

<!-- match: =PKI, public key infrastructure -->

The people, processes and software that issue, verify and revoke certificates. [More](modules/08-pki-and-certificates/basics.en.md)

## TLS

<!-- match: =TLS, =SSL, https -->

The secure channel protocol: encryption, server verification and data integrity. [More](modules/09-tls/basics.en.md)

## Handshake

<!-- match: handshake, handshakes -->

The initial exchange in which the parties agree on parameters and keys. [More](modules/09-tls/basics.en.md)

## Key management

<!-- match: key management, kms, hsm, key rotation -->

Generating, storing, rotating and revoking keys; KMS and HSM keep keys protected. [More](modules/10-key-management/basics.en.md)

## KDF

<!-- match: =KDF, hkdf, key derivation function -->

Derives one or more strong keys from a secret. [More](modules/10-key-management/basics.en.md)

## Timing attack

<!-- match: timing attack, timing attacks, constant-time -->

A secret is inferred from an operation's running time; constant-time computation protects against it. [More](modules/11-attacks-and-pitfalls/basics.en.md)

## Padding oracle

<!-- match: padding oracle -->

An attack in which a server's reply about padding validity lets an attacker decrypt data byte by byte. [More](modules/11-attacks-and-pitfalls/basics.en.md)

## Post-quantum

<!-- match: post-quantum, ml-kem, ml-dsa, kyber, dilithium -->

Algorithms resistant to attacks by quantum computers. [More](modules/12-post-quantum/basics.en.md)

## Shor's algorithm

<!-- match: shor's algorithm, shor -->

A quantum algorithm that breaks RSA and elliptic curves. [More](modules/12-post-quantum/basics.en.md)

## Zero-knowledge proof

<!-- match: zero-knowledge, zkp -->

A proof of knowing a secret without revealing it. [More](modules/13-protocols/basics.en.md)

## JWT

<!-- match: =JWT, jwt, json web token -->

A compact token with claims and a signature used for authentication. [More](modules/13-protocols/basics.en.md)

## Entropy

<!-- match: entropy, csprng -->

A measure of unpredictability; keys must come from a cryptographically secure random number generator. [More](modules/01-crypto-basics/basics.en.md)
