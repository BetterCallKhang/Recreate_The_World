// Kiểm tra format text theo .editorconfig + cú pháp JSON/YAML/asmdef.
// Dùng local: node scripts/check-format.mjs
// Trên CI: tự phát annotation file:line và ghi step summary.
// Exit 0: đạt; 1: có lỗi.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, commandExists, gitLsFiles, toPosix } from "./ci-report.mjs";

const report = new Reporter("Format và cú pháp");

// Chỉ kiểm tra file text trong repo, bỏ qua Library/, node_modules/, file ignore.
// --cached: file đã track trong index.
// --others + --exclude-standard: file mới chưa add nhung khong bi ignore (de bat loi truoc khi commit).
// Su dung git ls-files giup script khong quet nham thu muc sinh ra/build.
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

let checked = 0;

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

    checked += 1;
    const display = toPosix(rel);
    const buffer = fs.readFileSync(abs);

    // 1. Kết thúc bằng newline.
    // Kiem tra tren byte cuoi de khong phu thuoc decode/line splitting.
    if (buffer.length === 0 || buffer[buffer.length - 1] !== 0x0a) {
        report.addError(display, 0, "Thiếu newline ở cuối file");
    }

    // 2. Chỉ LF, không CRLF.
    // Tim byte CR (0x0d). Neu co, tinh so dong de annotation tro dung cho de sua.
    const crIndex = buffer.indexOf(0x0d);
    if (crIndex !== -1) {
        let line = 1;
        for (let i = 0; i < crIndex; i += 1) {
            if (buffer[i] === 0x0a) {
                line += 1;
            }
        }
        report.addError(display, line, "Chứa CRLF, cần chuyển sang LF");
    }

    // 3. UTF-8 hợp lệ
    let validUtf8 = true;
    try {
        decoder.decode(buffer);
    } catch {
        validUtf8 = false;
        report.addError(display, 0, "Không phải UTF-8 hợp lệ");
    }

    if (!validUtf8) {
        continue;
    }

    const lines = buffer.toString("utf8").split("\n");
    const isMarkdown = display.endsWith(".md");

    // 4. Khoảng trắng cuối dòng (trừ .md vì cho phép)
    if (!isMarkdown) {
        lines.forEach((line, index) => {
            if (/[ \t]+$/.test(line)) {
                report.addError(display, index + 1, "Có khoảng trắng ở cuối dòng");
            }
        });
    }

    // 5. Không dùng tab để thụt lề
    lines.forEach((line, index) => {
        if (/^ *\t/.test(line)) {
            report.addError(display, index + 1, "Dùng tab để thụt lề (cần space)");
        }
    });
}

report.setChecked(checked);

// 6. JSON / asmdef hợp lệ.
// Parse truc tiep bang JSON.parse de bat loi cu phap som (thieu dau phay, thua dau phay, ...).
const jsonFiles = gitLsFiles([
    "--cached",
    "--others",
    "--exclude-standard",
    "--",
    "*.json",
    "*.asmdef",
]);
for (const rel of jsonFiles) {
    const abs = path.join(REPO_ROOT, rel);
    if (!fs.existsSync(abs)) {
        continue;
    }
    try {
        JSON.parse(fs.readFileSync(abs, "utf8"));
    } catch {
        report.addError(toPosix(rel), 0, "JSON/asmdef không hợp lệ (không parse được)");
    }
}

// 7. YAML hợp lệ (dùng Ruby nếu có; runner GitHub Actions đã cài sẵn).
// Ruby co san tren runner Ubuntu mac dinh nen khong can them dependency Node de parse YAML.
const hasRuby = commandExists("ruby", ["-ryaml", "-e", "exit 0"]);
if (hasRuby) {
    const yamlFiles = gitLsFiles([
        "--cached",
        "--others",
        "--exclude-standard",
        "--",
        "*.yml",
        "*.yaml",
    ]);
    for (const rel of yamlFiles) {
        const abs = path.join(REPO_ROOT, rel);
        if (!fs.existsSync(abs)) {
            continue;
        }
        const result = spawnSync(
            "ruby",
            ["-ryaml", "-e", "YAML.load_file(ARGV[0])", abs],
            { stdio: "ignore" }
        );
        if (result.status !== 0) {
            report.addError(toPosix(rel), 0, "YAML không hợp lệ (không parse được)");
        }
    }
} else {
    report.addWarning("", 0, "Không có ruby, bỏ qua kiểm tra YAML");
}

process.exit(report.done());
