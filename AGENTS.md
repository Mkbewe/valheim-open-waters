# Agent Guidelines

## Git operations

- Never run `git commit`, `git commit --amend`, `git rebase`, `git reset` that moves HEAD, `git push`, or any other command that creates or rewrites history unless the user explicitly requests that exact action in the current message.
- Do not stage, unstage, or otherwise modify the index unless the user explicitly asks.
- Permission for one git action never extends to another action, another file, or a later step; ask again every time.
- If a git command fails, report the error and stop. Do not retry with different flags, `--no-verify`, `--force`, or a rewritten command.
- Never force-push or rewrite history that has already been pushed.

## Commit messages

- Use Conventional Commits.
- Write the body as bullet points, not prose paragraphs.
- Describe changes from the player's or application user's perspective.
- Focus on what was added, changed or fixed, not on internal implementation details.
- Mention technical details only when they are needed to understand user-facing behavior.
- Keep each bullet concise and outcome-focused.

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
