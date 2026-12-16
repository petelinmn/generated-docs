---
title: "Testing and tooling: advanced theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35, grpcurl 1.9.3, buf 1.76"
status: draft
updated: 2026-12-16
---

# Testing and tooling: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## grpcurl and reflection

A server with reflection switched on gives out its descriptions, and `grpcurl` manages without `.proto`. Here it runs from a container (the Python package `grpcio-reflection`).

`reflect_server.py`:

```python
import subprocess
from concurrent import futures

import grpc
from grpc_reflection.v1alpha import reflection

import greet_pb2
import greet_pb2_grpc


class Greeter(greet_pb2_grpc.GreeterServicer):
    def SayHello(self, request, context):
        return greet_pb2.HelloReply(message=f"Hello, {request.name}")


server = grpc.server(futures.ThreadPoolExecutor(max_workers=4))
greet_pb2_grpc.add_GreeterServicer_to_server(Greeter(), server)
reflection.enable_server_reflection(
    (greet_pb2.DESCRIPTOR.services_by_name["Greeter"].full_name, reflection.SERVICE_NAME), server)
port = server.add_insecure_port("127.0.0.1:0")
server.start()
address = f"host.docker.internal:{port}"            # the grpcurl container reaches the host this way

for args in (["list"], ["describe", "greet.v1.Greeter"]):
    subprocess.run(["docker", "run", "--rm", "fullstorydev/grpcurl:latest", "-plaintext", address, *args], check=True)
subprocess.run(["docker", "run", "--rm", "fullstorydev/grpcurl:latest", "-plaintext",
                "-d", '{"name": "grpcurl"}', address, "greet.v1.Greeter/SayHello"], check=True)
server.stop(None)
```

```text
greet.v1.Greeter
grpc.reflection.v1alpha.ServerReflection
greet.v1.Greeter is a service:
service Greeter {
  rpc SayHello ( .greet.v1.HelloRequest ) returns ( .greet.v1.HelloReply );
}
{
  "message": "Hello, grpcurl"
}
```

In ASP.NET Core the same is given by the `Grpc.AspNetCore.Server.Reflection` package and `app.MapGrpcReflectionService()`. Open reflection in production discloses the API description: switch it on deliberately.

## buf: style and compatibility

`buf.yaml`:

```yaml
version: v2
lint:
  use:
    - STANDARD
breaking:
  use:
    - FILE
```

`greet/v1/greet.proto`:

```protobuf
syntax = "proto3";

package greet.v1;

message SayHelloRequest {
  string name = 1;
}

message SayHelloResponse {
  string message = 1;
}

service GreeterService {
  rpc SayHello(SayHelloRequest) returns (SayHelloResponse);
}
```

The commands are for Git Bash (on Linux and macOS use `pwd` instead of `pwd -W`): lint first, then a breaking type change and a comparison with the previous copy.

```bash
docker run --rm -v "$(pwd -W)/buf:/w" -w /w bufbuild/buf:latest lint && echo "lint: ok"
cp -r buf before && sed -i "s/string name = 1;/int64 name = 1;/" buf/greet/v1/greet.proto
docker run --rm -v "$(pwd -W):/w" -w /w bufbuild/buf:latest breaking buf --against before || echo "exit code $?"
```

```text
lint: ok
buf/greet/v1/greet.proto:6:3:Field "1" with name "name" on message "SayHelloRequest" changed type from "string" to "int64".
exit code 100
```

A non-zero exit code stops the CI pipeline.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [grpcurl](https://github.com/fullstorydev/grpcurl)
- [gRPC: Reflection](https://grpc.io/docs/guides/reflection/)
- [Buf: lint](https://buf.build/docs/lint/overview/)
- [Buf: breaking change detection](https://buf.build/docs/breaking/overview/)
- [Test gRPC services in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/test-services)
