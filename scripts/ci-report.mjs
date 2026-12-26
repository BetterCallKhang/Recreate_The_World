// Helper dung chung cho cac script kiem tra trong scripts/.
// Muc dich: gom viec bao loi ra console + GitHub Actions annotation + step summary vao mot cho.
// Cac script khac (check-format, check-ci-scripts, check-unity-project, ...) goi Reporter de:
// - dem so muc da kiem tra
// - ghi nhan loi/canh bao
// - in annotation dang ::error/::warning khi chay tren GitHub Actions
// - ghi bang tom tat vao GITHUB_STEP_SUMMARY
//
// Chay duoc tren Windows/macOS/Linux vi chi dung Node.js built-in.

import { execFileSync, spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

// Thu muc goc repo (scripts/ nam ngay duoi root).
export const REPO_ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");

// Co bao hieu dang chay trong GitHub Actions. Khi true se in annotation va summary theo format CI.
const IS_GITHUB = process.env.GITHUB_ACTIONS === "true";
// Duong dan file summary do GitHub Actions cap; neu co thi append markdown vao day.
const SUMMARY_PATH = process.env.GITHUB_STEP_SUMMARY;

// Chuan hoa duong dan ve dang / de hien thi on dinh tren moi OS va de so sanh/ghi log de doc.
export function toPosix(p) {
    return p.split(path.sep).join("/");
}

// Tra ve danh sach file ma git quan ly (da track hoac file moi chua add nhung khong bi ignore).
// Dung -z de an toan voi ten file co khoang trang/ky tu dac biet (newline trong ten file hiem gap).
// Neu lenh git fail (vi du khong phai repo), tra ve mang rong de script goi no tu xu ly tiep.
export function gitLsFiles(args, cwd = REPO_ROOT) {
    try {
        const out = execFileSync("git", ["ls-files", "-z", ...args], {
            cwd,
            encoding: "utf8",
            // Mot so repo co nhieu file; tang buffer de tranh tran output.
            maxBuffer: 128 * 1024 * 1024,
            stdio: ["ignore", "pipe", "ignore"],
        });
        return out.split("\0").filter(Boolean);
    } catch {
        return [];
    }
}

// Kiem tra command co ton tai/chay duoc khong (vd: dotnet, bash, shellcheck, ruby).
// Dung spawnSync + stdio ignore de khong lam ban log; tra ve false neu command khong co.
export function commandExists(command, args = ["--version"]) {
    const result = spawnSync(command, args, { stdio: "ignore" });
    return !result.error;
}

// Liet ke de quy toan bo file duoi mot thu muc.
// Khong di theo symlink (readdirSync withFileTypes chi goi walk tiep cho directory that).
// Tra ve mang rong neu thu muc khong ton tai/khong doc duoc.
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

// Escape noi dung message cho GitHub Actions workflow command (::error/::warning).
// Theo format cua Actions, %, \r, \n phai duoc encode.
function escapeData(value) {
    return String(value)
        .replace(/%/g, "%25")
        .replace(/\r/g, "%0D")
        .replace(/\n/g, "%0A");
}

// Escape thuoc tinh (file/title/...) cho workflow command.
// Ngoai escapeData, dau phay va dau hai cham cung can encode vi chung la delimiter cua properties.
function escapeProp(value) {
    return escapeData(value).replace(/,/g, "%2C").replace(/:/g, "%3A");
}

// Escape ky tu '|' de khong pha bang Markdown trong step summary.
function escapeMarkdown(value) {
    return String(value).replace(/\|/g, "\\|");
}

export class Reporter {
    constructor(title = "Kiểm tra") {
        this.begin(title);
    }

    /**
     * Khoi tao/reset trang thai report. Moi Reporter dai dien cho mot nhom kiem tra.
     *
     * @param {string} title - Ten nhom kiem tra (hien tren log/summary).
     * @returns {void}
     */
    begin(title) {
        this.title = title;
        this.errors = 0;
        this.warnings = 0;
        // Tong so muc da kiem tra (file/entry/rule). Script co the set truc tiep hoac tang dan.
        this.checked = 0;
        // Danh sach chi tiet loi/canh bao de in local log va ghi summary.
        this.rows = [];
    }

    // Dat tong so muc da kiem tra (dung khi biet truoc tong so).
    setChecked(count) {
        this.checked = count;
    }

    // Tang so muc da kiem tra (dung khi duyet tung muc).
    count(amount = 1) {
        this.checked += amount;
    }

    // Ghi nhan loi. Loi se lam script ket thuc voi exit code 1.
    addError(file, line, message) {
        this.#record("error", file, line, message);
        this.errors += 1;
    }

    // Ghi nhan canh bao. Canh bao khong lam fail script, nhung van hien thi de nguoi dung biet.
    addWarning(file, line, message) {
        this.#record("warning", file, line, message);
        this.warnings += 1;
    }

    // In thong bao thong thuong (khong phai loi/canh bao).
    notice(message) {
        console.log(`  ${message}`);
    }

    // Luu record noi bo va in annotation ngay lap tuc khi dang o GitHub Actions.
    // In ngay giup log CI hien thi theo thoi gian thuc, ngay ca khi script con chay tiep.
    #record(level, file, line, message) {
        this.rows.push({ level, file, line, message });
        if (!IS_GITHUB) {
            return;
        }

        // Tao properties cho workflow command. file/line chi them khi co de annotation tro dung vi tri.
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

    // Ket thuc report:
    // - ghi summary (neu co)
    // - in danh sach loi/canh bao ra console local
    // - in dong tong ket
    // - tra ve exit code (0 = pass, 1 = co loi)
    done() {
        if (SUMMARY_PATH) {
            this.#writeSummary();
        }

        // Tren local in danh sach chi tiet sau cung cho de nhin; tren CI annotation da duoc in o #record.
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

    // Ghi markdown summary vao GITHUB_STEP_SUMMARY.
    // Gioi han 200 dong chi tiet trong bang de tranh summary qua dai; phan con lai van co trong log.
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
