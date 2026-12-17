FROM alpine:3.22
COPY <<'EOF' /worker.sh
#!/bin/sh
echo "worker started"
while true; do
  date >> /data/heartbeat
  sleep 1
done
EOF
RUN chmod +x /worker.sh
CMD /worker.sh
