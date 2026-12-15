// Kiểm tra tên nhánh Git theo quy ước của dự án.
// Dùng: node scripts/check-branch-name.mjs [ten-nhanh]
// Không truyền tham số -> lấy nhánh hiện tại.

import { execFileSync } from "node:child_process";

// main: nhánh production, chỉ nhận PR từ test
// dev: nhánh tích hợp, nhận PR từ các nhánh <type>/*
// test: nhánh kiểm thử, nhận PR từ dev
// release/x.y.z: nhánh ổn định phát hành, cắt từ dev
// <type>/<ten-ngan>: type giống Conventional Commits, tên lowercase + số/gạch
// dependabot/*, renovate/*: bot tự động
const PATTERN =
    /^(main|dev|test|release\/[0-9]+\.[0-9]+\.[0-9]+|(feat|fix|refactor|perf|test|docs|chore|build|ci|revert)\/[a-z0-9][a-z0-9._-]*|(dependabot|renovate)\/.*)$/;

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

const branch = (process.argv[2] ?? currentBranch()).trim();

if (!branch) {
    console.error("Khong xac dinh duoc ten nhanh (dang detached HEAD?).");
    process.exit(1);
}

if (PATTERN.test(branch)) {
    console.log(`Ten nhanh hop le: ${branch}`);
    process.exit(0);
}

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
process.exit(1);
