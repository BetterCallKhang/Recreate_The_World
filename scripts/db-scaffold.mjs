// Scaffold DbContext + entity tu database dev (DB-first).
// Chay: npm run db:scaffold
// Yeu cau: Docker database dang chay, da chay migration, .env.local/.env co POSTGRES_PASSWORD.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

const PROJECT_DIR = path.join(REPO_ROOT, "src/RecreateTheWorld.Api");
const ENTITIES_DIR = path.join(PROJECT_DIR, "Core/Domain/Entities");
const DB_CONTEXT_FILE = path.join(PROJECT_DIR, "Core/Persistence/AppDbContext.cs");

function readDotEnv() {
    const envFiles = [".env.local", ".env"];
    const file = envFiles
        .map((name) => path.join(REPO_ROOT, name))
        .find((candidate) => fs.existsSync(candidate));

    if (!file) {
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

// dotnet ef scaffold ghi file kem UTF-8 BOM va CRLF, trong khi .editorconfig dat
// charset = utf-8 (khong BOM) va end_of_line = lf. Neu khong chuan hoa ngay sau khi
// scaffold, Git se bao file modified chi vi line ending du noi dung khong doi.
function normalizeScaffoldFile(file) {
    const original = fs.readFileSync(file);
    const hasBom =
        original.length >= 3 &&
        original[0] === 0xef &&
        original[1] === 0xbb &&
        original[2] === 0xbf;
    const text = (hasBom ? original.subarray(3) : original).toString("utf8");
    const normalized = text.replace(/\r\n?/g, "\n");
    const lineEndingsFixed = normalized !== text;

    if (hasBom || lineEndingsFixed) {
        fs.writeFileSync(file, normalized, "utf8");
    }

    return { bomStripped: hasBom, lineEndingsFixed };
}

function normalizeScaffoldEncoding() {
    const files = [];
    if (fs.existsSync(DB_CONTEXT_FILE)) {
        files.push(DB_CONTEXT_FILE);
    }
    if (fs.existsSync(ENTITIES_DIR)) {
        for (const entry of fs.readdirSync(ENTITIES_DIR, { withFileTypes: true })) {
            if (entry.isFile() && entry.name.endsWith(".cs")) {
                files.push(path.join(ENTITIES_DIR, entry.name));
            }
        }
    }

    let stripped = 0;
    let lineEndingsFixed = 0;
    for (const file of files) {
        const result = normalizeScaffoldFile(file);
        if (result.bomStripped) {
            stripped += 1;
        }
        if (result.lineEndingsFixed) {
            lineEndingsFixed += 1;
        }
    }
    return { total: files.length, stripped, lineEndingsFixed };
}

function run(command, args) {
    const result = spawnSync(command, args, {
        cwd: PROJECT_DIR,
        env: { ...dotenv, ...process.env },
        stdio: "inherit",
        shell: process.platform === "win32",
    });
    if (result.error) {
        console.error(result.error.message);
        process.exit(1);
    }
    if (result.status !== 0) {
        process.exit(result.status ?? 1);
    }
}

const dotenv = readDotEnv();
const host = process.env.POSTGRES_HOST ?? dotenv.POSTGRES_HOST ?? "localhost";
const port = process.env.POSTGRES_PORT ?? dotenv.POSTGRES_PORT ?? "5432";
const database = process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world";
const username = process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres";
const password = process.env.POSTGRES_PASSWORD ?? dotenv.POSTGRES_PASSWORD;
const sslMode = process.env.POSTGRES_SSLMODE ?? dotenv.POSTGRES_SSLMODE ?? "";

if (!password) {
    console.error("Thieu POSTGRES_PASSWORD. Tao .env.local tu .env.local.example (local) hoac .env tu .env.example (deploy), hoac export bien moi truong.");
    process.exit(1);
}

if (!fs.existsSync(path.join(PROJECT_DIR, "RecreateTheWorld.Api.csproj"))) {
    console.error(`Khong tim thay API project tai ${PROJECT_DIR}`);
    process.exit(1);
}

if (!commandExists("dotnet", ["--version"])) {
    console.error("Khong tim thay .NET SDK 8. Cai .NET SDK roi chay lai.");
    process.exit(1);
}

// Dam bao tool dotnet-ef co trong manifest duoc restore truoc khi goi.
run("dotnet", ["tool", "restore"]);

const connectionParts = [
    `Host=${host}`,
    `Port=${port}`,
    `Database=${database}`,
    `Username=${username}`,
    `Password=${password}`,
];
if (sslMode) {
    connectionParts.push(`SSL Mode=${sslMode}`);
}
const connectionString = connectionParts.join(";");

console.log(`Scaffold tu ${host}:${port}/${database} vao Core/Domain/Entities...`);

run("dotnet", [
    "ef",
    "dbcontext",
    "scaffold",
    connectionString,
    "Npgsql.EntityFrameworkCore.PostgreSQL",
    "-o",
    "Core/Domain/Entities",
    "--context-dir",
    "Core/Persistence",
    "-c",
    "AppDbContext",
    "--no-onconfiguring",
    "--force",
]);

const normalized = normalizeScaffoldEncoding();
if (normalized.stripped > 0 || normalized.lineEndingsFixed > 0) {
    console.log(
        `Da chuan hoa encoding: bo BOM o ${normalized.stripped}/${normalized.total} file, ` +
            `chuyen CRLF sang LF o ${normalized.lineEndingsFixed}/${normalized.total} file.`
    );
}

console.log("Da scaffold. Kiem tra lai entity/DbContext, cap nhat repository/service/test va build lai.");
