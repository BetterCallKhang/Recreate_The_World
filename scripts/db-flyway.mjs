// Chạy Flyway qua Docker cho database dev (DB-first).
// Dùng: node scripts/db-flyway.mjs [info|migrate|validate|repair]
// Mặc định: migrate.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

const FLYWAY_IMAGE = "redgate/flyway:13.13.0";
const PROJECT_DIR = path.join(
    REPO_ROOT,
    "src/RecreateTheWorld.Api/Core/Persistence/Database"
);
const ALLOWED_COMMANDS = new Set(["info", "migrate", "validate", "repair"]);

function readDotEnv() {
    const file = path.join(REPO_ROOT, ".env");
    if (!fs.existsSync(file)) {
        return {};
    }

    const values = {};
    for (const line of fs.readFileSync(file, "utf8").split(/\r?\n/)) {
        const match = line.match(/^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$/);
        if (!match) {
            continue;
        }

        let value = match[2];
        if (
            (value.startsWith('"') && value.endsWith('"')) ||
            (value.startsWith("'") && value.endsWith("'"))
        ) {
            value = value.slice(1, -1);
        }
        values[match[1]] = value;
    }
    return values;
}

const command = (process.argv[2] ?? "migrate").trim();
if (!ALLOWED_COMMANDS.has(command)) {
    console.error(`Lenh khong hop le: ${command}`);
    console.error(`Lenh hop le: ${[...ALLOWED_COMMANDS].join(", ")}`);
    process.exit(1);
}

if (!commandExists("docker", ["--version"])) {
    console.error("Khong tim thay Docker. Cai Docker Engine/Desktop roi chay lai.");
    process.exit(1);
}

if (!fs.existsSync(path.join(PROJECT_DIR, "flyway.toml"))) {
    console.error(`Khong tim thay Flyway project tai ${PROJECT_DIR}`);
    process.exit(1);
}

const dotenv = readDotEnv();
const env = {
    ...dotenv,
    ...process.env,
    POSTGRES_PORT: process.env.POSTGRES_PORT ?? dotenv.POSTGRES_PORT ?? "5432",
    POSTGRES_DB: process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world",
    POSTGRES_USER: process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres",
};

if (!env.POSTGRES_PASSWORD) {
    console.error("Thieu POSTGRES_PASSWORD. Tao .env tu .env.example hoac export bien moi truong.");
    process.exit(1);
}

const useHostNetwork = process.platform === "linux";
const dockerArgs = [
    "run",
    "--rm",
    "-v",
    `${PROJECT_DIR}:/flyway/project:ro`,
    "-e",
    "POSTGRES_PORT",
    "-e",
    "POSTGRES_DB",
    "-e",
    "POSTGRES_USER",
    "-e",
    "POSTGRES_PASSWORD",
];

if (useHostNetwork) {
    dockerArgs.push("--network", "host");
}

dockerArgs.push(
    FLYWAY_IMAGE,
    "-workingDirectory=project",
    `-environment=${useHostNetwork ? "local" : "docker"}`,
    command
);

const result = spawnSync("docker", dockerArgs, {
    cwd: REPO_ROOT,
    env,
    stdio: "inherit",
});

process.exit(result.status ?? 1);
