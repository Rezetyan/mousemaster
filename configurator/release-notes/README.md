# Configurator Release Notes

Every `configurator-v<major>.<minor>.<patch>` tag must include a matching
`configurator/release-notes/configurator-v<version>.md` file before the tag is
created. The release workflow validates that file and publishes it as the
GitHub Release body.

Each release note must explain, in user-facing language:

- the release summary and all notable changes;
- compatibility, migration, and configuration behavior;
- verification performed and its results;
- the exact release assets and any known limitations.

Required headings are:

```text
## Highlights
## Compatibility and Migration
## Verification
## Release Assets
```

Use `TEMPLATE.md` as the starting structure. Do not create a release tag until
the versioned notes file is committed on the tag's source commit.
