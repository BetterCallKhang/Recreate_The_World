// Kiểm tra CI, shell hook và tooling: cú pháp shell, ShellCheck, cú pháp JS,
// parse YAML workflow. Dùng local: node scripts/check-ci-scripts.mjs
// Trên CI: tự phát annotation file và ghi step summary.
// Exit 0: đạt; 1: có lỗi.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, commandExists, gitLsFiles, toPosix } from "./ci-report.mjs";

const report = new Reporter("CI và script");
const scriptsDir = path.join(REPO_ROOT, "scripts");

// ---------------------------------------------------------------------------
// 1. Cú pháp shell (bash -n) — chỉ áp dụng cho file .sh và hook .husky
// ---------------------------------------------------------------------------
const shellFiles = [];
try {
    for (const name of fs.readdirSync(scriptsDir)) {
        if (name.endsWith(".sh")) {
            shellFiles.push(path.join(scriptsDir, name));
        }
    }
} catch {
    // không có thư mục scripts
}

for (const name of ["commit-msg", "pre-push", "pre-commit"]) {
    const hook = path.join(REPO_ROOT, ".husky", name);
    if (fs.existsSync(hook)) {
        shellFiles.push(hook);
    }
}

if (shellFiles.length > 0) {
    if (commandExists("bash", ["--version"])) {
        for (const file of shellFiles) {
            report.count();
            const result = spawnSync("bash", ["-n", file], { encoding: "utf8" });
            if (result.status !== 0) {
                const output = `${result.stdout ?? ""}${result.stderr ?? ""}`.trim();
                report.addError(
                    toPosix(path.relative(REPO_ROOT, file)),
                    0,
                    `Cú pháp bash không hợp lệ: ${output || "không rõ lỗi"}`
                );
            }
        }
    } else {
        report.addWarning("", 0, "Không có bash, bỏ qua kiểm tra cú pháp shell hook");
    }
}

// ---------------------------------------------------------------------------
// 2. ShellCheck (runner GitHub có sẵn; local có thể không có)
// ---------------------------------------------------------------------------
if (shellFiles.length > 0 && commandExists("shellcheck", ["--version"])) {
    for (const file of shellFiles) {
        report.count();
        const args = ["-f", "gcc", "--severity=error"];
        if (toPosix(file).includes("/.husky/")) {
            args.push("-s", "sh");
        }
        args.push(file);

        const result = spawnSync("shellcheck", args, { encoding: "utf8" });
        if (result.status === 0) {
            continue;
        }

        const output = `${result.stdout ?? ""}${result.stderr ?? ""}`.trim();
        for (const line of output.split(/\r?\n/)) {
            if (!line) {
                continue;
            }
            const match = line.match(/^(.*):(\d+):\d+: error: (.*)$/);
            if (match) {
                const rel = toPosix(path.relative(REPO_ROOT, path.resolve(REPO_ROOT, match[1])));
                report.addError(rel, match[2], `ShellCheck: ${match[3]}`);
            } else {
                report.addError(
                    toPosix(path.relative(REPO_ROOT, file)),
                    0,
                    `ShellCheck: ${line}`
                );
            }
        }
    }
} else if (shellFiles.length > 0) {
    report.addWarning("", 0, "Không có shellcheck, bỏ qua (runner GitHub đã cài sẵn)");
}

// ---------------------------------------------------------------------------
// 3. Cú pháp JavaScript / Node config
// ---------------------------------------------------------------------------
// Kiem tra syntax bang `node --check` cho file JS/MJS/CJS duoc git quan ly.
// Day la check nhanh, khong chay logic script.
const jsFiles = gitLsFiles([
    "--cached",
    "--others",
    "--exclude-standard",
    "--",
    "*.js",
    "*.cjs",
    "*.mjs",
]);

for (const rel of jsFiles) {
    const abs = path.join(REPO_ROOT, rel);
    if (!fs.existsSync(abs)) {
        continue;
    }
    report.count();
    const result = spawnSync(process.execPath, ["--check", abs], { encoding: "utf8" });
    if (result.status !== 0) {
        const output = `${result.stdout ?? ""}${result.stderr ?? ""}`.trim();
        report.addError(toPosix(rel), 0, `Cú pháp JS không hợp lệ: ${output}`);
    }
}

// ---------------------------------------------------------------------------
// 4. YAML workflow
// ---------------------------------------------------------------------------
const workflowsDir = path.join(REPO_ROOT, ".github", "workflows");
const hasRuby = commandExists("ruby", ["-ryaml", "-e", "exit 0"]);

if (hasRuby && fs.existsSync(workflowsDir)) {
    for (const name of fs.readdirSync(workflowsDir)) {
        if (!name.endsWith(".yml") && !name.endsWith(".yaml")) {
            continue;
        }
        const file = path.join(workflowsDir, name);
        report.count();
        const result = spawnSync(
            "ruby",
            ["-ryaml", "-e", "YAML.load_file(ARGV[0])", file],
            { encoding: "utf8" }
        );
        if (result.status !== 0) {
            const output = `${result.stdout ?? ""}${result.stderr ?? ""}`.trim();
            report.addError(
                toPosix(path.relative(REPO_ROOT, file)),
                0,
                `YAML không hợp lệ: ${output}`
            );
        }
    }
} else if (!hasRuby) {
    report.addWarning("", 0, "Không có ruby, bỏ qua kiểm tra YAML");
}

process.exit(report.done());
