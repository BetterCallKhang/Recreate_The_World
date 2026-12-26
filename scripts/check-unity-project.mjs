// check-unity-project.mjs
//
// Muc dich cua file:
// - Kiem tra cau truc project Unity trong repo co dung quy uoc hay khong.
// - Script nay giup phat hien loi som (truoc khi commit/CI fail), vi du:
//   + thieu file .meta (Unity dung .meta de giu GUID tham chieu)
//   + co .meta mo coi (khong con file goc)
//   + asmdef reference sai / vi pham boundary dependency
//   + namespace trong C# khong khop rootNamespace + cau truc thu muc
//   + Game.Core dung UnityEngine/UnityEditor (khong duoc phep)
//   + file sinh tu dong (Library/Temp/Logs/...) bi git track nham
//
// Cach chay:
// - node scripts/check-unity-project.mjs [thu-muc-unity]
// - Mac dinh thu muc Unity la: src/Recreate_The_World
//
// Ket qua:
// - In bao cao ra console.
// - Neu chay tren GitHub Actions se co annotation + step summary (qua Reporter).
// - Exit code 0: khong co loi.
// - Exit code 1: co it nhat 1 loi.

import fs from "node:fs";
import path from "node:path";

import { Reporter, REPO_ROOT, gitLsFiles, toPosix, walkFiles } from "./ci-report.mjs";

// Tao doi tuong bao cao de ghi nhan loi/canh bao va xuat ket qua cuoi cung.
const report = new Reporter("Unity project");

// Thu muc Unity mac dinh (co the truyen tham so khac khi chay script).
const unityDir = toPosix(process.argv[2] ?? "src/Recreate_The_World");
// Duong dan tuyet doi toi Assets cua project Unity.
const assetsDir = path.join(REPO_ROOT, unityDir, "Assets");
// Duong dan toi Game.Core (phan code C# thuan, khong duoc dung UnityEngine/UnityEditor).
const coreDir = path.join(assetsDir, "_Project", "Core");

/**
 * Chuyen duong dan tuyet doi trong may thanh duong dan tuong doi tu root repo.
 * Muc dich: hien thi duong dan ngan gon, de doc trong log/annotation.
 *
 * @param {string} p - Duong dan tuyet doi can chuyen.
 * @returns {string} Duong dan tuong doi (dang posix, dung dau /).
 */
function display(p) {
    return toPosix(path.relative(REPO_ROOT, p));
}

/**
 * Duyet de quy tat ca entry (file + folder) trong mot thu muc.
 * Khac walkFiles() o cho: ham nay tra ve ca thu muc, vi can kiem tra .meta cho folder nua.
 *
 * @param {string} dir - Thu muc goc can duyet.
 * @param {string[]} [out=[]] - Mang tich luy ket qua (dung cho de quy).
 * @returns {string[]} Danh sach duong dan tuyet doi cua moi file/folder tim duoc.
 */
function walkEntries(dir, out = []) {
    let entries;
    try {
        // withFileTypes: cho biet item la file hay folder ma khong can stat rieng.
        entries = fs.readdirSync(dir, { withFileTypes: true });
    } catch {
        // Neu khong doc duoc thu muc (khong ton tai/khong quyen), tra ve ket qua hien co.
        return out;
    }

    // Duyet tung entry trong thu muc hien tai.
    for (const entry of entries) {
        const full = path.join(dir, entry.name);
        out.push(full);

        // Neu la folder thi goi de quy de duyet tiep ben trong.
        if (entry.isDirectory()) {
            walkEntries(full, out);
        }
    }
    return out;
}

// Neu khong co Assets thi khong co gi de kiem tra (co the repo khong chua Unity project o path nay).
if (!fs.existsSync(assetsDir)) {
    report.addWarning("", 0, `Không tìm thấy ${assetsDir}, bỏ qua kiểm tra project Unity`);
    process.exit(report.done()); // ket thuc som voi ket qua hien tai
}

// ---------------------------------------------------------------------------
// 1. Kiem tra .meta
// - Moi file/folder trong Assets phai co file .meta tuong ung.
// - Moi file .meta phai co file/folder goc (khong duoc mo coi).
// ---------------------------------------------------------------------------
const entries = walkEntries(assetsDir);

// Vong lap 1: kiem tra "co file/folder goc nhung thieu .meta".
for (const p of entries) {
    const base = path.basename(p);

    // Bo qua file rac cua OS.
    if (base === ".DS_Store" || base === "Thumbs.db") {
        continue;
    }
    // Bo qua file an va chinh file .meta (chi can kiem tra file/folder goc).
    if (base.startsWith(".") || base.endsWith(".meta")) {
        continue;
    }

    // Dem 1 muc da kiem tra.
    report.count();

    // Unity tao .meta de luu GUID. Thieu .meta co the lam mat reference trong scene/prefab.
    if (!fs.existsSync(`${p}.meta`)) {
        report.addError(
            display(p),
            0,
            "Thiếu file .meta (Unity sẽ sinh GUID mới, mất tham chiếu)"
        );
    }
}

