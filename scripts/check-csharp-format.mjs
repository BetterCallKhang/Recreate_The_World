// Kiểm tra format C# bằng CSharpier (không cần .csproj/.sln).
// Dùng local: node scripts/check-csharp-format.mjs [thu-muc]
// Trên CI: tự phát annotation file và ghi step summary.
// Exit 0: đạt; 1: có file chưa format hoặc CSharpier lỗi.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, commandExists, toPosix, walkFiles } from "./ci-report.mjs";

const report = new Reporter("C# format (CSharpier)");

const rootArg = process.argv[2] ?? "src/Recreate_The_World/Assets";
const rootAbs = path.isAbsolute(rootArg) ? rootArg : path.join(REPO_ROOT, rootArg);
const rootDisplay = toPosix(path.relative(REPO_ROOT, rootAbs)) || ".";

if (!fs.existsSync(rootAbs)) {
    report.addWarning("", 0, `Không tìm thấy ${rootDisplay}, bỏ qua kiểm tra C#`);
    process.exit(report.done());
}

const csFiles = walkFiles(rootAbs)
    .filter((file) => file.endsWith(".cs"))
    .sort();

if (csFiles.length === 0) {
    report.notice(`Không có file .cs nào trong ${rootDisplay}`);
    process.exit(report.done());
}

report.setChecked(csFiles.length);

if (!commandExists("dotnet")) {
    if (process.env.GITHUB_ACTIONS === "true") {
        report.addError("", 0, "Không có dotnet trên runner, không thể chạy CSharpier");
    } else {
        report.addWarning(
            "",
            0,
            "Không có dotnet, bỏ qua CSharpier (cài .NET SDK 8 để kiểm tra local)"
        );
    }
    process.exit(report.done());
}

const toolsManifest = path.join(REPO_ROOT, ".config", "dotnet-tools.json");
if (fs.existsSync(toolsManifest)) {
    const restore = spawnSync("dotnet", ["tool", "restore"], {
        cwd: REPO_ROOT,
        encoding: "utf8",
    });
    if (restore.status !== 0) {
        report.addError("", 0, "dotnet tool restore thất bại");
        const restoreLog = `${restore.stdout ?? ""}${restore.stderr ?? ""}`.trim();
        if (restoreLog) {
            console.log(restoreLog);
        }
        process.exit(report.done());
    }
}

const check = spawnSync("dotnet", ["csharpier", "--check", rootArg, "--no-cache"], {
    cwd: REPO_ROOT,
    encoding: "utf8",
});

const checkLog = `${check.stdout ?? ""}${check.stderr ?? ""}`;
if (checkLog.trim()) {
    console.log(checkLog.trimEnd());
}

if (check.status !== 0) {
    let matched = 0;
    for (const line of checkLog.split(/\r?\n/)) {
        const match = line.match(/([^\s]+\.cs)/);
        if (!match) {
            continue;
        }

        const file = match[1].replace(/^\.\//, "");
        const abs = path.isAbsolute(file) ? file : path.join(REPO_ROOT, file);
        if (!fs.existsSync(abs)) {
            continue;
        }

        matched += 1;
        report.addError(
            toPosix(path.relative(REPO_ROOT, abs)),
            0,
            "Chưa format theo CSharpier — chạy: npm run format:csharp"
        );
    }

    if (matched === 0) {
        report.addError("", 0, `CSharpier trả mã lỗi ${check.status}, xem log phía trên`);
    }
}

process.exit(report.done());
