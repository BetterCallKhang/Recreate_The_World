// db-reset.mjs
//
// Muc dich cua file:
// - Reset database dev local ve trang thai sach roi chay lai Flyway migrate.
// - Dung khi can "lam moi" DB dev (vi du migration bi lech, du lieu test ban).
//
// Cach chay:
//   npm run db:reset
//
// Script nay lam 3 viec chinh:
// 1) Doc cau hinh DB tu bien moi truong / file env (.env.local uu tien, fallback .env).
// 2) Tim container PostgreSQL dang chay (dev hoac prod local compose).
// 3) Drop + create lai database, sau do goi script db-flyway.mjs de migrate lai.
//
// CANH BAO:
// - Script se XOA TOAN BO DU LIEU trong database duoc cau hinh.
// - Khong dung cho DB production that.
//
// Exit code:
// - 0: thanh cong
// - 1: that bai (thieu Docker/container, ten DB khong hop le, lenh psql/flyway loi, ...)

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, commandExists } from "./ci-report.mjs";

// Danh sach ten container Postgres co the co trong repo nay.
// Uu tien container dev truoc.
const CONTAINER_CANDIDATES = [
    "recreate-the-world-postgres-dev",
    "recreate-the-world-postgres",
];

/**
 * Doc file env dang KEY=VALUE.
 *
 * Muc dich:
 * - Lay POSTGRES_USER/POSTGRES_DB/... khi chay local ma khong can export tay tung bien.
 *
 * Quy tac:
 * - Uu tien .env.local truoc, neu khong co thi dung .env.
 * - Bo qua dong khong dung dinh dang KEY=VALUE.
 * - Bo dau ngoac kep/ngoac don bao quanh gia tri.
 *
 * @returns {Record<string, string>} Object map ten bien -> gia tri.
 *          Tra ve {} neu khong co file env.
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
    // Doc tung dong trong file env.
    for (const line of fs.readFileSync(file, "utf8").split(/\r?\n/)) {
        // Regex bat 2 nhom:
        // - nhom 1: ten bien (chu/so/_, khong bat dau bang so)
        // - nhom 2: gia tri sau dau =
        const match = line.match(/^\s*([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*$/);
        if (!match) {
            continue; // dong trong/comment/khong hop le -> bo qua
        }

        let value = match[2];
        // Neu gia tri co dau "..." hoac '...' thi cat bo dau ngoac.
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
 * Tim ten container PostgreSQL dang chay de thuc thi psql.
 *
 * Thu tu uu tien:
 * 1) Bien moi truong POSTGRES_CONTAINER (neu nguoi dung chi dinh ro)
 * 2) Container dang chay khop danh sach CONTAINER_CANDIDATES
 *
 * @returns {string|null} Ten container neu tim thay, nguoc lai null.
 */
function detectContainer() {
    // Neu nguoi dung chi dinh san ten container thi dung luon.
    if (process.env.POSTGRES_CONTAINER) {
        return process.env.POSTGRES_CONTAINER;
    }

    // Lay danh sach container dang chay.
    const result = spawnSync("docker", ["ps", "--format", "{{.Names}}"], {
        encoding: "utf8",
    });
    if (result.error || result.status !== 0) {
        return null;
    }

    const running = new Set(result.stdout.split(/\r?\n/).filter(Boolean));

    // Chon container dau tien trong danh sach uu tien ma dang chay.
    return CONTAINER_CANDIDATES.find((name) => running.has(name)) ?? null;
}

/**
 * Chay mot lenh SQL bang psql ben trong container Postgres.
 *
 * @param {string} container - Ten container Docker dang chay.
 * @param {string} username - User Postgres dung de ket noi.
 * @param {string} query - Cau SQL can chay.
 * @returns {void} Khong tra ve gia tri. Neu loi se in loi va exit process.
 */
function runPsql(container, username, query) {
    // Chay psql trong container.
    // -v ON_ERROR_STOP=1: gap loi SQL thi dung ngay (khong chay tiep im lang).
    // Ket noi vao database "postgres" (DB he thong) de co quyen drop/create DB dich.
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

    // Loi khi goi process docker/psql.
    if (result.error) {
        console.error(result.error.message);
        process.exit(1);
    }
    // Lenh chay duoc nhung tra exit code loi.
    if (result.status !== 0) {
        process.exit(result.status ?? 1);
    }
}

// -------------------------
// Bat dau luong chinh
// -------------------------

// Doc env file (neu co).
const dotenv = readDotEnv();
// Xac dinh DB/user se reset:
// - uu tien bien moi truong shell
// - sau do den file env
// - cuoi cung la gia tri mac dinh
const database = process.env.POSTGRES_DB ?? dotenv.POSTGRES_DB ?? "recreate_the_world";
const username = process.env.POSTGRES_USER ?? dotenv.POSTGRES_USER ?? "postgres";

// Kiem tra ten database de tranh truyen chuoi nguy hiem vao SQL.
// Chi cho phep chu/so/underscore va khong bat dau bang so.
if (!/^[A-Za-z_][A-Za-z0-9_]*$/.test(database)) {
    console.error(`Ten database khong hop le: ${database}`);
    process.exit(1);
}

// Chan truong hop xoa nham DB he thong "postgres".
if (database === "postgres") {
    console.error("Khong cho phep reset database he thong 'postgres'.");
    process.exit(1);
}

// Can Docker de exec vao container Postgres.
if (!commandExists("docker", ["--version"])) {
    console.error("Khong tim thay Docker. Cai Docker Engine/Desktop roi chay lai.");
    process.exit(1);
}

// Tim container Postgres dang chay.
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

// Drop DB cu (neu ton tai) roi tao lai DB moi.
// WITH (FORCE) giup ngat ket noi dang ton tai (Postgres moi).
runPsql(
    container,
    username,
    `DROP DATABASE IF EXISTS "${database}" WITH (FORCE);`
);
runPsql(container, username, `CREATE DATABASE "${database}";`);

// Sau khi DB da duoc tao lai, chay migrate de dung schema moi nhat.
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

// Tra exit code cua buoc migrate (0 neu thanh cong).
process.exit(migrate.status ?? 1);
