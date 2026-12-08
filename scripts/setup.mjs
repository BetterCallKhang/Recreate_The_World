import { copyFileSync, existsSync } from "node:fs";
import { resolve } from "node:path";

const root = process.cwd();
const source = resolve(root, ".env.example");
const target = resolve(root, ".env");

if (!existsSync(source)) {
  console.error("Khong tim thay .env.example");
  process.exit(1);
}

if (existsSync(target)) {
  console.log(".env da ton tai, bo qua copy.");
  process.exit(0);
}

copyFileSync(source, target);
console.log("Da tao .env tu .env.example");
