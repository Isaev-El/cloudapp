\# CloudApp



Учебное веб-приложение на ASP.NET Core 10, развёрнутое в облаке AWS.



\## Технологии

\- ASP.NET Core 10 (Web API)

\- Docker

\- PostgreSQL 16

\- Nginx (reverse proxy)

\- AWS EC2



\## Архитектура

Браузер → AWS EC2 → Nginx (порт 80) → Docker-контейнер (.NET API на 5000) → PostgreSQL



\## Эндпоинты

\- `GET /` — главная страница

\- `GET /health` — проверка работоспособности

\- `GET /db-test` — проверка подключения к БД



\## Запуск локально

```bash

dotnet run

```



\## Запуск в Docker

```bash

docker build -t cloudapp .

docker run -d -p 5000:5000 cloudapp

```

