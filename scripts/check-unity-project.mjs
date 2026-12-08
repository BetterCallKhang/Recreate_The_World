// Kiểm tra cấu trúc project Unity: .meta, asmdef, hướng phụ thuộc, namespace, Game.Core thuần C#.
// Dùng local: node scripts/check-unity-project.mjs [thu-muc-unity]
// Trên CI: tự phát annotation file:line và ghi step summary.
// Exit 0: đạt; 1: có lỗi.

import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, gitLsFiles, toPosix, walkFiles } from "./ci-report.mjs";

const report = new Reporter("Unity project");

const unityDir = toPosix(process.argv[2] ?? "src/Recreate_The_World");
const assetsDir = path.join(REPO_ROOT, unityDir, "Assets");
const coreDir = path.join(assetsDir, "_Project", "Core");

function display(p) {
    return toPosix(path.relative(REPO_ROOT, p));
}

function walkEntries(dir, out = []) {
    let entries;
    try {
        entries = fs.readdirSync(dir, { withFileTypes: true });
    } catch {
        return out;
    }
    for (const entry of entries) {
        const full = path.join(dir, entry.name);
        out.push(full);
        if (entry.isDirectory()) {
            walkEntries(full, out);
        }
    }
    return out;
}

if (!fs.existsSync(assetsDir)) {
    report.addWarning("", 0, `Không tìm thấy ${assetsDir}, bỏ qua kiểm tra project Unity`);
    process.exit(report.done());
}

// ---------------------------------------------------------------------------
// 1. Mỗi file/folder trong Assets phải có .meta, và .meta phải có file gốc
// ---------------------------------------------------------------------------
const entries = walkEntries(assetsDir);

for (const p of entries) {
    const base = path.basename(p);
    if (base === ".DS_Store" || base === "Thumbs.db") {
        continue;
    }
    if (base.startsWith(".") || base.endsWith(".meta")) {
        continue;
    }

    report.count();
    if (!fs.existsSync(`${p}.meta`)) {
        report.addError(
            display(p),
            0,
            "Thiếu file .meta (Unity sẽ sinh GUID mới, mất tham chiếu)"
        );
    }
}

for (const p of entries) {
    if (!path.basename(p).endsWith(".meta")) {
        continue;
    }

    report.count();
    if (!fs.existsSync(p.slice(0, -".meta".length))) {
        report.addError(display(p), 0, "File .meta mồ côi: không còn file/folder gốc");
    }
}

// ---------------------------------------------------------------------------
// 2. asmdef: reference phải resolve, Game.Core không tham chiếu assembly khác,
//    assembly production không tham chiếu test assembly
// ---------------------------------------------------------------------------
const asmdefFiles = walkFiles(assetsDir).filter((f) => f.endsWith(".asmdef"));
const byGuid = new Map();
const asmdefList = [];

for (const file of asmdefFiles) {
    let json;
    try {
        json = JSON.parse(fs.readFileSync(file, "utf8"));
    } catch (error) {
        report.addError(display(file), 0, `asmdef không parse được: ${error.message}`);
        continue;
    }

    asmdefList.push({ file, json, dir: path.dirname(file) });

    try {
        const meta = fs.readFileSync(`${file}.meta`, "utf8");
        const match = meta.match(/guid:\s*([0-9a-fA-F]{32})/);
        if (match) {
            byGuid.set(match[1].toLowerCase(), file);
        }
    } catch {
        // thiếu .meta đã được báo ở phần trước
    }
}

function lineOf(file, needle) {
    const lines = fs.readFileSync(file, "utf8").split("\n");
    const index = lines.findIndex((line) => line.includes(needle));
    return index >= 0 ? index + 1 : 0;
}

for (const file of asmdefFiles) {
    let json;
    try {
        json = JSON.parse(fs.readFileSync(file, "utf8"));
    } catch {
        continue;
    }

    const name = json.name || path.basename(file, ".asmdef");
    const refs = Array.isArray(json.references) ? json.references : [];
    const isTest = /Tests?$/i.test(name);
    const normalizedFile = toPosix(file);
    const isCore = name === "Game.Core" || normalizedFile.includes("/_Project/Core/");
    const isModule = /^Game\.Modules\.[A-Za-z0-9]+$/.test(name);

    for (const ref of refs) {
        if (typeof ref !== "string") {
            continue;
        }

        if (ref.startsWith("GUID:")) {
            const guid = ref.slice(5).toLowerCase();
            if (!byGuid.has(guid)) {
                report.addError(
                    display(file),
                    lineOf(file, ref),
                    `Reference '${ref}' không trỏ tới asmdef nào trong project`
                );
            }
        } else if (/Tests?$/i.test(ref) && !isTest) {
            report.addError(
                display(file),
                lineOf(file, ref),
                `Assembly production không được tham chiếu test assembly '${ref}'`
            );
        }

        if (isModule && ref.startsWith("Game.Modules.") && ref !== name) {
            report.addError(
                display(file),
                lineOf(file, ref),
                `Module không được tham chiếu trực tiếp module khác ('${ref}'); đưa contract dùng chung vào Game.Core`
            );
        }

        if (isModule && (ref === "Game.UI" || ref === "Game.World")) {
            report.addError(
                display(file),
                lineOf(file, ref),
                `Module không được tham chiếu tầng ngoài '${ref}'; dependency chỉ đi một chiều từ UI/World vào module`
            );
        }
    }

    if (isCore) {
        if (refs.length > 0) {
            report.addError(
                display(file),
                lineOf(file, '"references"'),
                `Game.Core phải độc lập, không tham chiếu assembly khác (đang có ${refs.length})`
            );
        }
        if (json.noEngineReferences !== true) {
            report.addError(
                display(file),
                lineOf(file, '"noEngineReferences"'),
                'Game.Core phải đặt "noEngineReferences": true'
            );
        }
    }
}

