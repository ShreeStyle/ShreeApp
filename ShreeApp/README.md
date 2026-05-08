# ShreeApp

ShreeApp is a super simple ASP.NET Core MVC app with a small Bootstrap UI and three JSON endpoints.

## Features

- Home page with `Hi Shree 👋`
- `GET /api/message`
- `GET /api/time`
- `GET /api/health`
- Bootstrap styling
- Minimal MVC backend
- Beginner-friendly structure

## Project Structure

```text
ShreeApp/
├── Controllers/
├── Models/
├── Views/
├── wwwroot/
├── Program.cs
├── appsettings.json
└── README.md
```

## Prerequisites

- .NET 9 SDK
- Optional for deployment: NGINX on Linux

## Run Locally

```bash
cd ShreeApp
dotnet restore
dotnet run
```

Open:

- `https://localhost:7107`
- `http://localhost:5107`

## Publish for Linux VM

```bash
dotnet publish -c Release -o ./publish
```

Copy the contents of `publish/` to your Linux VM, for example:

```bash
scp -r ./publish/* user@your-vm:/var/www/shreeapp/
```

## Run on a Linux VM

Install the ASP.NET Core runtime, then run:

```bash
cd /var/www/shreeapp
dotnet ShreeApp.dll
```

For production, use the provided `deploy/shreeapp.service` and `deploy/nginx.conf`.

## systemd Service

Example service file:

```ini
[Unit]
Description=ShreeApp ASP.NET Core MVC application
After=network.target

[Service]
WorkingDirectory=/var/www/shreeapp
ExecStart=/usr/bin/dotnet /var/www/shreeapp/ShreeApp.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=shreeapp
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://127.0.0.1:5000

[Install]
WantedBy=multi-user.target
```

Enable it with:

```bash
sudo cp deploy/shreeapp.service /etc/systemd/system/shreeapp.service
sudo systemctl daemon-reload
sudo systemctl enable shreeapp
sudo systemctl start shreeapp
sudo systemctl status shreeapp
```

## NGINX Reverse Proxy

Example NGINX config:

```nginx
server {
    listen 80;
    server_name _;

    location / {
        proxy_pass http://127.0.0.1:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

Enable it with:

```bash
sudo cp deploy/nginx.conf /etc/nginx/sites-available/shreeapp
sudo ln -s /etc/nginx/sites-available/shreeapp /etc/nginx/sites-enabled/shreeapp
sudo nginx -t
sudo systemctl reload nginx
```

## Azure VM Deployment Notes

1. Create an Azure VM with Ubuntu or another Linux distribution.
2. Install the .NET 8 runtime and NGINX.
3. Copy the published app into `/var/www/shreeapp`.
4. Install and start the `shreeapp` systemd service.
5. Point NGINX to `http://127.0.0.1:5000`.
6. Open port 80 in the Azure VM network security group.

## API Examples

```bash
curl http://localhost:5107/api/message
curl http://localhost:5107/api/time
curl http://localhost:5107/api/health
```