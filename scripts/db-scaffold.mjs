// db-scaffold.mjs
//
// Muc dich cua file:
// - Sinh (scaffold) code C# Entity + DbContext tu database dang chay (DB-first).
// - Dung sau khi da chay migration de cap nhat model trong code theo schema DB.
//
// Cach chay:
//   npm run db:scaffold
//
// Yeu cau truoc khi chay:
// - Docker database dang chay.
// - Da chay migration (schema da duoc tao).
// - Co POSTGRES_PASSWORD trong .env.local/.env hoac env shell.
//
// Luu y quan trong:
// - Lenh scaffold dung --force nen se ghi de file entity/DbContext duoc scaffold.
// - Sau khi chay can review diff, sua code lien quan (repository/service/test) va build lai.
//
// Exit code:
// - 0: thanh cong
// - 1: that bai (thieu env/tool/file, dotnet ef loi, ...)

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

// Thu muc project API (noi chay dotnet ef).
const PROJECT_DIR = path.join(REPO_ROOT, "src/RecreateTheWorld.Api");
// Thu muc entity se duoc scaffold vao.
const ENTITIES_DIR = path.join(PROJECT_DIR, "Core/Domain/Entities");
// File DbContext se duoc scaffold vao.
const DB_CONTEXT_FILE = path.join(PROJECT_DIR, "Core/Persistence/AppDbContext.cs");

/**
 * Doc file env dang KEY=VALUE.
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
    // Doc tung dong KEY=VALUE trong file env.
    for (const line of fs.readFileSync(file, "utf8").split(/\r?\n/)) {
        // Nhom 1: ten bien, nhom 2: gia tri.
        const match = line.match(/^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$/);
        if (!match) {
            continue; // bo qua dong trong/comment/khong hop le
        }

        let value = match[2];
        // Bo dau ngoac kep/ngoac don bao quanh neu co.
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

/**
 * Chuan hoa 1 file sau khi scaffold.
 *
 * Van de can sua:
 * - dotnet ef co the ghi file voi UTF-8 BOM.
 * - dong co the la CRLF.
 * Repo nay yeu cau UTF-8 khong BOM va LF, nen can chuan hoa de tranh diff gia.
 *
 * @param {string} file - Duong dan file can chuan hoa.
 * @returns {{bomStripped: boolean, lineEndingsFixed: boolean}}
 *          - bomStripped: true neu da bo BOM.
 *          - lineEndingsFixed: true neu da doi CRLF/CR sang LF.
 */
function normalizeScaffoldFile(file) {
    const original = fs.readFileSync(file);
    // BOM UTF-8 la 3 byte dau: EF BB BF.
    const hasBom =
        original.length >= 3 &&
        original[0] === 0xef &&
        original[1] === 0xbb &&
        original[2] === 0xbf;

    // Neu co BOM thi cat bo 3 byte dau truoc khi decode text.
    const text = (hasBom ? original.subarray(3) : original).toString("utf8");
    // Doi CRLF/CR -> LF.
    const normalized = text.replace(/\r\n?/g, "\n");
    const lineEndingsFixed = normalized !== text;

    // Chi ghi lai file khi thuc su co thay doi.
    if (hasBom || lineEndingsFixed) {
        fs.writeFileSync(file, normalized, "utf8");
    }

    return { bomStripped: hasBom, lineEndingsFixed };
}

/**
 * Chuan hoa tat ca file scaffold sinh ra (DbContext + Entities).
 *
 * @returns {{total: number, stripped: number, lineEndingsFixed: number}}
 *          - total: tong so file da xu ly.
 *          - stripped: so file da bo BOM.
 *          - lineEndingsFixed: so file da sua line ending.
 */
