"""fake.py: a fake Messages API for runs without a key (httpx.MockTransport under the real SDK)."""
import json

import anthropic

try:  # anthropic 2.17.0 is built on httpx2
    import httpx2 as httpx
except ImportError:
    import httpx

MODEL = "claude-sonnet-5-5"


def text(t, citations=None):
    block = {"type": "text", "text": t}
    if citations:
        block["citations"] = citations
    return block


def tool_use(id, name, input):
    return {"type": "tool_use", "id": id, "name": name, "input": input}


def message(content, stop_reason="end_turn", input_tokens=20, output_tokens=10, **usage):
    return {"id": "msg_fake", "type": "message", "role": "assistant", "model": MODEL,
            "content": content, "stop_reason": stop_reason, "stop_sequence": None,
            "usage": {"input_tokens": input_tokens, "output_tokens": output_tokens, **usage}}


def sse(msg):
    """Render a message as the server-sent events of a streaming response."""
    def ev(name, data):
        return f"event: {name}\ndata: {json.dumps(data)}\n\n"
    start = dict(msg, content=[], stop_reason=None)
    out = [ev("message_start", {"type": "message_start", "message": start})]
    for i, block in enumerate(msg["content"]):
        if block["type"] == "text":
            out.append(ev("content_block_start", {"type": "content_block_start", "index": i,
                                                  "content_block": {"type": "text", "text": ""}}))
            words = block["text"].split(" ")
            for n, w in enumerate(words):
                piece = w if n == 0 else " " + w
                out.append(ev("content_block_delta", {"type": "content_block_delta", "index": i,
                                                      "delta": {"type": "text_delta", "text": piece}}))
        else:
            out.append(ev("content_block_start", {"type": "content_block_start", "index": i,
                                                  "content_block": dict(block, input={})}))
            out.append(ev("content_block_delta", {"type": "content_block_delta", "index": i,
                                                  "delta": {"type": "input_json_delta",
                                                            "partial_json": json.dumps(block["input"])}}))
        out.append(ev("content_block_stop", {"type": "content_block_stop", "index": i}))
    out.append(ev("message_delta", {"type": "message_delta",
                                    "delta": {"stop_reason": msg["stop_reason"], "stop_sequence": None},
                                    "usage": {"output_tokens": msg["usage"]["output_tokens"]}}))
    out.append(ev("message_stop", {"type": "message_stop"}))
    return "".join(out)


class FakeAPI:
    """Replies are dicts (or callables taking the request body); every request body is recorded."""

    def __init__(self, *replies):
        self.replies = list(replies)
        self.requests = []

    def _handler(self, request):
        body = json.loads(request.content)
        self.requests.append(body)
        if not self.replies:
            return httpx.Response(500, json={"type": "error", "error": {"type": "api_error", "message": "no reply"}})
        reply = self.replies.pop(0)
        if callable(reply):
            reply = reply(body)
        if isinstance(reply, httpx.Response):
            return reply
        if body.get("stream"):
            return httpx.Response(200, headers={"content-type": "text/event-stream"}, content=sse(reply).encode())
        return httpx.Response(200, json=reply)

    def client(self, **kw):
        return anthropic.Anthropic(api_key="test-key", max_retries=0,
                                   http_client=httpx.Client(transport=httpx.MockTransport(self._handler)), **kw)

    def async_client(self, **kw):
        return anthropic.AsyncAnthropic(api_key="test-key", max_retries=0,
                                        http_client=httpx.AsyncClient(transport=httpx.MockTransport(self._handler)), **kw)
