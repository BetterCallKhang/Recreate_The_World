// Sửa lỗi format text cơ bản theo cùng quy tắc với check-format.mjs.
// Muc dich: sua nhanh cac loi format pho bien truoc khi commit.
// Chi sửa tu dong cac case an toan:
// - CRLF -> LF
// - khoang trang/tab o cuoi dong (tru file .md)
// - thieu newline cuoi file
//
// Co tinh KHONG sua cac case can quyet dinh tay:
// - tab thut le
// - UTF-8 khong hop le
// - JSON/YAML sai cu phap
//
// Script chi xu ly file ma git thay (tracked + untracked nhung khong bi ignore)
// de tranh cham vao thu muc sinh ra nhu Library/node_modules/build.

import fs from "node:fs";
import path from "node:path";

import { REPO_ROOT, gitLsFiles, toPosix } from "./ci-report.mjs";

// Cac pattern text can kiem tra/sua. Giong check-format.mjs de hai script khop nhau.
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

// Decoder UTF-8 strict: neu file khong phai UTF-8 hop le se throw, va ta bo qua file do.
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
        // File co the vua bi xoa sau khi git ls-files tra ve.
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
        // Bo qua file khong phai UTF-8 hop le; check-format se bao loi nay.
        continue;
    }

    let next = text;
    const isMarkdown = display.endsWith(".md");

    // Chuan hoa line ending ve LF.
    if (next.includes("\r")) {
        next = next.replace(/\r\n?/g, "\n");
    }

    // Xoa trailing whitespace cho file khong phai markdown.
    // Markdown doi khi dung 2 space cuoi dong cho line break, nen khong tu dong xoa.
    if (!isMarkdown) {
        next = next
            .split("\n")
            .map((line) => line.replace(/[ \t]+$/, ""))
            .join("\n");
    }

    // Dam bao file ket thuc bang newline (quy uoc chung + check-format yeu cau).
    if (next.length === 0 || !next.endsWith("\n")) {
        next += "\n";
    }

    // Chi ghi file khi co thay doi thuc su.
    if (next !== text) {
        fs.writeFileSync(abs, next, "utf8");
        fixed += 1;
        console.log(`fixed: ${display}`);
    }
}

console.log(`format:text: fixed ${fixed} file(s)`);
