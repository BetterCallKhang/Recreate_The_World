// Chạy Flyway qua Docker cho database (DB-first, migration nam trong database/migrations).
// Dùng: node scripts/db-flyway.mjs [info|migrate|validate|repair]
// Mặc định: migrate.
// Script doc bien ket noi tu .env.local (uu tien) hoac .env, nhung bien moi truong that
// trong shell se override de ho tro CI/deploy.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

const FLYWAY_IMAGE = "redgate/flyway:13.13.0";
const PROJECT_DIR = path.join(REPO_ROOT, "database");
const ALLOWED_COMMANDS = new Set(["info", "migrate", "validate", "repair"]);

/**
 * Doc file env dang KEY=VALUE (khong can thu vien dotenv).
 *
 * @returns {Record<string, string>} Object map ten bien -> gia tri.
 *          Tra ve {} neu khong tim thay file env.
 */
function readDotEnv() {
    const envFiles = [".env.local", ".env"];
    const file = envFiles
        .map((name) => path.join(REPO_ROOT, name))
        .find((candidate) => fs.existsSync(candidate));

    if (!file) {
        return {};
    }

    const values = {};
    // Doc tung dong trong file .env.
    // Moi dong dung dang KEY=VALUE. Dong trong/comment/khong dung mau se bo qua.
    for (const line of fs.readFileSync(file, "utf8").split(/\r?\n/)) {
        // Regex nay bat 2 phan:
        // - nhom 1: ten bien (chu/so/_, khong bat dau bang so)
        // - nhom 2: gia tri phia sau dau =
        const match = line.match(/^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$/);
        if (!match) {
            continue; // dong nay khong phai KEY=VALUE hop le -> bo qua
        }

        let value = match[2];
        // Neu gia tri co boc bang "..." hoac '...' thi bo dau ngoac de lay noi dung that.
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

// Lay lenh Flyway tu tham so dong lenh. Neu khong truyen thi mac dinh la "migrate".
const command = (process.argv[2] ?? "migrate").trim();
if (!ALLOWED_COMMANDS.has(command)) {
    // Chan lenh la de tranh truyen nham lenh nguy hiem/khong ho tro.
    console.error(`Lenh khong hop le: ${command}`);
    console.error(`Lenh hop le: ${[...ALLOWED_COMMANDS].join(", ")}`);
    process.exit(1); // 1 = dung script vi input khong hop le
}

if (!commandExists("docker", ["--version"])) {
    console.error("Khong tim thay Docker. Cai Docker Engine/Desktop roi chay lai.");
    process.exit(1); // 1 = thieu cong cu bat buoc
}

if (!fs.existsSync(path.join(PROJECT_DIR, "flyway.toml"))) {
    console.error(`Khong tim thay Flyway project tai ${PROJECT_DIR}`);
    process.exit(1); // 1 = thieu file cau hinh can thiet
}

// Merge thu tu: gia tri mac dinh < file env < bien moi truong shell.
// Tren Linux dung host network de container Flyway toi duoc localhost cua may host.
// Tren macOS/Windows Docker Desktop dung host.docker.internal.
const dotenv = readDotEnv();
const useHostNetwork = process.platform === "linux";
const defaultHost = useHostNetwork ? "127.0.0.1" : "host.docker.internal";
const env = {
    ...dotenv,
    ...process.env,
    POSTGRES_HOST: process.env.POSTGRES_HOST ?? dotenv.POSTGRES_HOST ?? defaultHost,
    POSTGRES_PORT: process.env.POSTGRES_PORT ?? dotenv.POSTGRES_PORT ?? "5432",
    POSTGRES_DB: process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world",
    POSTGRES_USER: process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres",
    POSTGRES_SSLMODE: process.env.POSTGRES_SSLMODE ?? dotenv.POSTGRES_SSLMODE ?? "disable",
};

if (!env.POSTGRES_PASSWORD) {
    console.error("Thieu POSTGRES_PASSWORD. Tao .env.local tu .env.local.example (local) hoac .env tu .env.example (deploy), hoac export bien moi truong.");
    process.exit(1);
}

// Mount thu muc database/ (flyway.toml + migrations) vao container Flyway o che do read-only.
const dockerArgs = [
    "run",
    "--rm",
    "-v",
    `${PROJECT_DIR}:/flyway/project:ro`,
    "-e",
    "POSTGRES_HOST",
    "-e",
    "POSTGRES_PORT",
    "-e",
    "POSTGRES_DB",
    "-e",
    "POSTGRES_USER",
    "-e",
    "POSTGRES_PASSWORD",
    "-e",
    "POSTGRES_SSLMODE",
];

if (useHostNetwork) {
    dockerArgs.push("--network", "host");
}

dockerArgs.push(FLYWAY_IMAGE, "-workingDirectory=project", "-environment=default", command);

// Chay Docker Flyway va "noi tiep" exit code cua lenh ben trong.
// Neu Flyway thanh cong -> exit 0. Neu loi -> exit code khac 0.
const result = spawnSync("docker", dockerArgs, {
    cwd: REPO_ROOT,
    env,
    stdio: "inherit",
});

process.exit(result.status ?? 1); // neu khong lay duoc status thi coi nhu that bai (1)
