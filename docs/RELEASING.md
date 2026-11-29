# Releasing Elminal

`Terminal.Gui.Elminal` is the NuGet package ID for this fork of `Terminal.Gui.Elmish`. It is published to
**nuget.org** under that ID (never the original author's `Terminal.Gui.Elmish`), mirrored to
**GitHub Packages**, and accompanied by a **GitHub release** plus a `v<version>` tag.

Releases are produced by [`.github/workflows/release.yml`](../.github/workflows/release.yml).

## Package identity

| Field | Value |
|---|---|
| Package ID | `Terminal.Gui.Elminal` |
| Assembly / namespace | `Terminal.Gui.Elminal` (kept for API compatibility) |
| License | MIT |

The package ID is declared once in
`src/Terminal.Gui.Elminal/Terminal.Gui.Elminal.fsproj` (`<PackageId>`). The release workflow
verifies the produced `.nuspec` contains `<id>Terminal.Gui.Elminal</id>` before publishing.

## What "pre-release" means here

There are two independent knobs:

| Level | Controlled by | Effect |
|---|---|---|
| NuGet package | the version **suffix** (`-preview`, `-alpha`, …) | NuGet treats it as a prerelease; installing requires `dotnet add package Terminal.Gui.Elminal --prerelease` |
| GitHub release | the workflow's `prerelease` input, or inferred from the suffix | shows the **Pre-release** badge and is not offered as "Latest" |

For a *stable* release use a hyphen-free version (e.g. `3.0.0`): NuGet publishes it as stable
and the workflow omits the GitHub pre-release flag.

## Option 1 — trigger from GitHub (no local tagging)

1. **One-time:** make sure `release.yml` is present on the repository's **default branch**
   (merge it there). GitHub only lists a `workflow_dispatch` workflow once it exists on the
   default branch. The run itself can use any branch you pick in the dropdown.
2. Make sure the branch you want to release is pushed and CI is green (`build-and-test`).
3. Open **Actions → Release → Run workflow**, choose the branch, and enter the version
   (e.g. `3.0.0`). Run it.
4. The workflow creates the `v<version>` tag at the selected commit, publishes to nuget.org
   and GitHub Packages, and opens the GitHub release with the `.nupkg` attached.

No local `git tag` needed. (You can also start it from a terminal with
`gh workflow run release.yml -f version=3.0.0`, but the tag is still created by GitHub, not
locally.)

## Option 2 — push a tag

If a tag is created by other means (external tooling, API), pushing a `v*` tag triggers the
same workflow:

```bash
git tag v3.0.0
git push origin v3.0.0
```

## Manual fallback (offline)

The workflow uses Trusted Publishing (OIDC), which is CI-only. For a manual push, create a
normal nuget.org API key scoped to `Terminal.Gui.Elminal` and use it directly:

```bash
rm -rf artifacts
dotnet pack src/Terminal.Gui.Elminal/Terminal.Gui.Elminal.fsproj -c Release -o artifacts

dotnet nuget push "artifacts/*.nupkg" \
  --source "https://api.nuget.org/v3/index.json" \
  --api-key "$NUGET_API_KEY"

gh release create v3.0.0 artifacts/*.nupkg \
  --title "3.0.0" --notes-file RELEASE_NOTES.md
```

## Documentation site

The MkDocs Material site under `docs/` is built and deployed to GitHub Pages by
[`.github/workflows/docs.yml`](../.github/workflows/docs.yml) on every push to `master` that
touches `docs/**`, `README.md`, or the workflow file itself. The published URL is
<https://amine-mejaouel.github.io/Terminal.Gui.Elminal/>.

To preview locally:

```bash
pip install 'mkdocs-material==9.*'
cd docs
mkdocs serve
```

## Consuming from GitHub Packages (optional mirror)

GitHub Packages is private; consumers need a token with `read:packages`:

```bash
dotnet nuget add source "https://nuget.pkg.github.com/amine-mejaouel/index.json" \
  --name amine-mejaouel --username amine-mejaouel --password "$GH_PAT" \
  --store-password-in-clear-text

dotnet add package Terminal.Gui.Elminal --version 3.0.0
```

## Repository settings

- **Actions → General → Workflow permissions** must allow the token used by the workflow to
  create releases and publish packages. The workflow requests `contents: write`,
  `packages: write`, and `id-token: write` (the last is required for OIDC).
- Configure **Trusted Publishing** on nuget.org
  (username → **Trusted Publishing** → add a policy):
  Repository Owner `amine-mejaouel`, Repository `Terminal.Gui.Elminal`, Workflow File
  `release.yml`, environment empty. Add repository variable **`NUGET_USER`** set to your
  nuget.org username. No long-lived API key secret is stored.
- **Settings → Pages → Source** must be **GitHub Actions**. The docs workflow enables this
  automatically on its first run.

## Release checklist

- [ ] `dotnet build Terminal.Gui.Elminal.sln` is green and the tests pass.
- [ ] `PackageProjectUrl` / `RepositoryUrl` in
      `src/Terminal.Gui.Elminal/Terminal.Gui.Elminal.fsproj` point at
      `https://github.com/amine-mejaouel/Terminal.Gui.Elminal`.
- [ ] Version is valid and does not collide with an existing tag.
- [ ] `RELEASE_NOTES.md` updated for the release.
- [ ] `docs/` build passes (`mkdocs build --strict`).
