import base64
import json
import urllib.parse
import urllib.request


def _api(method, path):
    request = urllib.request.Request("http://localhost:15672/api/" + path, method=method,
                                     headers={"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()})
    with urllib.request.urlopen(request) as response:
        return json.loads(response.read() or "null")


# The code below deletes queues and exchanges, so refuse to touch anything but the lab broker.
if not _api("GET", "overview")["node"].endswith("@learn-rabbit"):
    raise SystemExit("This is not the lab broker. Start it with: python labs/lab.py up rabbitmq")
for _queue in _api("GET", "queues"):
    _api("DELETE", f"queues/{urllib.parse.quote(_queue['vhost'], safe='')}/{urllib.parse.quote(_queue['name'], safe='')}")
for _exchange in _api("GET", "exchanges"):
    if _exchange["name"] and not _exchange["name"].startswith("amq."):
        _api("DELETE", f"exchanges/{urllib.parse.quote(_exchange['vhost'], safe='')}/{urllib.parse.quote(_exchange['name'], safe='')}")
