"""Example: a tiny HTTP backend for the nginx examples.

Module: linux/tools/nginx (all levels)
Run:    python3 examples/backend.py 9001

Answers every GET with the port, path and headers it received, so the examples can
see what nginx forwarded. `/slow` waits 3 seconds. The Cache-Control header makes
the response cacheable by nginx.
"""
import http.server
import json
import sys
import time


class Handler(http.server.BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        if self.path == "/slow":
            time.sleep(3)
        body = json.dumps({"port": self.server.server_port, "path": self.path,
                           "host": self.headers.get("Host"),
                           "connection": self.headers.get("Connection")}) + "\n"
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Cache-Control", "max-age=60")
        self.end_headers()
        self.wfile.write(body.encode())

    def log_message(self, *args):
        pass


http.server.ThreadingHTTPServer(("127.0.0.1", int(sys.argv[1])), Handler).serve_forever()
