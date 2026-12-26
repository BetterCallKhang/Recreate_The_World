// Export OpenAPI sinh tu code (Swashbuckle) ra api-contract/openapi.json.
// Day la buoc "code-first contract": API code la nguon su that, JSON la snapshot de review/lint/client.
//
// Chay: node scripts/export-openapi.mjs
// Yeu cau:
// - .NET SDK 8
// - da chay `dotnet tool restore` (de co tool `swagger` tu Swashbuckle CLI)
//
// Flow:
// 1) Build API (Debug) de tao assembly moi nhat.
// 2) Goi `dotnet swagger tofile` de xuat OpenAPI v1 tu assembly.
// 3) Them newline cuoi file vi Swashbuckle khong them, con check-format cua repo yeu cau co.

import { spawnSync } from "node:child_process";
import { readFileSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";

// Duong dan project/assembly/output tinh tu root repo (noi chay script).
const project = resolve("src/RecreateTheWorld.Api/RecreateTheWorld.Api.csproj");
const assembly = resolve(
  "src/RecreateTheWorld.Api/bin/Debug/net8.0/RecreateTheWorld.Api.dll",
);
const output = resolve("api-contract/openapi.json");

/**
 * Chay mot lenh con (child process) va dung script neu lenh that bai.
 *
 * @param {string} command - Ten lenh can chay (vd: "dotnet").
 * @param {string[]} args - Danh sach tham so truyen cho lenh.
 * @returns {void} Khong tra ve. Neu loi se in loi va exit process.
 */
function run(command, args) {
  const result = spawnSync(command, args, {
    stdio: "inherit",
    shell: process.platform === "win32",
  });
  if (result.error) {
    console.error(result.error.message);
    process.exit(1);
  }
  if (result.status !== 0) {
    process.exit(result.status ?? 1);
  }
}

// Build truoc de dam bao spec phan anh dung code hien tai.
run("dotnet", ["build", project, "-c", "Debug", "--nologo"]);
// Xuat OpenAPI document ten "v1" (khop ten document dang cau hinh trong API).
run("dotnet", ["swagger", "tofile", "--output", output, assembly, "v1"]);

// Chuan hoa newline cuoi file cho phu hop quy uoc format cua repo.
const content = readFileSync(output, "utf8").replace(/\s*$/, "\n");
writeFileSync(output, content);

console.log(`Da export OpenAPI: ${output}`);
