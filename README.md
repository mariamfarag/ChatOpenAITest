# ChatOpenAITest

## Run in Docker

This project is currently an interactive console chatbot, not an HTTP API. Its Docker image runs the console application and does not expose an HTTP port.

Build the image from the repository root:

```sh
docker build -t chatopenaitest .
```

Run it with the required `AI_MODEL`, `AI_API_KEY`, and `AI_BASE_URL` environment variables. For example, if `ChatOpenAITest/.env` contains those values:

```sh
docker run --rm -it --env-file ChatOpenAITest/.env chatopenaitest
```

The `.env` file is excluded from the Docker build context; provide configuration at runtime rather than baking credentials into the image.
