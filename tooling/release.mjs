#!/usr/bin/env node
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { createInterface } from 'node:readline/promises';
import { stdin, stdout } from 'node:process';

const RELEASE_TYPES = ['patch', 'minor', 'major'];
const repoRoot = process.cwd();
const args = process.argv.slice(2);
const dryRun = args.includes('--dry-run');
const assumeYes = args.includes('--yes');
const requestedType = args.find((argument) => !argument.startsWith('--'));

if (requestedType && !RELEASE_TYPES.includes(requestedType)) {
  console.error(`Unknown release type "${requestedType}". Use patch, minor or major.`);
  process.exit(1);
}

const packagePath = path.join(repoRoot, 'package.json');
const packageLockPath = path.join(repoRoot, 'package-lock.json');
const manifestPath = path.join(repoRoot, 'manifest.json');
const pluginPath = path.join(repoRoot, 'src', 'OpenWaters', 'Plugin.cs');
const readmePath = path.join(repoRoot, 'README.md');
const storeChangelogPath = path.join(repoRoot, 'docs', 'thunderstore', 'CHANGELOG.md');
const releaseItPath = path.join(repoRoot, 'node_modules', 'release-it', 'bin', 'release-it.js');
const buildScriptPath = path.join(repoRoot, 'tooling', 'build-thunderstore.ps1');
const buildNexusScriptPath = path.join(repoRoot, 'tooling', 'build-nexus.ps1');
const nexusDocsPath = path.join(repoRoot, 'tooling', 'docs-nexus.mjs');
const thunderstoreDocsPath = path.join(repoRoot, 'tooling', 'docs-thunderstore.mjs');
const testProjectPath = path.join(repoRoot, 'tests', 'OpenWaters.Core.Tests', 'OpenWaters.Core.Tests.csproj');
const dotnetPath = process.env.USERPROFILE
  ? path.join(process.env.USERPROFILE, '.dotnet', 'dotnet.exe')
  : 'dotnet';
const releaseDir = path.join(repoRoot, 'release');
const nexusDir = path.join(repoRoot, 'release-nexus');

function capture(command, commandArgs, options = {}) {
  return execFileSync(command, commandArgs, {
    cwd: repoRoot,
    encoding: 'utf8',
    ...options,
  }).trim();
}

function run(command, commandArgs) {
  execFileSync(command, commandArgs, {
    cwd: repoRoot,
    stdio: 'inherit',
  });
}

function fail(message) {
  console.error(message);
  process.exit(1);
}

function powershellScriptArgs(scriptPath, extra = []) {
  const args = ['-NoProfile'];
  if (process.platform === 'win32') {
    args.push('-ExecutionPolicy', 'Bypass');
  }
  return [...args, '-File', scriptPath, ...extra];
}

function assertStoreChangelog(version) {
  if (!existsSync(storeChangelogPath)) {
    fail('docs/thunderstore/CHANGELOG.md not found.');
  }

  const text = readFileSync(storeChangelogPath, 'utf8');
  const escapedVersion = version.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  if (!new RegExp(`^##\\s+${escapedVersion}(?:\\s|$)`, 'm').test(text)) {
    fail(
      `docs/thunderstore/CHANGELOG.md has no section for ${version}. ` +
        'Add a player-facing entry and commit it before releasing.'
    );
  }
}

function incrementVersion(version, releaseType) {
  const match = /^(\d+)\.(\d+)\.(\d+)$/.exec(version);
  if (!match) {
    fail(`Unsupported package version "${version}".`);
  }

  const [major, minor, patch] = match.slice(1).map(Number);
  if (releaseType === 'major') {
    return `${major + 1}.0.0`;
  }
  if (releaseType === 'minor') {
    return `${major}.${minor + 1}.0`;
  }
  return `${major}.${minor}.${patch + 1}`;
}

function detectReleaseType(commits, currentVersion) {
  const breaking = /^BREAKING[ -]CHANGE:/m.test(commits) || /^[a-z]+(\([^)]*\))?!:/m.test(commits);
  if (breaking) {
    return currentVersion.startsWith('0.') ? 'minor' : 'major';
  }

  return /^feat(\([^)]*\))?:/m.test(commits) ? 'minor' : 'patch';
}

function replaceRequired(filePath, pattern, replacement, description) {
  const content = readFileSync(filePath, 'utf8');
  const updated = content.replace(pattern, replacement);
  if (updated === content) {
    fail(`Could not update ${description}.`);
  }
  writeFileSync(filePath, updated, 'utf8');
}

