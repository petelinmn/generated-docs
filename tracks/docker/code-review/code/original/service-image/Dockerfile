FROM alpine:latest
ENV API_TOKEN=s3cret-token-value
WORKDIR /app
COPY . /app
RUN sh ./install.sh
EXPOSE 8080
CMD ["sh", "./app.sh"]
