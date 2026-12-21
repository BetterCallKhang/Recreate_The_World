// Drop, tao lai database dev roi chay Flyway migrate.
// Chay: npm run db:reset
// Yeu cau: container PostgreSQL dang chay, .env co POSTGRES_USER/POSTGRES_DB.
// CANH BAO: xoa toan bo du lieu trong database dev.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

const CONTAINER_CANDIDATES = [
    "recreate-the-world-postgres-dev",
    "recreate-the-world-postgres",
];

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

function detectContainer() {
    if (process.env.POSTGRES_CONTAINER) {
        return process.env.POSTGRES_CONTAINER;
    }

    const result = spawnSync("docker", ["ps", "--format", "{{.Names}}"], {
        encoding: "utf8",
    });
    if (result.error || result.status !== 0) {
        return null;
    }

    const running = new Set(result.stdout.split(/\r?\n/).filter(Boolean));
    return CONTAINER_CANDIDATES.find((name) => running.has(name)) ?? null;
}

function runPsql(container, username, query) {
    const result = spawnSync(
        "docker",
        [
            "exec",
            container,
            "psql",
            "-v",
            "ON_ERROR_STOP=1",
            "-U",
            username,
            "-d",
            "postgres",
            "-c",
            query,
        ],
        { stdio: "inherit" }
    );

    if (result.error) {
        console.error(result.error.message);
        process.exit(1);
    }
    if (result.status !== 0) {
        process.exit(result.status ?? 1);
    }
}

const dotenv = readDotEnv();
const database = process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world";
const username = process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres";

if (!/^[A-Za-z_][A-Za-z0-9_]*$/.test(database)) {
    console.error(`Ten database khong hop le: ${database}`);
    process.exit(1);
}
if (database === "postgres") {
    console.error("Khong cho phep reset database he thong 'postgres'.");
    process.exit(1);
}

if (!commandExists("docker", ["--version"])) {
    console.error("Khong tim thay Docker. Cai Docker Engine/Desktop roi chay lai.");
    process.exit(1);
}

const container = detectContainer();
if (!container) {
    console.error(
        "Khong tim thay container PostgreSQL dang chay " +
            `(${CONTAINER_CANDIDATES.join(", ")}). ` +
            "Chay docker compose truoc hoac dat POSTGRES_CONTAINER."
    );
    process.exit(1);
}

console.log(`CANH BAO: xoa toan bo du lieu trong database '${database}' (container ${container}).`);
console.log(`Dang drop va tao lai database '${database}'...`);

runPsql(
    container,
    username,
    `DROP DATABASE IF EXISTS "${database}" WITH (FORCE);`
);
runPsql(container, username, `CREATE DATABASE "${database}";`);

const migrate = spawnSync(
    process.execPath,
    [path.join(REPO_ROOT, "scripts/db-flyway.mjs"), "migrate"],
    {
        cwd: REPO_ROOT,
        stdio: "inherit",
    }
);
if (migrate.error) {
    console.error(migrate.error.message);
    process.exit(1);
}
process.exit(migrate.status ?? 1);
