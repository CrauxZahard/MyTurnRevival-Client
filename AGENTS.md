# Working branch

Always work on the `dev` branch in this repository.

- At the start of every session, check the current branch (`git branch --show-current`).
- If you are not on `dev`, switch to it (`git checkout dev`) before making any changes.
  - If there are uncommitted changes on another branch, do not discard or stash them
    without asking the user first.
- Never commit directly to `main`. All work goes on `dev` and is pushed to `origin/dev`.
- `main` is kept in sync with `upstream/main` (`Eclip5eLP/MyTurnRevival-Client`);
  merge/update `dev` from `main` when needed, rather than working on `main`.
- Only work on a different branch if the user explicitly asks for it in that conversation.

Remotes:

- `origin`   — `https://github.com/CrauxZahard/MyTurnRevival-Client.git`
- `upstream` — `https://github.com/Eclip5eLP/MyTurnRevival-Client.git`
