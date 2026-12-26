// Kiem tra ten nhanh Git theo quy uoc cua du an.
// Cach dung:
//   node scripts/check-branch-name.mjs [ten-nhanh]
// - Neu ban truyen ten nhanh: script kiem tra ten do.
// - Neu ban khong truyen: script tu lay ten nhanh hien tai.
//
// Script nay tra ve:
// - exit code 0: ten nhanh hop le (cho phep tiep tuc)
// - exit code 1: ten nhanh khong hop le hoac khong xac dinh duoc (bao loi va chan)

import { execFileSync } from "node:child_process";

// PATTERN la "mau" (regex) de so khop ten nhanh.
// Giai thich de hieu:
// - ^ ... $: phai khop toan bo ten nhanh (khong chi khop mot doan o giua).
// - (main|dev|test): chap nhan dung 3 ten nhanh co dinh.
// - release/[0-9]+\.[0-9]+\.[0-9]+: chap nhan nhanh release dang release/1.2.3
//   (moi phan la so, co dau cham o giua).
// - (feat|fix|refactor|perf|test|docs|chore|build|ci|revert)/...:
//   chap nhan nhanh dang <type>/<ten-ngan>, vi du feat/player-double-jump.
//   + type chi duoc nam trong danh sach cho phep.
//   + ten-ngan bat dau bang chu thuong hoac so [a-z0-9].
//   + cac ky tu sau do chi duoc la chu thuong, so, dau cham, gach duoi, gach ngang [a-z0-9._-]*
// - (dependabot|renovate)/.*: chap nhan nhanh bot tao tu dong.
const PATTERN =
    /^(main|dev|test|release\/[0-9]+\.[0-9]+\.[0-9]+|(feat|fix|refactor|perf|test|docs|chore|build|ci|revert)\/[a-z0-9][a-z0-9._-]*|(dependabot|renovate)\/.*)$/;

/**
 * Lay ten nhanh Git hien tai.
 *
 * @returns {string} Ten nhanh (vd: "feat/login").
 *          Tra ve chuoi rong "" neu khong xac dinh duoc (vd: detached HEAD).
 */
function currentBranch() {
    try {
        return execFileSync("git", ["symbolic-ref", "--short", "HEAD"], {
            encoding: "utf8",
            stdio: ["ignore", "pipe", "ignore"],
        }).trim();
    } catch {
        return "";
    }
}

// Uu tien ten nhanh truyen tu dong lenh.
// Neu khong truyen thi lay ten nhanh hien tai.
const branch = (process.argv[2] ?? currentBranch()).trim();

// Neu khong co ten nhanh (thuong la detached HEAD), dung script va bao loi.
if (!branch) {
    console.error("Khong xac dinh duoc ten nhanh (dang detached HEAD?).");
    process.exit(1);
}

// So ten nhanh voi mau quy uoc.
if (PATTERN.test(branch)) {
    console.log(`Ten nhanh hop le: ${branch}`);
    process.exit(0); // 0 = thanh cong
}

// Neu khong khop, in ly do va vi du de nguoi dung sua nhanh.
console.error(`Ten nhanh khong hop le: ${branch}`);
console.error("Quy uoc:");
console.error("  main");
console.error("  dev");
console.error("  test");
console.error("  release/<major>.<minor>.<patch>");
console.error(
    "  <type>/<ten-ngan>   (feat, fix, refactor, perf, test, docs, chore, build, ci, revert)"
);
console.error("Vi du: feat/player-double-jump, fix/slime-collision, docs/update-readme");
process.exit(1); // 1 = that bai
