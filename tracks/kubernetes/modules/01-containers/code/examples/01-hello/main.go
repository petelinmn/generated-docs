// Example: the tiny HTTP server every example of the module packs into an image.
//
// Module: kubernetes/01-containers (basics)
// Folder: tracks/kubernetes/modules/01-containers/code/examples
//         (Git Bash: export MSYS_NO_PATHCONV=1)
// Run:    docker build -t hello:multi 01-hello
//         docker run --rm -p 18080:8080 hello:multi     (Ctrl+C stops it)
//         curl -s localhost:18080   ->  Hello from <container id>
// No Docker: cd 01-hello && go run .   ->  localhost:8080
// Tests: bats tests (from the code/ folder)
package main

import (
	"fmt"
	"net/http"
	"os"
)

func main() {
	// Configuration comes from the environment, so one image serves many setups
	// (docker run -e GREETING=..., or env: in a Kubernetes manifest).
	greeting := os.Getenv("GREETING")
	if greeting == "" {
		greeting = "Hello"
	}
	http.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		// In a container the hostname is the container ID (in Kubernetes, the pod name):
		// it shows which replica answered.
		host, _ := os.Hostname()
		fmt.Fprintf(w, "%s from %s\n", greeting, host)
	})
	// Logs go to stdout: docker logs and kubectl logs read exactly this stream.
	fmt.Println("listening on :8080")
	http.ListenAndServe(":8080", nil)
}
