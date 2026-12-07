#!/usr/bin/env node
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';

const repoRoot = process.cwd();
const storeChangelogPath = path.join(repoRoot, 'docs', 'thunderstore', 'CHANGELOG.md');
const descriptionPath = path.join(repoRoot, 'docs', 'nexus', 'DESCRIPTION.bbcode');
const outputPath = path.join(repoRoot, 'docs', 'nexus', 'CHANGELOG.txt');
const imagesDir = path.join(repoRoot, 'docs', 'images');
const checkOnly = process.argv.includes('--check');

const VERSION_RE = /^##\s+([0-9]+\.[0-9]+\.[0-9]+)(?:\s+\((\d{4}-\d{2}-\d{2})\))?\s*$/;

const SUMMARY_OVERRIDES = new Map([
  ['0.3.0', 'Land reduction reworked; Few retuned; mountain locations and starting island fixed; Small island option added.'],
  ['0.2.1', 'World settings matched by UID; Steam Cloud sidecar; LocalSidecarFallback; clearer hosted-world setup.'],
  ['0.2.0', 'Host settings sync; clients without the mod rejected; vanilla hosts stay vanilla.'],
  ['0.1.2', 'Thunderstore screenshots and world examples; settings storage and seed-matching docs.'],
  ['0.1.1', 'Settings frozen per world; local settings storage; damaged-settings error; mountains excluded from the biome limit.'],
  ['0.1.0', 'First alpha; Few/Medium presets; starting-island options; New World preview; per-world settings.'],
]);

function normalizeNewlines(text) {
  return text.replace(/\r\n/g, '\n');
}

function fail(message) {
  console.error(`docs-nexus: ${message}`);
  process.exit(1);
}

function read(file) {
  if (!existsSync(file)) {
    fail(`missing ${path.relative(repoRoot, file)}`);
  }
  return readFileSync(file, 'utf8');
}

