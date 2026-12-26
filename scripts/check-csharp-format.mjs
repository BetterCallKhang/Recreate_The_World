// Kiểm tra format C# bằng CSharpier (không cần .csproj/.sln).
// Dùng local: node scripts/check-csharp-format.mjs [thu-muc]
// Mac dinh kiem tra: src/Recreate_The_World/Assets
//
// Script nay dung cho code Unity (CSharpier). Voi API .NET dung `dotnet format` (script npm rieng).
// Tren CI: tu phat annotation file va ghi step summary qua Reporter.
// Exit 0: dat; 1: co file chua format hoac CSharpier/tooling loi.

import { spawnSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, commandExists, toPosix, walkFiles } from "./ci-report.mjs";

const report = new Reporter("C# format (CSharpier)");

// Cho phep truyen thu muc can check (vd khi muon check path khac).
const rootArg = process.argv[2] ?? "src/Recreate_The_World/Assets";
const rootAbs = path.isAbsolute(rootArg) ? rootArg : path.join(REPO_ROOT, rootArg);
const rootDisplay = toPosix(path.relative(REPO_ROOT, rootAbs)) || ".";

// Neu thu muc khong ton tai (vd repo chua co Unity path nay), canh bao va bo qua.
if (!fs.existsSync(rootAbs)) {
    report.addWarning("", 0, `Không tìm thấy ${rootDisplay}, bỏ qua kiểm tra C#`);
    process.exit(report.done());
}

// Liet ke file .cs de biet co gi de check va de set tong so muc.
const csFiles = walkFiles(rootAbs)
    .filter((file) => file.endsWith(".cs"))
    .sort();

if (csFiles.length === 0) {
    report.notice(`Không có file .cs nào trong ${rootDisplay}`);
    process.exit(report.done());
}

report.setChecked(csFiles.length);

// Can dotnet SDK de chay CSharpier local tool.
// Tren CI thieu dotnet la loi cau hinh; local thi canh bao de dev biet can cai SDK.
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

// Dam bao CSharpier local tool co san truoc khi chay check.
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

// --check: khong ghi de file, chi bao file chua dung format.
// --no-cache: tranh ket qua cache cu lam bo sot/nham khi chay local.
const check = spawnSync("dotnet", ["csharpier", "--check", rootArg, "--no-cache"], {
    cwd: REPO_ROOT,
    encoding: "utf8",
});

const checkLog = `${check.stdout ?? ""}${check.stderr ?? ""}`;
if (checkLog.trim()) {
    console.log(checkLog.trimEnd());
}

// Neu CSharpier tra loi, parse ten file .cs tu output de tao annotation chi tiet.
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
            "Chưa format theo CSharpier — chạy: npm run format:unity"
        );
    }

    // Fallback khi khong parse duoc file cu the nhung command van fail.
    if (matched === 0) {
        report.addError("", 0, `CSharpier trả mã lỗi ${check.status}, xem log phía trên`);
    }
}

process.exit(report.done());
