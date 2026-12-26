import { copyFileSync, existsSync } from "node:fs";
import { resolve } from "node:path";

const root = process.cwd();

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

copyIfMissing(resolve(root, ".env.local.example"), resolve(root, ".env.local"), ".env.local");
copyIfMissing(
  resolve(root, ".ai/config.json"),
  resolve(root, ".ai/config.local.json"),
  ".ai/config.local.json"
);

