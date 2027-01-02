# Agent Guidelines

## Git operations

- Never run `git commit`, `git commit --amend`, `git rebase`, `git reset` that moves HEAD, `git push`, or any other command that creates or rewrites history unless the user explicitly requests that exact action in the current message.
- A request for a commit message ("daj commita", "chcę commita", "give me a commit") means provide the message only. It is not permission to run `git commit`. Run `git commit` only when the user explicitly tells you to execute that exact command in the current message.
- Do not stage, unstage, or otherwise modify the index unless the user explicitly asks.
- Permission for one git action never extends to another action, another file, or a later step; ask again every time.
- If a git command fails, report the error and stop. Do not retry with different flags, `--no-verify`, `--force`, or a rewritten command.
- Never force-push or rewrite history that has already been pushed.

## Commit messages

- Use Conventional Commits: `<type>(<issue>): <subject>`.
- Use the issue number in parentheses as the scope, e.g. `feat(116): audit all locations`.
  Use a descriptive scope only when the commit is not tied to an issue (e.g. `chore(release)`).
- Allowed types: `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`, `revert`, `style`, `test`.
- Keep the header at most **72 characters**. Type and scope are lowercase; the subject starts lowercase and has no trailing period. Keep acronyms and product names as-is.
- Leave one blank line after the header. Write the body as `- ` bullet points, not prose paragraphs.
- Keep every body and footer line at most **100 characters**. Wrap long bullets instead of exceeding the limit.
- Describe changes from the player's or application user's perspective.
- Focus on what was added, changed or fixed, not on internal implementation details.
- Mention technical details only when they are needed to understand user-facing behavior.
- Keep each bullet concise and outcome-focused.
- `tooling/commitlint.config.cjs` and `@commitlint/config-conventional` enforce these rules.

## GitHub

- Board: **Open Waters Board** (project `6`, owner `Mkbewe`)
  - https://github.com/users/Mkbewe/projects/6
- Repository: `Mkbewe/valheim-open-waters`
- List board items: `gh project item-list 6 --owner Mkbewe --limit 100 --format json`
- Issue details: `gh issue view <number> -R Mkbewe/valheim-open-waters`
- Create issue: `gh issue create -R Mkbewe/valheim-open-waters`
- `gh` is installed and authenticated (account `Mkbewe`)
- Issue titles, descriptions, and repository documentation default to English; use
  another language only when the user specifies it
- Statuses: Backlog -> ToDo -> In progress -> Done (merged to `main`) ->
  Released (shipped in a release)
- Never delete an issue that is on the board; close it instead. If an issue must be
  deleted, remove its project item first, or GitHub leaves an invisible redacted
  item that inflates column counts.
- Every issue carries exactly one `area:*` label (`area:generator`, `area:map`,
  `area:ui`, `area:network`, `area:tooling`, `area:docs`) and one type label
  (`enhancement`, `bug`, `refactor`, `chore`, `documentation`, `perf`, `test`,
  `ci`)
- The board tracks issues; pull requests are not added as separate cards.
- New issues are added to the board automatically by the **Auto-add to project**
  workflow

## Releases

- A version bump and player-facing documentation changes are part of the release
  work, not a follow-up. Finish them before tagging or publishing a release.
- Before a release, bump `package.json` and `manifest.json`, update both
  changelogs, and update the Thunderstore and Nexus sources, including the Nexus
  description when config or player-facing behavior changed.
- Do not leave version or documentation work as a mental note for later. Create
  or update a release checklist/issue and complete it in the release branch.
- Run `npm run docs:nexus`, `npm run docs:nexus:check`,
  `npm run docs:thunderstore:check` and the full test suite before tagging.
- Treat stale release docs as a release blocker, not as optional cleanup.
