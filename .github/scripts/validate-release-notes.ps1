param(
    [Parameter(Mandatory = $true)]
    [string] $ReleaseTag,

    [Parameter(Mandatory = $true)]
    [string] $NotesDirectory,

    [string] $TagPattern = '^[A-Za-z0-9][A-Za-z0-9._-]*$'
)

$ErrorActionPreference = 'Stop'

if ($ReleaseTag -notmatch $TagPattern) {
    throw "Release tag does not match the required pattern '$TagPattern': $ReleaseTag"
}

$notesPath = Join-Path $NotesDirectory ($ReleaseTag + '.md')
if (-not (Test-Path -LiteralPath $notesPath -PathType Leaf)) {
    throw "Missing complete release notes: $notesPath. Add them before creating the tag."
}

$notes = Get-Content -LiteralPath $notesPath -Raw
$requiredHeadings = @(
    '## Highlights',
    '## Compatibility and Migration',
    '## Verification',
    '## Release Assets'
)
$previousHeadingIndex = -1
foreach ($heading in $requiredHeadings) {
    $headingIndex = $notes.IndexOf($heading, [StringComparison]::OrdinalIgnoreCase)
    if ($headingIndex -lt 0) {
        throw "Release notes must contain the '$heading' section."
    }
    if ($headingIndex -le $previousHeadingIndex) {
        throw "Release notes sections are out of order: '$heading'."
    }
    $previousHeadingIndex = $headingIndex
}
if ($notes.Trim().Length -lt 1000) {
    throw 'Release notes are too short; include complete changes, compatibility, verification, and assets.'
}

if (-not [string]::IsNullOrWhiteSpace($env:GITHUB_ENV)) {
    "RELEASE_NOTES_PATH=$notesPath" |
        Out-File -FilePath $env:GITHUB_ENV -Append -Encoding utf8
}
Write-Output "Validated complete release notes: $notesPath ($($notes.Trim().Length) characters)"