function stripMarkdown(text) {
  return text
    .replace(/\[([^\]]+)\]\([^)]*\)/g, '$1')
    .replace(/\*\*([^*]+)\*\*/g, '$1')
    .replace(/`([^`]+)`/g, '$1')
    .replace(/\s+/g, ' ')
    .trim();
}

function formatChange(category, bullet) {
  let text = stripMarkdown(bullet);
  if (category === 'Fixed') {
    text = text.replace(/^Fixed\s+/i, '');
  } else if (category === 'Added') {
    text = text.replace(/^New\s+/i, '');
  } else if (category === 'Changed') {
    text = text.replace(/^Changed\s+/i, '');
  }
  return `${category} - ${text.charAt(0).toUpperCase()}${text.slice(1)}`;
}

function categoryFor(sectionTitle, bullet) {
  if (/breaking/i.test(sectionTitle)) {
    return 'Breaking';
  }

  const text = stripMarkdown(bullet);
  const label = text.split(':')[0].trim();

  if (/^fixed\b/i.test(label) || /^settings\b/i.test(label)) {
    return 'Fixed';
  }
  if (/^(new|added|nexus mods|steam cloud|location audit|local sidecar)\b/i.test(label)) {
    return 'Added';
  }
  if (/^(docs|documented|updated the thunderstore)\b/i.test(label)) {
    return 'Docs';
  }
  if (/^(changed|retuned|updated|starting island|vanilla|few|medium|hosted worlds|old \d)/i.test(label)) {
    return 'Changed';
  }
  return 'Changed';
}

function parseStoreChangelog(text) {
  const versions = [];
  let current = null;
  let section = null;

  for (const rawLine of text.split(/\r?\n/)) {
    const line = rawLine.trim();
    if (!line) {
      continue;
    }

    const versionMatch = VERSION_RE.exec(line);
    if (versionMatch) {
      if (!versionMatch[2]) {
        fail(
          `docs/thunderstore/CHANGELOG.md has no date for ${versionMatch[1]}. ` +
            'Use "## <version> (YYYY-MM-DD)".'
        );
      }
      current = {
        version: versionMatch[1],
        date: versionMatch[2],
        sections: [],
      };
      versions.push(current);
      section = null;
      continue;
    }

    if (!current) {
      continue;
    }

    const sectionMatch = /^###\s+(.+)$/.exec(line);
    if (sectionMatch) {
      section = { title: sectionMatch[1].trim(), bullets: [] };
      current.sections.push(section);
      continue;
    }

    const bulletMatch = /^-\s+(.+)$/.exec(line);
    if (bulletMatch) {
      if (!section) {
        section = { title: 'Changes', bullets: [] };
        current.sections.push(section);
      }
      section.bullets.push(bulletMatch[1].trim());
    }
  }

  if (versions.length === 0) {
    fail('docs/thunderstore/CHANGELOG.md contains no version sections');
  }

  return versions;
}

function summarize(version) {
  const override = SUMMARY_OVERRIDES.get(version.version);
  if (override) {
    return override;
  }

  const changes = version.sections.find((section) => /changes/i.test(section.title));
  const first = (changes || version.sections[0])?.bullets?.[0];
  if (!first) {
    return 'See the full changelog for details.';
  }

  let text = stripMarkdown(first);
  if (text.length > 150) {
    text = `${text.slice(0, 147).trimEnd()}...`;
  }
  return text;
}

function buildChangelog(versions) {
  const latest = versions[0];
  const older = versions.slice(1);
  const lines = [];

  lines.push(`Released: ${latest.date}`);
  lines.push('');

  for (const section of latest.sections) {
    for (const bullet of section.bullets) {
      lines.push(formatChange(categoryFor(section.title, bullet), bullet));
    }
  }

  if (older.length > 0) {
    lines.push('');
    for (const version of older) {
      const date = version.date ? ` (${version.date})` : '';
      lines.push(`${version.version}${date}: ${summarize(version)}`);
    }
  }

  lines.push('');
  lines.push(
    'Full changelog: https://github.com/Mkbewe/valheim-open-waters/blob/main/docs/thunderstore/CHANGELOG.md'
  );

  return `${lines.join('\n')}\n`;
}

function validateDescription(text) {
  const errors = [];
  const warnings = [];
  const imageUrls = [...text.matchAll(/\[img\]([^\[]+)\[\/img\]/g)].map((match) => match[1].trim());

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

  for (const tag of ['b', 'i', 'list', 'url', 'img', 'center', 'size']) {
    const open = (text.match(new RegExp(`\\[${tag}(?:\\]|=)`, 'g')) || []).length;
    const close = (text.match(new RegExp(`\\[/${tag}\\]`, 'g')) || []).length;
    if (open !== close) {
      errors.push(`unbalanced [${tag}]: ${open} open, ${close} close`);
    }
  }

  if (text.includes('[hr]')) {
    errors.push('use [line] instead of [hr]');
  }
  if (/\*\*|^#{1,6}\s|^\|/m.test(text)) {
    errors.push('description contains Markdown artifacts');
  }

  for (const required of [
    '[b][size=5]Requirements[/size][/b]',
    '[b][size=5]How to use[/size][/b]',
    '[b][size=5]Links[/size][/b]',
    'nexusmods.com/valheim/mods/5104',
  ]) {
    if (!text.includes(required)) {
      errors.push(`missing section or link: ${required}`);
    }
  }

  const referenced = new Set(
    imageUrls
      .map((url) => {
        const marker = '/docs/images/';
        const index = url.indexOf(marker);
        return index === -1 ? null : url.slice(index + marker.length).split(/[?#]/)[0];
      })
      .filter(Boolean)
  );

  for (const file of readdirSync(imagesDir)) {
    if (/\.(png|jpe?g|webp)$/i.test(file) && !referenced.has(file)) {
      warnings.push(`docs/images/${file} is not used in the description`);
    }
  }

  return { errors, warnings };
}

const versions = parseStoreChangelog(read(storeChangelogPath));
const generated = buildChangelog(versions);
const description = read(descriptionPath);
const validation = validateDescription(description);

for (const warning of validation.warnings) {
  console.warn(`docs-nexus: warning: ${warning}`);
}
for (const error of validation.errors) {
  console.error(`docs-nexus: error: ${error}`);
}

if (validation.errors.length > 0) {
  process.exit(1);
}

if (checkOnly) {
  const current = existsSync(outputPath) ? readFileSync(outputPath, 'utf8') : '';
  if (normalizeNewlines(current) !== normalizeNewlines(generated)) {
    console.error('docs-nexus: docs/nexus/CHANGELOG.txt is out of date');
    process.exit(1);
  }
  console.log('docs-nexus: changelog is up to date');
  process.exit(0);
}

writeFileSync(outputPath, generated);
console.log(`docs-nexus: wrote ${path.relative(repoRoot, outputPath)}`);
console.log(`docs-nexus: description validation passed (${validation.warnings.length} warning(s))`);
