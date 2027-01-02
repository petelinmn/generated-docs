---
title: "Practicum: Schema validation and evolution"
lang: en
track: mongodb
kind: module
doc: practice
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Schema validation and evolution

🌐 [Русский](practice.ru.md) · **English**

Rules are added to a collection that already has bad documents: first the violators are found, then fixed, then the rules become strict.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker and a bash terminal (Git Bash on Windows) are needed. The server is a replica set of one node. The `m` function passes commands to the `mongosh` shell and removes its prompt, so only the result is seen. The same can be typed by hand: `docker exec -it mongo-practice mongosh shop`.

```bash
docker run -d --name mongo-practice mongo:8 --replSet rs0 --bind_ip_all >/dev/null
m() { docker exec -i mongo-practice mongosh --quiet shop | sed -E 's/^(([a-z0-9]+ \[[^]]*\] )?[a-z]+> |\.\.\. ?|\| )+//' | sed '/^$/d'; }
until docker exec mongo-practice mongosh --quiet --eval 'db.version()' 2>/dev/null; do sleep 1; done
docker exec mongo-practice mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]}).ok'
until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' | grep true; do sleep 1; done
```

```text
8.3.18
1
true
```

```bash
m <<'EOT'
db.users.insertMany([{ _id: 1, email: "ann@example.com", age: 30 }, { _id: 2, email: "bob@example.com", age: "41" }, { _id: 3, age: 25 }]).acknowledged
EOT
```

```text
true
```

## Part 1. Finding violators

```bash
cat > rules.js <<'EOT'
rules = { $jsonSchema: { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@", description: "must contain @" }, age: { bsonType: "int", minimum: 0, maximum: 150 } } } }
EOT
docker cp rules.js mongo-practice:/rules.js 2>/dev/null
m <<'EOT'
load("/rules.js")
db.users.find({ $nor: [rules] })
EOT
```

```text
true
[
  { _id: 2, email: 'bob@example.com', age: '41' },
  { _id: 3, age: 25 }
]
```

**Check:** the document with a string age and the one without an email were found. The collection has not changed yet.

## Part 2. Warn first

```bash
m <<'EOT'
load("/rules.js")
db.runCommand({ collMod: "users", validator: rules, validationAction: "warn" }).ok
db.users.insertOne({ _id: 4, email: "no-at", age: 20 }).acknowledged
EOT
sleep 1; docker logs mongo-practice 2>&1 | grep -c 'Document would fail validation'
```

```text
true
1
true
1
```

**Check:** the document was accepted, but the server log has a record of the violation.

## Part 3. Refuse

```bash
m <<'EOT'
db.runCommand({ collMod: "users", validationAction: "error", validationLevel: "moderate" }).ok
try { db.users.insertOne({ _id: 5, email: "x", age: 200 }) } catch (e) { e.errInfo.details.schemaRulesNotSatisfied[0].propertiesNotSatisfied.map(p => p.propertyName + ": " + p.details.map(d => d.operatorName + ", got " + d.consideredValue)) }
db.users.updateOne({ _id: 3 }, { $set: { age: 26 } }).modifiedCount
try { db.users.updateOne({ _id: 1 }, { $set: { age: "thirty" } }) } catch (e) { e.message }
EOT
```

```text
1
[ 'email: pattern, got x', 'age: maximum, got 200' ]
1
Plan executor error during update :: caused by :: Document failed validation
```

**Check:** the `moderate` level allows changing an old bad document but not spoiling a correct one. The error names the field and the broken rule.

## Part 4. Fixing the data

```bash
m <<'EOT'
load("/rules.js")
db.users.updateMany({ age: { $type: "string" } }, [{ $set: { age: { $toInt: "$age" } } }]).modifiedCount
db.users.updateMany({ email: { $not: /@/ } }, { $set: { email: "unknown@example.com" } }).modifiedCount
db.users.countDocuments({ $nor: [rules] })
db.runCommand({ collMod: "users", validationLevel: "strict" }).ok
db.users.find()
EOT
```

```text
true
1
2
0
1
[
  { _id: 1, email: 'ann@example.com', age: 30 },
  { _id: 2, email: 'bob@example.com', age: 41 },
  { _id: 3, age: 26, email: 'unknown@example.com' },
  { _id: 4, email: 'unknown@example.com', age: 20 }
]
```

**Check:** no violators are left, and the rules can be made strict.

## Part 5. The integer trap

```bash
m <<'EOT'
try { db.users.insertOne({ _id: 6, email: "a@b", age: 20.5 }) } catch (e) { e.message }
try { db.users.insertOne({ _id: 7, email: "a@b", age: Long("20") }) } catch (e) { e.message }
db.users.insertOne({ _id: 8, email: "a@b", age: 20 }).acknowledged
EOT
```

```text
Document failed validation
Document failed validation
true
```

**Check:** `bsonType: "int"` also refuses a 64-bit integer. If the driver sends `long`, allow both types: `["int", "long"]`.

## Cleaning up

```bash
docker rm -f -v mongo-practice
```

```text
mongo-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