function syncVersions(version) {
  replaceRequired(
    manifestPath,
    /"version_number"\s*:\s*"[^"]+"/,
    `"version_number": "${version}"`,
    'manifest.json'
  );
  replaceRequired(
    pluginPath,
    /(PluginVersion\s*=\s*")[^"]+(")/,
    `$1${version}$2`,
    'Plugin.cs'
  );
  replaceRequired(readmePath, /(- Version:\s*`)[^`]+(`)/, `$1${version}$2`, 'README.md');

  const lockFile = JSON.parse(readFileSync(packageLockPath, 'utf8'));
  const rootPackage = lockFile.packages && lockFile.packages[''];
  if (lockFile.version !== version || (rootPackage && rootPackage.version !== version)) {
    lockFile.version = version;
    if (rootPackage) {
      rootPackage.version = version;
    }
    writeFileSync(packageLockPath, `${JSON.stringify(lockFile, null, 2)}\n`, 'utf8');
  }
}

if (!existsSync(releaseItPath)) {
  fail('release-it is not installed. Run npm install first.');
}

const packageJson = JSON.parse(readFileSync(packagePath, 'utf8'));
const currentVersion = packageJson.version;

let baseTag = '';
try {
  baseTag = capture('git', ['describe', '--tags', '--abbrev=0', '--match', 'v*'], {
    stdio: ['ignore', 'pipe', 'ignore'],
  });
} catch {
  console.warn('No v* tag found; the first changelog will include the full history.');
}

const range = baseTag ? `${baseTag}..HEAD` : 'HEAD';
const commits = capture('git', ['log', '--format=%B', range]);
if (!commits) {
  fail(`No commits found since ${baseTag || 'the repository root'}.`);
}

const releaseType = requestedType ?? detectReleaseType(commits, currentVersion);
const nextVersion = incrementVersion(currentVersion, releaseType);
const releaseBranch = `release/v${nextVersion}`;

console.log(`${requestedType ? 'Requested' : 'Detected'} release type: ${releaseType}`);
console.log(`Version: ${currentVersion} -> ${nextVersion}`);
console.log(`Branch: ${releaseBranch}`);

assertStoreChangelog(nextVersion);

if (dryRun) {
  console.log('Dry run; no files, commits, tags or branches changed.');
  process.exit(0);
}

if (capture('git', ['status', '--porcelain'])) {
  fail('Working tree is not clean. Commit or stash changes before releasing.');
}

const branch = capture('git', ['branch', '--show-current']);
if (branch !== 'main') {
  fail(`Releases must be started from main, current branch is "${branch}".`);
}

if (!assumeYes) {
  if (!stdin.isTTY) {
    fail('Confirmation requires a terminal. Use --yes for non-interactive runs.');
  }
  const readline = createInterface({ input: stdin, output: stdout });
  const answer = (await readline.question('Continue? [y/N] ')).trim().toLowerCase();
  readline.close();
  if (!['y', 'yes', 'tak'].includes(answer)) {
    console.log('Cancelled.');
    process.exit(0);
  }
}

if (capture('git', ['branch', '--list', releaseBranch])) {
  fail(`Branch ${releaseBranch} already exists.`);
}

console.log('Running core tests...');
try {
  run(dotnetPath, [
    'test', testProjectPath, '--nologo', '--verbosity', 'minimal',
  ]);
} catch {
  fail('Core tests failed; the release branch was not created.');
}

run('git', ['switch', '-c', releaseBranch]);

try {
  run(process.execPath, [
    releaseItPath,
    nextVersion,
    '--ci',
    '--config',
    'tooling/release-it.config.mjs',
  ]);
} catch {
  fail(`release-it failed. Branch ${releaseBranch} was left in place for inspection.`);
}

syncVersions(nextVersion);

console.log('Validating platform docs...');
try {
  run(process.execPath, [nexusDocsPath, '--check']);
  run(process.execPath, [thunderstoreDocsPath, '--check']);
} catch {
  fail(`Platform docs validation failed. Branch ${releaseBranch} was left in place for inspection.`);
}

const powershell = process.platform === 'win32' ? 'powershell' : 'pwsh';
const powershellArgs = powershellScriptArgs(
  buildScriptPath, ['-OutputDir', 'release']);

try {
  run(powershell, powershellArgs);
} catch {
  fail(`Release build failed. Branch ${releaseBranch} was left in place for inspection.`);
}

const packageZip = path.join(releaseDir, `MkbewePP-OpenWaters-${nextVersion}.zip`);
if (!existsSync(packageZip)) {
  fail(`Release ZIP not found at ${packageZip}.`);
}

try {
  run(powershell, powershellScriptArgs(
    buildNexusScriptPath, ['-OutputDir', 'release-nexus']));
} catch {
  fail(`Nexus build failed. Branch ${releaseBranch} was left in place for inspection.`);
}

const nexusZip = path.join(nexusDir, `OpenWaters-${nextVersion}-nexus.zip`);
if (!existsSync(nexusZip)) {
  fail(`Nexus ZIP not found at ${nexusZip}.`);
}

const files = [
  'package.json',
  'package-lock.json',
  'manifest.json',
  'CHANGELOG.md',
  'src/OpenWaters/Plugin.cs',
  'README.md',
  'docs/thunderstore/CHANGELOG.md',
  path.relative(repoRoot, packageZip).replaceAll('\\', '/'),
  path.relative(repoRoot, nexusZip).replaceAll('\\', '/'),
].filter((file) => existsSync(path.join(repoRoot, file)));

run('git', ['add', ...files]);

if (!capture('git', ['diff', '--cached', '--name-only'])) {
  fail('No release changes were staged.');
}

run('git', ['commit', '-m', `chore(release): v${nextVersion}`]);

console.log('');
console.log(`Created ${releaseBranch} with chore(release): v${nextVersion}.`);
console.log(`Included Thunderstore ZIP: ${path.relative(repoRoot, packageZip)}`);
console.log(`Included Nexus ZIP: ${path.relative(repoRoot, nexusZip)} (upload to Nexus Mods manually)`);
console.log('No tag or push was created.');
console.log(`Next: git push -u origin ${releaseBranch}`);
console.log('After merge, run the Publish Release workflow manually and type "release" to confirm.');
