// Export OpenAPI sinh tu code (Swashbuckle) ra api-contract/openapi.json.
// Chay: node scripts/export-openapi.mjs
// Yeu cau: .NET SDK 8 va da chay `dotnet tool restore`.

import { spawnSync } from "node:child_process";
import { readFileSync, writeFileSync } from "node:fs";
import { resolve } from "node:path";

const project = resolve("src/RecreateTheWorld.Api/RecreateTheWorld.Api.csproj");
const assembly = resolve(
  "src/RecreateTheWorld.Api/bin/Debug/net8.0/RecreateTheWorld.Api.dll",
);
const output = resolve("api-contract/openapi.json");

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

run("dotnet", ["build", project, "-c", "Debug", "--nologo"]);
run("dotnet", ["swagger", "tofile", "--output", output, assembly, "v1"]);

// Swashbuckle khong them newline cuoi file; check-format cua repo yeu cau co.
const content = readFileSync(output, "utf8").replace(/\s*$/, "\n");
writeFileSync(output, content);

console.log(`Da export OpenAPI: ${output}`);
