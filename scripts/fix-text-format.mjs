// Sửa lỗi format text cơ bản theo cùng quy tắc với check-format.mjs.
// Chỉ sửa: CRLF -> LF, khoảng trắng cuối dòng (trừ .md), thiếu newline cuối file.
// Không sửa tab thụt lề, UTF-8 lỗi, JSON/YAML lỗi cú pháp.

import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, gitLsFiles, toPosix } from "./ci-report.mjs";

const TEXT_PATTERNS = [
    "*.cs",
    "*.asmdef",
    "*.json",
    "*.yml",
    "*.yaml",
    "*.md",
    "*.sh",
    "*.cjs",
    "*.mjs",
    "*.js",
    "*.ts",
    "*.tsx",
];

const decoder = new TextDecoder("utf-8", { fatal: true });
const textFiles = gitLsFiles([
    "--cached",
    "--others",
    "--exclude-standard",
    "--",
    ...TEXT_PATTERNS,
]);

let fixed = 0;

for (const rel of textFiles) {
    const abs = path.join(REPO_ROOT, rel);
    let stat;
    try {
        stat = fs.statSync(abs);
    } catch {
        continue;
    }
    if (!stat.isFile()) {
        continue;
    }

    const display = toPosix(rel);
    const buffer = fs.readFileSync(abs);

    let text;
    try {
        text = decoder.decode(buffer);
    } catch {
        continue;
    }

    let next = text;
    const isMarkdown = display.endsWith(".md");

    if (next.includes("\r")) {
        next = next.replace(/\r\n?/g, "\n");
    }

    if (!isMarkdown) {
        next = next
            .split("\n")
            .map((line) => line.replace(/[ \t]+$/, ""))
            .join("\n");
    }

    if (next.length === 0 || !next.endsWith("\n")) {
        next += "\n";
    }

    if (next !== text) {
        fs.writeFileSync(abs, next, "utf8");
        fixed += 1;
        console.log(`fixed: ${display}`);
    }
}

console.log(`format:text: fixed ${fixed} file(s)`);
