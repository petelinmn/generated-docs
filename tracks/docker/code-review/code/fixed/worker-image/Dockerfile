FROM alpine:3.22
COPY --chmod=755 <<'EOF' /worker.sh
#!/bin/sh
trap 'echo "worker stopped"; exit 0' TERM INT
echo "worker started"
while true; do
  echo "heartbeat $(date +%s)"
  touch /tmp/alive
  sleep 1 &
  wait $!
done
EOF
HEALTHCHECK --interval=2s --timeout=2s --start-period=3s CMD find /tmp/alive -mmin -1 | grep -q .
ENTRYPOINT ["/worker.sh"]