// Vong lap 2: kiem tra "co .meta nhung khong co file/folder goc" (meta mo coi).
for (const p of entries) {
    // Chi xet file .meta.
    if (!path.basename(p).endsWith(".meta")) {
        continue;
    }

    report.count();

    // Cat duoi ".meta" de lay duong dan file/folder goc.
    if (!fs.existsSync(p.slice(0, -".meta".length))) {
        report.addError(display(p), 0, "File .meta mồ côi: không còn file/folder gốc");
    }
}

// ---------------------------------------------------------------------------
// 2. Kiem tra asmdef (assembly definition)
// - Parse asmdef + doc GUID tu .meta de resolve reference.
// - Kiem tra boundary dependency theo quy uoc project.
// ---------------------------------------------------------------------------
const asmdefFiles = walkFiles(assetsDir).filter((f) => f.endsWith(".asmdef"));
// Map GUID (lowercase) -> duong dan asmdef, dung khi reference dang "GUID:..."
const byGuid = new Map();
// Danh sach asmdef da parse de dung lai cho buoc kiem tra namespace.
const asmdefList = [];

// Duyet tung asmdef de parse va lap index GUID.
for (const file of asmdefFiles) {
    let json;
    try {
        json = JSON.parse(fs.readFileSync(file, "utf8"));
    } catch (error) {
        // Neu asmdef hong JSON thi bao loi va bo qua asmdef nay.
        report.addError(display(file), 0, `asmdef không parse được: ${error.message}`);
        continue;
    }

    asmdefList.push({ file, json, dir: path.dirname(file) });

    // Doc GUID trong file .meta cua asmdef (neu co).
    try {
        const meta = fs.readFileSync(`${file}.meta`, "utf8");
        const match = meta.match(/guid:\s*([0-9a-fA-F]{32})/);
        if (match) {
            byGuid.set(match[1].toLowerCase(), file);
        }
    } catch {
        // Thieu .meta da duoc bao o phan kiem tra .meta phia tren.
    }
}

/**
 * Tim so dong (line number) chua mot chuoi trong file text.
 * Dung de annotation tro dung dong reference gay loi (de sua nhanh hon).
 *
 * @param {string} file - Duong dan file can doc.
 * @param {string} needle - Chuoi can tim.
 * @returns {number} So dong (1-based). Tra ve 0 neu khong tim thay.
 */
function lineOf(file, needle) {
    const lines = fs.readFileSync(file, "utf8").split("\n");
    const index = lines.findIndex((line) => line.includes(needle));
    return index >= 0 ? index + 1 : 0;
}

// Duyet lai tung asmdef de kiem tra rule dependency.
for (const file of asmdefFiles) {
    let json;
    try {
        json = JSON.parse(fs.readFileSync(file, "utf8"));
    } catch {
        // Loi parse da duoc bao o vong lap truoc.
        continue;
    }

    // Ten assembly (neu thieu thi lay ten file).
    const name = json.name || path.basename(file, ".asmdef");
    // Danh sach reference (co the rong).
    const refs = Array.isArray(json.references) ? json.references : [];
    // Assembly test thuong ket thuc bang "Tests"/"Test".
    const isTest = /Tests?$/i.test(name);
    const normalizedFile = toPosix(file);
    // Xac dinh asmdef nay co phai Game.Core khong.
    const isCore = name === "Game.Core" || normalizedFile.includes("/_Project/Core/");
    // Xac dinh asmdef module dang Game.Modules.<Name>.
    const isModule = /^Game\.Modules\.[A-Za-z0-9]+$/.test(name);

    // Kiem tra tung reference trong asmdef.
    for (const ref of refs) {
        if (typeof ref !== "string") {
            continue;
        }

        // Neu reference dang GUID thi phai resolve duoc sang asmdef ton tai trong project.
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
            // Code production khong duoc phu thuoc vao test assembly.
            report.addError(
                display(file),
                lineOf(file, ref),
                `Assembly production không được tham chiếu test assembly '${ref}'`
            );
        }

        // Module khong duoc phu thuoc truc tiep module khac.
        if (isModule && ref.startsWith("Game.Modules.") && ref !== name) {
            report.addError(
                display(file),
                lineOf(file, ref),
                `Module không được tham chiếu trực tiếp module khác ('${ref}'); đưa contract dùng chung vào Game.Core`
            );
        }

        // Module khong duoc phu thuoc nguoc len tang UI/World.
        if (isModule && (ref === "Game.UI" || ref === "Game.World")) {
            report.addError(
                display(file),
                lineOf(file, ref),
                `Module không được tham chiếu tầng ngoài '${ref}'; dependency chỉ đi một chiều từ UI/World vào module`
            );
        }
    }

    // Rule rieng cho Game.Core: phai doc lap va khong phu thuoc UnityEngine.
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

