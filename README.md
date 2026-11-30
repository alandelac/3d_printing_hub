# 🖨️ 3D Printing Hub

A project to **manage your 3D printing inventories** (filaments, models, stock) and **keep track of your work** through a work registry and a sales registry.

There are no external integrations yet, but connecting to different tools to boost productivity is a near-future enhancement.

---

## 🚀 Getting started

Docker with Compose is the only prerequisite for the published quickstart.

1. Clone the repository and enter its directory.
2. Create the local environment file: `Copy-Item .env.example .env`.
3. Start the published images: `docker compose up -d`.
4. Wait until both services report `healthy`, then open [http://localhost:8081](http://localhost:8081).

The app is ready to use immediately; no account or sign-in is required. It is intended for local, single-user use
and does not protect the API, so do not expose it to an untrusted network.

The `printinghub-data` volume stores the SQLite database at `/data/printinghub.db`. Compose volumes are scoped to
the Compose project name, so starting this stack from a different checkout or with a different project name can
create a separate, initially empty database; it does not delete the original volume. The local .NET scripts use
`src/3DPrintingHub.Api/printinghub.db` relative to that checkout, so each worktree also has its own local database.
The API logs the resolved database path at startup and warns when it is about to initialize a new file.

Do not run `docker compose down -v` unless you intend to permanently delete the current Compose project's database.
To reuse existing local data, explicitly configure the app to use the original database path or the original Compose
project name. Do not point a development checkout at a production database. For forks or offline machines, use
`docker compose up -d --build`; this is slower because it builds both images locally.

### Troubleshooting

- If port `8081` is already in use, change the host side of `8081:80` in `docker-compose.yml`.
- The first boot may stay `starting` while SQLite migrations run; wait for the API to become `healthy`.
- Inspect API startup problems with `docker compose logs -f webapi`.

#### Recovery and verification commands

```powershell
# 1) Rebuild stale images and restart the stack
# (use this when a local image is stale or drifts from the source tree)
docker compose down --remove-orphans
docker compose up -d --build

# 2) Only if you intentionally want to permanently discard all local data
# WARNING: this deletes the SQLite volume; make a backup first if there is any doubt
docker compose down -v
docker compose up -d --build

# 3) Verify the API is ready before checking the frontend chain
docker compose ps
docker compose logs -f webapi
curl.exe -i http://localhost:8080/health

# 4) Verify the API is available without signing in
curl.exe -i http://localhost:8081/api/clients
```

The API health endpoint returns `200 Healthy`, and the frontend health check is wired to `http://localhost/health` so nginx only reports healthy after the backend is ready.

---

## ✨ Features

- **Inventory management** for filaments, models and product stock.
- **Client** to track wich clinet is buying and dont lose track.
- **Sales registry** to track sales.
- **SQLite** persistent storage with Entity Framework Core migrations (zero-dependency, no server required).
- **REST API** built with .NET.
- **Modern Angular** frontend.
- **Dockerized** deployment with Nginx static serving and reverse proxy.
---

## 🗂️ Project Structure

The codebase follows a clean / layered architecture, split across four .NET projects plus a standalone Angular client:

```
/src
├── 3DPrintingHub.Domain            # Core domain entities
├── 3DPrintingHub.Application       # Business logic, services, DTOs & validators
├── 3DPrintingHub.Infrastructure    # Persistence, migrations & repositories
├── 3DPrintingHub.Api               # Controllers, HTTP layer, app settings
└── 3DPrintingHub.Client            # Angular frontend
```

---

## 🧑‍💻 Development scripts

Everything in `scripts/` is PowerShell and resolves the repository root from its own location, so each one works from any working directory.

| Script | What it does | Port |
|---|---|---|
| `scripts/run-all.ps1` | Starts the API (if the .NET SDK is installed) and the client, each in its own window (`-Wait` keeps the console attached). Without .NET, starts only the client; API-backed features require the API via .NET or Docker. | API `5033`, client `4200` |
| `scripts/run-program.ps1` | Starts the .NET API only. | API `5033` |
| `scripts/run-front.ps1` | Starts the Angular client only (`ng serve`). | client `4200` |
| `scripts/update-db.ps1` | Applies the EF Core migrations to the local SQLite database (`src/3DPrintingHub.Api/printinghub.db`). | — |

The local Angular scripts require Node.js and npm on `PATH`; run `npm ci` once in `src/3DPrintingHub.Client` if its dependencies are missing. If Node.js was just installed, reopen PowerShell or VS Code to refresh `PATH`.

Local configuration starts from the tracked template: `Copy-Item .env.example .env`. The published containers use different ports — frontend `8081` on the host and the API on `8080` inside the compose network — see `docker-compose.yml`.

---

## 🔄 CI/CD

The repository includes a **GitHub Actions** workflow (`.github/workflows/build-publish.yml`) that, on every push to `main`:

1. Logs into the GitHub Container Registry (`ghcr.io`).
2. Builds and pushes the **API** Docker image (`3d_printing_hub_api:latest`).
3. Builds and pushes the **Frontend** Docker image (`3d_printing_hub_frontend:latest`).

It only **publishes** the images to the registry — it does not deploy or run them on any server.

> ⚠️ Required repository secret: `GITHUB_TOKEN`.

---

## 📝 License

Creative Commons