// Khoi tao file local can thiet sau khi clone repo.
// Chay qua: npm run setup (sau npm ci / dotnet restore / cai web deps).
// Script chi tao file neu chua ton tai, khong ghi de de tranh mat cau hinh local.

import { copyFileSync, existsSync } from "node:fs";
import { resolve } from "node:path";

const root = process.cwd();

/**
 * Copy file mau sang file dich neu file dich chua ton tai.
 *
 * @param {string} sourcePath - Duong dan file mau (nguon).
 * @param {string} targetPath - Duong dan file dich can tao.
 * @param {string} label - Ten hien thi trong log de nguoi dung de nhan biet.
 * @returns {void} Khong tra ve. Neu thieu file nguon thi in loi va exit(1).
 */
function copyIfMissing(sourcePath, targetPath, label) {
  if (!existsSync(sourcePath)) {
    console.error(`Khong tim thay ${label} nguon: ${sourcePath}`);
    process.exit(1);
  }

  if (existsSync(targetPath)) {
    console.log(`${label} da ton tai, bo qua copy.`);
    return;
  }

  copyFileSync(sourcePath, targetPath);
  console.log(`Da tao ${label}.`);
}

// File env local cho docker-compose.dev.yml va cac script db:*.
copyIfMissing(resolve(root, ".env.local.example"), resolve(root, ".env.local"), ".env.local");

// Config local cho agent (gitignore), cho phep override .ai/config.json tren may ca nhan.
copyIfMissing(
  resolve(root, ".ai/config.json"),
  resolve(root, ".ai/config.local.json"),
  ".ai/config.local.json"
);

