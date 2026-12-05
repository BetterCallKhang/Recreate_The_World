// Helper dùng chung cho các script kiểm tra: báo lỗi dạng GitHub annotation
// và ghi step summary. Viết bằng Node.js để chạy được trên Windows, macOS, Linux.
// Cách dùng:
//   import { Reporter } from "./ci-report.mjs";
//   const report = new Reporter("Tên kiểm tra");
//   report.addError("path/file.cs", 12, "Mô tả lỗi");
//   process.exit(report.done());

import { execFileSync, spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

export const REPO_ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

const IS_GITHUB = process.env.GITHUB_ACTIONS === "true";
const SUMMARY_PATH = process.env.GITHUB_STEP_SUMMARY;

export function toPosix(p) {
    return p.split(path.sep).join("/");
}

// Trả về danh sách file mà git quản lý (đã track hoặc chưa add nhưng không bị ignore).
// Dùng -z để an toàn với tên file có khoảng trắng / ký tự đặc biệt.
export function gitLsFiles(args, cwd = REPO_ROOT) {
    try {
        const out = execFileSync("git", ["ls-files", "-z", ...args], {
            cwd,
            encoding: "utf8",
            maxBuffer: 128 * 1024 * 1024,
            stdio: ["ignore", "pipe", "ignore"],
        });
        return out.split("\0").filter(Boolean);
    } catch {
        return [];
    }
}

export function commandExists(command, args = ["--version"]) {
    const result = spawnSync(command, args, { stdio: "ignore" });
    return !result.error;
}

// Liệt kê đệ quy toàn bộ file dưới một thư mục (không đi theo symlink).
export function walkFiles(dir, out = []) {
    let entries;
    try {
        entries = fs.readdirSync(dir, { withFileTypes: true });
    } catch {
        return out;
    }
    for (const entry of entries) {
        const full = path.join(dir, entry.name);
        if (entry.isDirectory()) {
            walkFiles(full, out);
        } else if (entry.isFile()) {
            out.push(full);
        }
    }
    return out;
}

function escapeData(value) {
    return String(value)
        .replace(/%/g, "%25")
        .replace(/\r/g, "%0D")
        .replace(/\n/g, "%0A");
}

function escapeProp(value) {
    return escapeData(value).replace(/,/g, "%2C").replace(/:/g, "%3A");
}

function escapeMarkdown(value) {
    return String(value).replace(/\|/g, "\\|");
}

export class Reporter {
    constructor(title = "Kiểm tra") {
        this.begin(title);
    }

    begin(title) {
        this.title = title;
        this.errors = 0;
        this.warnings = 0;
        this.checked = 0;
        this.rows = [];
    }

    setChecked(count) {
        this.checked = count;
    }

    count(amount = 1) {
        this.checked += amount;
    }

    addError(file, line, message) {
        this.#record("error", file, line, message);
        this.errors += 1;
    }

    addWarning(file, line, message) {
        this.#record("warning", file, line, message);
        this.warnings += 1;
    }

    notice(message) {
        console.log(`  ${message}`);
    }

    #record(level, file, line, message) {
        this.rows.push({ level, file, line, message });
        if (!IS_GITHUB) {
            return;
        }

        let props = `title=${escapeData(this.title)}`;
        if (file) {
            props = `file=${escapeProp(file)},${props}`;
            if (line && line !== 0) {
                props = `line=${line},${props}`;
            }
        }

        const label = level === "warning" ? "warning" : "error";
        console.log(`::${label} ${props}::${escapeData(message)}`);
    }

    done() {
        if (SUMMARY_PATH) {
            this.#writeSummary();
        }

        if (!IS_GITHUB && this.rows.length > 0) {
            for (const row of this.rows) {
                console.log(
                    `  [${row.level}] ${row.file || "?"}:${row.line || 0} ${row.message}`
                );
            }
        }

        if (this.errors > 0) {
            console.log(`${this.title}: ${this.errors} lỗi, ${this.warnings} cảnh báo.`);
        } else {
            console.log(
                `${this.title}: OK (${this.checked} mục, ${this.warnings} cảnh báo).`
            );
        }

        return this.errors > 0 ? 1 : 0;
    }

    #writeSummary() {
        const lines = [
            `### ${this.title}`,
            "",
            `- Đã kiểm tra: ${this.checked} mục`,
            `- Lỗi: ${this.errors}`,
            `- Cảnh báo: ${this.warnings}`,
        ];

        if (this.rows.length > 0) {
            lines.push("", "| Mức | File | Dòng | Nội dung |", "|---|---|---|---|");
            this.rows.forEach((row, index) => {
                if (index >= 200) {
                    lines.push(
                        `| ... | ... | ... | Còn ${this.rows.length - 200} mục khác trong log |`
                    );
                    return;
                }
                lines.push(
                    `| ${row.level} | \`${escapeMarkdown(row.file)}\` | ${
                        row.line || "-"
                    } | ${escapeMarkdown(row.message)} |`
                );
            });
        }

        lines.push("");
        fs.appendFileSync(SUMMARY_PATH, `${lines.join("\n")}\n`);
    }
}
