# Release Notes Policy

Every release tag must include a matching versioned Markdown file before the
tag is created:

- MouseMaster releases: `release-notes/<tag>.md`
- Configurator releases: `configurator/release-notes/<tag>.md`

The corresponding GitHub Actions workflow validates the file and publishes it
as the release body. A release cannot be created when the file is missing,
short, or missing a required section.

Each release note must explain all user-visible changes, compatibility and
migration behavior, verification results, exact assets, and known
limitations. The required sections are:

```text
## Highlights
## Compatibility and Migration
## Verification
## Release Assets
```

Use `TEMPLATE.md` in the relevant notes directory as the starting point. The
versioned notes file must be committed before its release tag is pushed.
