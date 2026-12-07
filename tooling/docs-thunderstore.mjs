#!/usr/bin/env node
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';

const repoRoot = process.cwd();
const packagePath = path.join(repoRoot, 'package.json');
const readmePath = path.join(repoRoot, 'docs', 'thunderstore', 'README.md');
const changelogPath = path.join(repoRoot, 'docs', 'thunderstore', 'CHANGELOG.md');
const imagesDir = path.join(repoRoot, 'docs', 'images');
const checkOnly = process.argv.includes('--check');

function fail(message) {
  console.error(`docs-thunderstore: ${message}`);
  process.exit(1);
}

function read(file) {
  if (!existsSync(file)) {
    fail(`missing ${path.relative(repoRoot, file)}`);
  }
  return readFileSync(file, 'utf8');
}

const packageJson = JSON.parse(read(packagePath));
if (!packageJson.version) {
  fail('package.json has no version');
}

const readme = read(readmePath);
const changelog = read(changelogPath);
const errors = [];

const version = packageJson.version;
const escapedVersion = version.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
if (!new RegExp(`^##\\s+${escapedVersion}\\s+\\(\\d{4}-\\d{2}-\\d{2}\\)`, 'm').test(changelog)) {
  errors.push(`docs/thunderstore/CHANGELOG.md has no dated section for ${version}`);
}

for (const required of [
  'https://www.nexusmods.com/valheim/mods/5104',
  'https://thunderstore.io/c/valheim/p/MkbewePP/OpenWaters/',
  'docs/thunderstore/CHANGELOG.md',
]) {
  if (!readme.includes(required)) {
    errors.push(`README is missing ${required}`);
  }
}

if (/early[\s-]alpha/i.test(readme)) {
  errors.push('README still says early alpha');
}

const imageUrls = [
  ...readme.matchAll(/!\[[^\]]*\]\(([^)]+)\)/g),
  ...readme.matchAll(/<img[^>]+src="([^"]+)"/g),
].map((match) => match[1].trim());

for (const url of imageUrls) {
  const marker = '/docs/images/';
  const index = url.indexOf(marker);
  if (index === -1) {
    continue;
  }
  const fileName = url.slice(index + marker.length).split(/[?#]/)[0];
  if (!existsSync(path.join(imagesDir, fileName))) {
    errors.push(`image does not exist: ${fileName}`);
  }
}

for (const error of errors) {
  console.error(`docs-thunderstore: error: ${error}`);
}

if (errors.length > 0) {
  process.exit(1);
}

console.log(`docs-thunderstore: docs are valid for ${version}`);
if (checkOnly) {
  console.log('docs-thunderstore: check passed');
} else {
  console.log('docs-thunderstore: ready to publish');
}