function normalizeScaffoldEncoding() {
    const files = [];

    // Them DbContext neu ton tai.
    if (fs.existsSync(DB_CONTEXT_FILE)) {
        files.push(DB_CONTEXT_FILE);
    }

    // Them tat ca file .cs trong thu muc Entities (neu co).
    if (fs.existsSync(ENTITIES_DIR)) {
        for (const entry of fs.readdirSync(ENTITIES_DIR, { withFileTypes: true })) {
            if (entry.isFile() && entry.name.endsWith(".cs")) {
                files.push(path.join(ENTITIES_DIR, entry.name));
            }
        }
    }

    let stripped = 0;
    let lineEndingsFixed = 0;

    // Duyet tung file va chuan hoa.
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

/**
 * Chay mot lenh dotnet va dung script neu lenh that bai.
 *
 * @param {string} command - Lenh can chay (vd: "dotnet").
 * @param {string[]} args - Mang tham so cho lenh.
 * @returns {void} Khong tra ve. Neu loi se in loi va exit process.
 */
function run(command, args) {
    const result = spawnSync(command, args, {
        cwd: PROJECT_DIR,
        // Truyen bien moi truong (dotenv + process.env) de dotnet/ef co du context can thiet.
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

// -------------------------
// Bat dau luong chinh
// -------------------------

// Doc env file de lay thong tin ket noi DB.
const dotenv = readDotEnv();
const host = process.env.POSTGRES_HOST ?? dotenv.POSTGRES_HOST ?? "localhost";
const port = process.env.POSTGRES_PORT ?? dotenv.POSTGRES_PORT ?? "5432";
const database = process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world";
const username = process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres";
const password = process.env.POSTGRES_PASSWORD ?? dotenv.POSTGRES_PASSWORD;
const sslMode = process.env.POSTGRES_SSLMODE ?? dotenv.POSTGRES_SSLMODE ?? "";

// Khong co password thi khong the ket noi DB.
if (!password) {
    console.error("Thieu POSTGRES_PASSWORD. Tao .env.local tu .env.local.example (local) hoac .env tu .env.example (deploy), hoac export bien moi truong.");
    process.exit(1);
}

// Dam bao dang dung dung project API.
if (!fs.existsSync(path.join(PROJECT_DIR, "RecreateTheWorld.Api.csproj"))) {
    console.error(`Khong tim thay API project tai ${PROJECT_DIR}`);
    process.exit(1);
}

// Can dotnet SDK de chay ef scaffold.
if (!commandExists("dotnet", ["--version"])) {
    console.error("Khong tim thay .NET SDK 8. Cai .NET SDK roi chay lai.");
    process.exit(1);
}

// Dam bao tool dotnet-ef co trong manifest duoc restore truoc khi goi.
run("dotnet", ["tool", "restore"]);

// Ghép connection string tu cac field rieng.
const connectionParts = [
    `Host=${host}`,
    `Port=${port}`,
    `Database=${database}`,
    `Username=${username}`,
    `Password=${password}`,
];
if (sslMode) {
    // Chi them SSL Mode khi co cau hinh (local thuong disable, Neon can require).
    connectionParts.push(`SSL Mode=${sslMode}`);
}
const connectionString = connectionParts.join(";");

console.log(`Scaffold tu ${host}:${port}/${database} vao Core/Domain/Entities...`);

// Chay dotnet ef dbcontext scaffold:
// - doc schema DB
// - sinh entity vao Core/Domain/Entities
// - sinh DbContext vao Core/Persistence/AppDbContext.cs
// - --force: ghi de file cu (can review diff sau do)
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

// Chuan hoa encoding/line ending cua file scaffold de khop quy uoc repo.
const normalized = normalizeScaffoldEncoding();
if (normalized.stripped > 0 || normalized.lineEndingsFixed > 0) {
    console.log(
        `Da chuan hoa encoding: bo BOM o ${normalized.stripped}/${normalized.total} file, ` +
            `chuyen CRLF sang LF o ${normalized.lineEndingsFixed}/${normalized.total} file.`
    );
}

console.log("Da scaffold. Kiem tra lai entity/DbContext, cap nhat repository/service/test va build lai.");