// --- 2b. Namespace phải khớp rootNamespace + cấu trúc thư mục -------------
// Bỏ qua code của bên thứ ba / template Unity.
const SKIP_DIRS = ["ThirdParty", "Plugins", "Settings"].map((d) => path.join(assetsDir, d));
const IGNORED_FOLDER_SEGMENTS = new Set(["Scripts"]);

function walkCs(dir, out = []) {
    let dirents;
    try {
        dirents = fs.readdirSync(dir, { withFileTypes: true });
    } catch {
        return out;
    }
    for (const entry of dirents) {
        const p = path.join(dir, entry.name);
        if (entry.isDirectory()) {
            const skipped = SKIP_DIRS.some((skip) => p === skip || p.startsWith(`${skip}${path.sep}`));
            if (!skipped) {
                walkCs(p, out);
            }
        } else if (entry.isFile() && p.endsWith(".cs")) {
            out.push(p);
        }
    }
    return out;
}

for (const cs of walkCs(assetsDir)) {
    let owner = null;
    for (const asmdef of asmdefList) {
        if (cs.startsWith(`${asmdef.dir}${path.sep}`) && (!owner || asmdef.dir.length > owner.dir.length)) {
            owner = asmdef;
        }
    }

    if (!owner) {
        report.addError(
            display(cs),
            0,
            "Script không thuộc asmdef nào; đặt trong thư mục có asmdef để giữ ranh giới biên dịch"
        );
        continue;
    }

    const relDir = path.relative(owner.dir, path.dirname(cs));
    const segments = relDir
        .split(/[\\/]+/)
        .filter(Boolean)
        .filter((segment) => !IGNORED_FOLDER_SEGMENTS.has(segment));
    const rootNs = String(owner.json.rootNamespace || owner.json.name || "").trim();
    const expected = [rootNs, ...segments].filter(Boolean).join(".");

    const text = fs.readFileSync(cs, "utf8");
    const re = /\bnamespace\s+([A-Za-z_][A-Za-z0-9_.]*)\s*([;{])/g;
    const found = [];
    let match;
    while ((match = re.exec(text)) !== null) {
        found.push({
            ns: match[1],
            term: match[2],
            line: text.slice(0, match.index).split("\n").length,
        });
    }

    if (found.length === 0) {
        report.addError(display(cs), 0, `Thiếu khai báo namespace; mong đợi '${expected}'`);
        continue;
    }

    for (const item of found) {
        if (item.term === ";") {
            report.addError(
                display(cs),
                item.line,
                "Không dùng file-scoped namespace (C# 10); Unity 6 chỉ hỗ trợ C# 9, dùng block namespace { }"
            );
        }
        if (item.ns !== expected) {
            report.addError(
                display(cs),
                item.line,
                `Namespace '${item.ns}' không khớp cấu trúc thư mục; mong đợi '${expected}'`
            );
        }
    }
}

// ---------------------------------------------------------------------------
// 3. Game.Core không được dùng UnityEngine/UnityEditor
// ---------------------------------------------------------------------------
if (fs.existsSync(coreDir)) {
    const unitySymbol = /(^|[^A-Za-z0-9_])(UnityEngine|UnityEditor)([.;\s(]|$)/;
    for (const file of walkFiles(coreDir).filter((f) => f.endsWith(".cs"))) {
        report.count();
        const lines = fs.readFileSync(file, "utf8").split(/\r?\n/);
        lines.forEach((line, index) => {
            if (unitySymbol.test(line)) {
                report.addError(
                    display(file),
                    index + 1,
                    "Game.Core không được dùng UnityEngine/UnityEditor (chỉ C# thuần hoặc System.*)"
                );
            }
        });
    }
}

// ---------------------------------------------------------------------------
// 4. Không track thư mục sinh tự động / file build
// ---------------------------------------------------------------------------
const generated = gitLsFiles([
    "--",
    `${unityDir}/Library/*`,
    `${unityDir}/Temp/*`,
    `${unityDir}/Logs/*`,
    `${unityDir}/UserSettings/*`,
    `${unityDir}/Builds/*`,
    `${unityDir}/*.csproj`,
    `${unityDir}/*.sln`,
    `${unityDir}/*.slnx`,
]);

for (const rel of generated) {
    report.count();
    report.addError(
        toPosix(rel),
        0,
        "Không được commit file/thư mục sinh tự động (Library, Temp, Logs, UserSettings, Builds, csproj, sln)"
    );
}

process.exit(report.done());
