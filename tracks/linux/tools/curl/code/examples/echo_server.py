"""Example: the echo server used by the curl examples.

Module: linux/tools/curl (all levels)
Run:    python3 examples/echo_server.py 8000

Every path answers with the request it received (method, path, body, headers), and a few
paths misbehave on purpose: /missing (404), /old, /moved303, /moved307 (redirects),
/flaky (503, 503, 200 in turn), /slow (3 s), /login (sets a cookie).
"""
import http.server
import json
import sys
import time

hits = {}


class Handler(http.server.BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body, headers=()):
        data = body.encode()
        self.send_response(status)
        for k, v in headers:
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        if self.command != "HEAD":
            self.wfile.write(data)

    def handle_any(self):
        length = int(self.headers.get("Content-Length") or 0)
        body = self.rfile.read(length).decode(errors="replace")
        path = self.path
        if path == "/missing":
            return self.reply(404, '{"error":"not found"}\n')
        if path == "/old":
            return self.reply(302, "", [("Location", "/new")])
        if path == "/moved303":
            return self.reply(303, "", [("Location", "/new")])
        if path == "/moved307":
            return self.reply(307, "", [("Location", "/new")])
        if path == "/flaky":
            hits["flaky"] = hits.get("flaky", 0) + 1
            if hits["flaky"] % 3:
                return self.reply(503, "busy\n")
            return self.reply(200, "ok\n")
        if path == "/slow":
            time.sleep(3)
        if path == "/login":
            return self.reply(200, "in\n", [("Set-Cookie", "sid=abc123; Path=/; HttpOnly")])
        info = {"method": self.command, "path": path,
                "type": self.headers.get("Content-Type"),
                "auth": self.headers.get("Authorization"),
                "cookie": self.headers.get("Cookie"),
                "body": body}
        self.reply(200, json.dumps({k: v for k, v in info.items() if v}) + "\n")

    do_GET = do_POST = do_PUT = do_DELETE = do_HEAD = handle_any

    def log_message(self, *args):
        pass


http.server.ThreadingHTTPServer(("127.0.0.1", int(sys.argv[1]) if len(sys.argv) > 1 else 8000), Handler).serve_forever()
