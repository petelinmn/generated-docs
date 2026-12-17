FROM alpine:3.22
WORKDIR /app
COPY deps.txt install.sh ./
RUN sh ./install.sh
COPY app.sh ./
RUN adduser -D -u 10001 app
USER app
EXPOSE 8080
CMD ["sh", "./app.sh"]