// --- 2b. Kiem tra namespace C# phai khop rootNamespace + cau truc thu muc ---
// Bo qua thu muc ben thu ba / template Unity vi co the khong theo convention cua project.
const SKIP_DIRS = ["ThirdParty", "Plugins", "Settings"].map((d) => path.join(assetsDir, d));
// Bo qua ten folder "Scripts" khi tinh namespace (convention cua project).
const IGNORED_FOLDER_SEGMENTS = new Set(["Scripts"]);

/**
 * Duyet de quy de tim tat ca file .cs trong thu muc.
 *
 * @param {string} dir - Thu muc goc can duyet.
 * @param {string[]} [out=[]] - Mang tich luy ket qua.
 * @returns {string[]} Danh sach duong dan tuyet doi toi file .cs.
 */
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
            // Neu folder nam trong danh sach bo qua thi khong duyet tiep.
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

// Duyet tung file .cs de kiem tra namespace.
for (const cs of walkCs(assetsDir)) {
    // Tim asmdef "gan nhat" chua file .cs nay (asmdef co duong dan dai nhat).
    let owner = null;
    for (const asmdef of asmdefList) {
        if (cs.startsWith(`${asmdef.dir}${path.sep}`) && (!owner || asmdef.dir.length > owner.dir.length)) {
            owner = asmdef;
        }
    }

    // Moi file C# trong Assets (trong pham vi check) phai thuoc mot asmdef.
    if (!owner) {
        report.addError(
            display(cs),
            0,
            "Script không thuộc asmdef nào; đặt trong thư mục có asmdef để giữ ranh giới biên dịch"
        );
        continue;
    }

    // Tinh namespace mong doi = rootNamespace + cac folder con (bo qua folder Scripts).
    const relDir = path.relative(owner.dir, path.dirname(cs));
    const segments = relDir
        .split(/[\\/]+/)
        .filter(Boolean)
        .filter((segment) => !IGNORED_FOLDER_SEGMENTS.has(segment));
    const rootNs = String(owner.json.rootNamespace || owner.json.name || "").trim();
    const expected = [rootNs, ...segments].filter(Boolean).join(".");

    // Tim tat ca khai bao namespace trong file.
    const text = fs.readFileSync(cs, "utf8");
    const re = /\bnamespace\s+([A-Za-z_][A-Za-z0-9_.]*)\s*([;{])/g;
    const found = [];
    let match;

    // Duyet tung lan match regex trong file.
    while ((match = re.exec(text)) !== null) {
        found.push({
            ns: match[1], // ten namespace
            term: match[2], // ';' (file-scoped) hoac '{' (block)
            line: text.slice(0, match.index).split("\n").length, // tinh dong de bao loi
        });
    }

    // Neu khong co namespace nao -> bao loi.
    if (found.length === 0) {
        report.addError(display(cs), 0, `Thiếu khai báo namespace; mong đợi '${expected}'`);
        continue;
    }

    // Kiem tra tung namespace tim duoc.
    for (const item of found) {
        // Project Unity nay dang dung C# 9 (khong dung file-scoped namespace).
        if (item.term === ";") {
            report.addError(
                display(cs),
                item.line,
                "Không dùng file-scoped namespace (C# 10); Unity 6 chỉ hỗ trợ C# 9, dùng block namespace { }"
            );
        }
        // Namespace phai khop dung cau truc thu muc.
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
// 3. Kiem tra Game.Core khong dung UnityEngine/UnityEditor
// Muc tieu: Game.Core la C# thuan de de test va tai su dung.
// ---------------------------------------------------------------------------
if (fs.existsSync(coreDir)) {
    // Regex tim token UnityEngine/UnityEditor (tranh match nham vao ten khac bang boundary).
    const unitySymbol = /(^|[^A-Za-z0-9_])(UnityEngine|UnityEditor)([.;\s(]|$)/;

    // Duyet tung file .cs trong Core.
    for (const file of walkFiles(coreDir).filter((f) => f.endsWith(".cs"))) {
        report.count();
        const lines = fs.readFileSync(file, "utf8").split(/\r?\n/);

        // Duyet tung dong de bao dung dong vi pham.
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
// 4. Kiem tra file/thumuc sinh tu dong khong bi git track
// (vi du Library/Temp/Logs/UserSettings/Builds/csproj/sln...)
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

// Moi file sinh tu dong bi track la mot loi.
for (const rel of generated) {
    report.count();
    report.addError(
        toPosix(rel),
        0,
        "Không được commit file/thư mục sinh tự động (Library, Temp, Logs, UserSettings, Builds, csproj, sln)"
    );
}

// Ket thuc: in tong ket + tra exit code (0 neu pass, 1 neu co loi).
process.exit(report.done());
