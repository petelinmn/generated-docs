---
title: "Practicum: security"
lang: en
track: kafka
kind: module
doc: practice
slug: 11-security
part: 2
tags: [kafka, security, tls, sasl, acl, authorization, quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0); OpenSSL 3.2"
status: draft
updated: 2026-12-28
---

# Practicum: security

🌐 [Русский](practice.ru.md) · **English**

A broker with TLS and SASL, your own certificate authority, rejection without credentials and ACL permissions. The certificates and passwords are for practice only. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: certificates

```bash
export MSYS_NO_PATHCONV=1
mkdir -p kafka-sec && cd kafka-sec
openssl req -x509 -newkey rsa:2048 -nodes -keyout ca.key -out ca.pem -days 2 -subj "/CN=TestCA" -addext "basicConstraints=critical,CA:TRUE" -addext "keyUsage=critical,keyCertSign,cRLSign" 2>/dev/null
openssl req -newkey rsa:2048 -nodes -keyout server.key -out server.csr -subj "/CN=localhost" 2>/dev/null
printf "subjectAltName=DNS:localhost,IP:127.0.0.1\nkeyUsage=critical,digitalSignature,keyEncipherment\nextendedKeyUsage=serverAuth\n" > ext.cnf
openssl x509 -req -in server.csr -CA ca.pem -CAkey ca.key -CAcreateserial -out server.pem -days 2 -extfile ext.cnf 2>/dev/null
openssl pkcs12 -export -in server.pem -inkey server.key -certfile ca.pem -out server.p12 -name server -passout pass:changeit
ls *.pem *.p12
```

```text
ca.pem
server.p12
server.pem
```

## Part 1. Broker and client settings

```bash
cat > server.properties <<'EOF'
process.roles=broker,controller
node.id=1
controller.quorum.voters=1@localhost:9093
listeners=SECURE://:9094,CONTROLLER://:9093
advertised.listeners=SECURE://localhost:9094
listener.security.protocol.map=SECURE:SASL_SSL,CONTROLLER:PLAINTEXT
inter.broker.listener.name=SECURE
controller.listener.names=CONTROLLER
sasl.enabled.mechanisms=PLAIN
sasl.mechanism.inter.broker.protocol=PLAIN
listener.name.secure.plain.sasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="admin" password="admin-secret" user_admin="admin-secret" user_alice="alice-secret";
ssl.keystore.type=PKCS12
ssl.keystore.location=/etc/kafka/secrets/server.p12
ssl.keystore.password=changeit
ssl.key.password=changeit
ssl.truststore.type=PEM
ssl.truststore.location=/etc/kafka/secrets/ca.pem
authorizer.class.name=org.apache.kafka.metadata.authorizer.StandardAuthorizer
super.users=User:admin;User:ANONYMOUS
allow.everyone.if.no.acl.found=false
log.dirs=/tmp/kraft-secure-logs
offsets.topic.replication.factor=1
transaction.state.log.replication.factor=1
transaction.state.log.min.isr=1
group.initial.rebalance.delay.ms=0
EOF
for u in admin alice; do printf 'security.protocol=SASL_SSL\nsasl.mechanism=PLAIN\nsasl.jaas.config=org.apache.kafka.common.security.plain.PlainLoginModule required username="%s" password="%s-secret";\nssl.truststore.type=PEM\nssl.truststore.location=/etc/kafka/secrets/ca.pem\n' $u $u > $u.properties; done
sed 's/alice-secret/wrong/' alice.properties > wrong.properties
```

## Part 2. Starting the broker

```bash
docker create --name kafka-practice -e CLUSTER_ID=5L6g3nShT-eMCtK--X86sw apache/kafka:4.3.1 > /dev/null
for f in server.p12 ca.pem admin.properties alice.properties wrong.properties; do docker cp $f kafka-practice:/tmp/$f; done
docker cp server.properties kafka-practice:/tmp/server.properties
docker commit kafka-practice learn/kafka-secure:1 > /dev/null && docker rm -v kafka-practice > /dev/null
docker run -d --name kafka-practice -u root learn/kafka-secure:1 sh -c 'mkdir -p /etc/kafka/secrets && cp /tmp/*.pem /tmp/*.p12 /tmp/*.properties /etc/kafka/secrets/ && /opt/kafka/bin/kafka-storage.sh format -t 5L6g3nShT-eMCtK--X86sw -c /tmp/server.properties > /dev/null && exec /opt/kafka/bin/kafka-server-start.sh /tmp/server.properties' > /dev/null
k() { docker exec -i kafka-practice /opt/kafka/bin/"$@"; }
B='--bootstrap-server localhost:9094'
ADMIN='--command-config /etc/kafka/secrets/admin.properties'
ALICE='--command-config /etc/kafka/secrets/alice.properties'
until k kafka-topics.sh $B $ADMIN --list > /dev/null 2>&1; do sleep 2; done; echo "broker is ready"
```

```text
broker is ready
```

## Part 3. Who can connect

```bash
k kafka-topics.sh $B $ADMIN --create --topic orders --partitions 1
k kafka-topics.sh $B --command-config /etc/kafka/secrets/wrong.properties --list 2>&1 | grep -o 'Authentication failed[^\n]*' | head -1
timeout 40 docker exec kafka-practice /opt/kafka/bin/kafka-topics.sh $B --list > /dev/null 2>&1; echo "without settings: exit=$?"
```

```text
Created topic orders.
Authentication failed: I
without settings: exit=1
```

## Part 4. ACL permissions

```bash
k kafka-topics.sh $B $ALICE --list                    # no rights: the list is empty
echo x | k kafka-console-producer.sh $B --topic orders --command-config /etc/kafka/secrets/alice.properties 2>&1 | grep -oE 'TOPIC_AUTHORIZATION_FAILED|TopicAuthorizationException' | head -1
k kafka-acls.sh $B $ADMIN --add --allow-principal User:alice --operation Write --operation Describe --topic orders | head -3
echo from-alice | k kafka-console-producer.sh $B --topic orders --command-config /etc/kafka/secrets/alice.properties; echo "exit=$?"
k kafka-console-consumer.sh $B --topic orders --from-beginning --max-messages 1 --timeout-ms 15000 --command-config /etc/kafka/secrets/alice.properties 2>&1 | grep -oE 'GroupAuthorizationException|TopicAuthorizationException' | head -1
k kafka-acls.sh $B $ADMIN --add --allow-principal User:alice --operation Read --topic orders --group '*' > /dev/null
k kafka-console-consumer.sh $B --topic orders --from-beginning --max-messages 1 --timeout-ms 15000 --command-config /etc/kafka/secrets/alice.properties 2>/dev/null
k kafka-acls.sh $B $ADMIN --list --topic orders
```

```text
TOPIC_AUTHORIZATION_FAILED
Adding ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
 	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
exit=0
GroupAuthorizationException
from-alice
Current ACLs for resource `ResourcePattern(resourceType=TOPIC, name=orders, patternType=LITERAL)`:
	(principal=User:alice, host=*, operation=DESCRIBE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=WRITE, permissionType=ALLOW)
	(principal=User:alice, host=*, operation=READ, permissionType=ALLOW)
```

## Cleaning up

```bash
docker rm -f -v kafka-practice
docker rmi learn/kafka-secure:1 | head -1
cd .. && rm -rf kafka-sec
```

```text
kafka-practice
Untagged: learn/kafka-secure:1
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
