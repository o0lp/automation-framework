<#
.SYNOPSIS
  Checks (or regenerates) the generated API documentation and verifies relative links in the Markdown docs.

.DESCRIPTION
  Scans the public types and public/protected members of every production project and compares them with
  docs/api-reference-map.md (types) and docs/reference/*.md (members).

  Default mode (check): exits non-zero and lists every public type/member that is missing from, or no longer
  present in, the docs, and every relative Markdown link that does not resolve.
  -Update: rewrites the generated files from the current source, then runs the checks.

  No dependencies beyond PowerShell 5.1+ (or PowerShell 7).

.EXAMPLE
  pwsh ./scripts/check-docs.ps1            # verify
  pwsh ./scripts/check-docs.ps1 -Update    # regenerate after a public API change, then verify
#>
[CmdletBinding()]
param([switch]$Update)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
Set-Location $root

$packages = 'Upmc.Automation.Domain', 'Upmc.Automation.Playwright', 'Upmc.Automation.Selenium',
            'Upmc.Automation.Logins', 'Upmc.Automation.Api', 'Upmc.Automation.Framework.Settings'
$desc = @{
  'Upmc.Automation.Domain'             = 'Shared core: assertions, logging, retry, settings, extensions, mock data, Axe accessibility models.'
  'Upmc.Automation.Playwright'         = 'Playwright adapter: base test class, page base, auth-state cache, locator/page extensions.'
  'Upmc.Automation.Selenium'           = 'Selenium adapter: base test classes, driver factory, element and web control wrappers.'
  'Upmc.Automation.Logins'             = 'Reusable Selenium page objects for sign-in and Salesforce flows.'
  'Upmc.Automation.Api'                = 'HTTP API clients: authentication, Azure DevOps REST areas, and supporting models.'
  'Upmc.Automation.Framework.Settings' = 'Settings used for the framework''s own tests (internal, not a published NuGet package).'
}

$typeRx = '^(\s*)(?:\[[^\]]*\]\s*)*(public|internal|private|protected)?\s*(?:(?:static|sealed|abstract|partial|readonly|unsafe|new)\s+)*(class|interface|enum|record|struct|delegate\s+[^\s(]+(?:<[^>]*>)?)\s+(?:class\s+|struct\s+)?([A-Za-z_]\w*)'
$memRx = '^\s*(public|protected(?:\s+internal)?)\s+(?!class\b|interface\b|enum\b|record\b|struct\b|(?:static|sealed|abstract|partial|readonly)\s+(?:class|interface|record|struct)\b)'

function Get-SourceFiles([string]$package) {
  Get-ChildItem -Path (Join-Path $root $package) -Filter '*.cs' -Recurse -File |
    Where-Object { $_.FullName -notmatch '[\\/](obj|bin)[\\/]' } |
    ForEach-Object { $_.FullName.Substring($root.Length + 1).Replace('\', '/') } | Sort-Object
}

# Returns @{ Types = list of {Name;Kind;File;Summary;Dir}; Members = hashtable file -> list of blocks }
function Scan-Package([string]$package) {
  $types = New-Object System.Collections.ArrayList
  $fileBlocks = [ordered]@{}
  foreach ($f in (Get-SourceFiles $package)) {
    $lines = Get-Content -LiteralPath (Join-Path $root $f) -Encoding UTF8
    $stack = New-Object System.Collections.ArrayList
    $blocks = New-Object System.Collections.ArrayList
    for ($i = 0; $i -lt $lines.Count; $i++) {
      $ln = $lines[$i]
      if ($ln -match '^(\s*)extension\s*(<[^>]*>)?\s*\((.*)\)\s*$' -and $stack.Count -gt 0) {
        $ind = $Matches[1].Length; $recv = ($Matches[3] -replace '\s+', ' ').Trim()
        while ($stack.Count -gt 0 -and $stack[$stack.Count - 1].Indent -ge $ind) { $stack.RemoveAt($stack.Count - 1) }
        if ($stack.Count -gt 0) {
          $par = $stack[$stack.Count - 1]
          [void]$stack.Add(@{ Indent = $ind; Name = $par.Name; Kind = 'extension'; Public = $par.Public; Qn = $par.Qn })
          $pb = $blocks | Where-Object { $_.Name -eq $par.Qn } | Select-Object -First 1
          if ($pb -and $par.Public) { [void]$pb.Members.Add("// extension($recv)") }
        }
        continue
      }
      if ($ln -match $typeRx) {
        $ind = $Matches[1].Length; $mod = $Matches[2]; $kind = ($Matches[3] -replace '\s.*', ''); $name = $Matches[4]
        while ($stack.Count -gt 0 -and $stack[$stack.Count - 1].Indent -ge $ind) { $stack.RemoveAt($stack.Count - 1) }
        $parentPublic = ($stack.Count -eq 0) -or $stack[$stack.Count - 1].Public
        $isPub = ($mod -eq 'public') -and $parentPublic
        $qn = if ($stack.Count -gt 0) { (($stack | ForEach-Object { $_.Name }) -join '.') + ".$name" } else { $name }
        [void]$stack.Add(@{ Indent = $ind; Name = $name; Kind = $kind; Public = $isPub; Qn = $qn })
        if ($isPub) {
          $buf = @(); $k = $i - 1
          while ($k -ge 0 -and $lines[$k] -match '^\s*(///|\[)') { $buf = , $lines[$k] + $buf; $k-- }
          $text = ($buf | Where-Object { $_ -match '///' } | ForEach-Object { $_ -replace '^\s*///\s*', '' }) -join ' '
          $sum = ''
          if ($text -match '<summary>(.*?)</summary>') {
            $sum = (($Matches[1] -replace '<[^>]+>', '' -replace '\s+', ' ').Trim())
            if ($sum.Length -gt 140) { $sum = $sum.Substring(0, 137).TrimEnd() + '...' }
            $sum = $sum -replace '\|', '&#124;'
          }
          $dir = $f.Substring(0, $f.LastIndexOf('/'))
          [void]$types.Add([pscustomobject]@{ Name = $name; Kind = $kind; File = $f; Dir = $dir; Summary = $sum })
          $blk = @{ Name = $qn; Kind = $kind; Members = (New-Object System.Collections.ArrayList) }
          [void]$blocks.Add($blk)
        }
        continue
      }
      if ($stack.Count -eq 0) { continue }
      $top = $stack[$stack.Count - 1]
      if (-not $top.Public) { continue }
      $blk = $blocks | Where-Object { $_.Name -eq $top.Qn } | Select-Object -First 1
      if (-not $blk) { continue }
      $ind = ($ln -replace '^(\s*).*', '$1').Length
      if ($ind -gt $top.Indent + 4) { continue }
      if ($top.Kind -eq 'enum') {
        if ($ln -match '^\s*([A-Za-z_]\w*)\s*(=[^,]*)?,?\s*(//.*)?$' -and $ln -notmatch '^\s*(\[|//|///|\{|\})') { [void]$blk.Members.Add($Matches[1]) }
        continue
      }
      $isMem = $false
      if ($ln -match $memRx) { $isMem = $true }
      elseif ($top.Kind -eq 'interface' -and $ln -match '^\s{4,8}(?!//|\[|\{|\}|using)[\w<>\[\],\?\.\s]+\s+\w+(<[^>]+>)?\s*(\(|\{\s*get)') { $isMem = $true }
      if (-not $isMem) { continue }
      $sig = $ln.Trim(); $k = $i
      while ($sig -notmatch '(\)|;|\}|=>|\{)\s*(where .*)?$' -and $k -lt $i + 14 -and $k + 1 -lt $lines.Count) { $k++; $sig += ' ' + $lines[$k].Trim() }
      $sig = $sig -replace '\s*=>.*$', '' -replace '\s*\{\s*$', '' -replace '\s*\{\s*get.*$', ' { get; }' -replace ';\s*$', '' -replace '\s+', ' '
      [void]$blk.Members.Add($sig)
    }
    if ($blocks.Count -gt 0) { $fileBlocks[$f] = $blocks }
  }
  @{ Types = $types; Blocks = $fileBlocks }
}

function Build-Docs {
  $out = @{}
  $scans = @{}
  foreach ($p in $packages) { $scans[$p] = Scan-Package $p }

  $map = New-Object System.Text.StringBuilder
  [void]$map.AppendLine('# API reference map')
  [void]$map.AppendLine('')
  [void]$map.AppendLine('A source-linked index of every public type in the production projects. Links are relative to this file, so they resolve in the repository browser and on any branch. Use it to jump from a type name to its implementation. Member signatures are in the per-package files under [reference/](reference/); behavior detail lives in the XML doc comments in the linked source files.')
  [void]$map.AppendLine('')
  [void]$map.AppendLine('Scope: production projects only (test projects are excluded). Types are listed by folder; summaries are the first `<summary>` of each type where one exists, and types without one have no XML documentation yet.')
  [void]$map.AppendLine('')
  [void]$map.AppendLine('> **Generated file.** Do not edit by hand. After adding, renaming, moving, or removing a public type or member, run `pwsh ./scripts/check-docs.ps1 -Update` and commit the result. See [Maintaining the docs](maintaining-docs.md).')
  [void]$map.AppendLine('')
  [void]$map.AppendLine('## Packages')
  [void]$map.AppendLine('')
  foreach ($p in $packages) {
    $a = $p.ToLower().Replace('.', '')
    [void]$map.AppendLine("- [$p](#$a) - $($desc[$p]) ($($scans[$p].Types.Count) public types)")
  }
  [void]$map.AppendLine('')
  foreach ($p in $packages) {
    $rn = $p.Replace('Upmc.Automation.', '').ToLower()
    [void]$map.AppendLine("## $p")
    [void]$map.AppendLine('')
    [void]$map.AppendLine($desc[$p])
    [void]$map.AppendLine('')
    [void]$map.AppendLine("Every public and protected member of this package is listed in [reference/$rn.md](reference/$rn.md).")
    [void]$map.AppendLine('')
    foreach ($g in ($scans[$p].Types | Group-Object Dir | Sort-Object Name)) {
      $label = ($g.Name.Substring($p.Length)).TrimStart('/'); if (-not $label) { $label = '(root)' }
      [void]$map.AppendLine("### [$label](../$($g.Name))")
      [void]$map.AppendLine('')
      if ($p -eq 'Upmc.Automation.Api') {
        [void]$map.AppendLine((($g.Group | Sort-Object Name, File | ForEach-Object { "[``$($_.Name)``](../$($_.File))" }) -join ', '))
      } else {
        [void]$map.AppendLine('| Type | Kind | Summary |')
        [void]$map.AppendLine('|---|---|---|')
        foreach ($r in ($g.Group | Sort-Object Name, File)) { [void]$map.AppendLine("| [``$($r.Name)``](../$($r.File)) | $($r.Kind) | $($r.Summary) |") }
      }
      [void]$map.AppendLine('')
    }

    $sb = New-Object System.Text.StringBuilder
    [void]$sb.AppendLine("# $p - member reference")
    [void]$sb.AppendLine('')
    [void]$sb.AppendLine("Public and protected members of every public type in [$p](../../$p), grouped by source file. Back to the [API reference map](../api-reference-map.md). Generated by [check-docs.ps1](../../scripts/check-docs.ps1) from a text scan of the source (attributes, constraints, and bodies are trimmed); the source file is authoritative.")
    [void]$sb.AppendLine('')
    foreach ($f in $scans[$p].Blocks.Keys) {
      [void]$sb.AppendLine("## [$($f.Substring($p.Length + 1))](../../$f)")
      [void]$sb.AppendLine('')
      [void]$sb.AppendLine('```csharp')
      foreach ($b in $scans[$p].Blocks[$f]) {
        [void]$sb.AppendLine("// $($b.Kind) $($b.Name)")
        if ($b.Kind -eq 'enum') { if ($b.Members.Count) { [void]$sb.AppendLine(($b.Members -join ', ')) } }
        else { foreach ($m in $b.Members) { [void]$sb.AppendLine($m) } }
      }
      [void]$sb.AppendLine('```')
      [void]$sb.AppendLine('')
    }
    $out["docs/reference/$rn.md"] = $sb.ToString()
  }
  $out['docs/api-reference-map.md'] = $map.ToString()
  $out
}

function Normalize([string]$s) { ($s -replace "`r`n", "`n").TrimEnd() }

$failures = New-Object System.Collections.ArrayList
$generated = Build-Docs

if ($Update) {
  New-Item -ItemType Directory -Path (Join-Path $root 'docs/reference') -Force | Out-Null
  foreach ($k in $generated.Keys) {
    [IO.File]::WriteAllText((Join-Path $root $k), (Normalize $generated[$k]) + "`n", (New-Object Text.UTF8Encoding($false)))
    Write-Host "Updated $k"
  }
}

# 1. Public types and members present in the docs
foreach ($k in $generated.Keys) {
  $path = Join-Path $root $k
  if (-not (Test-Path $path)) { [void]$failures.Add("Missing generated doc: $k"); continue }
  $expected = (Normalize $generated[$k]) -split "`n"
  $actual = (Normalize (Get-Content -LiteralPath $path -Raw -Encoding UTF8)) -split "`n"
  $actualSet = [System.Collections.Generic.HashSet[string]]::new([string[]]$actual)
  $expectedSet = [System.Collections.Generic.HashSet[string]]::new([string[]]$expected)
  foreach ($l in $expected) {
    if ($l -and -not $actualSet.Contains($l) -and ($l -match '^(\| )?\[`' -or $l -match '^(public|protected)' -or $l -like '// *')) {
      [void]$failures.Add("Not documented in ${k}: $l")
    }
  }
  foreach ($l in $actual) {
    if ($l -and -not $expectedSet.Contains($l) -and ($l -match '^(\| )?\[`' -or $l -match '^(public|protected)' -or $l -like '// *')) {
      [void]$failures.Add("Stale entry in ${k} (no longer in source): $l")
    }
  }
}

# 2. Relative Markdown links resolve
$mdFiles = @(Get-Item (Join-Path $root 'README.md')) + @(Get-ChildItem (Join-Path $root 'docs') -Filter '*.md' -Recurse -File) +
           @(Get-ChildItem (Join-Path $root '.github') -Filter '*.md' -Recurse -File -ErrorAction SilentlyContinue)
$linkRx = '(?<!\!)\[[^\]]*\]\(([^)\s]+)(?:\s+"[^"]*")?\)'
foreach ($md in $mdFiles) {
  $text = Get-Content -LiteralPath $md.FullName -Raw -Encoding UTF8
  $text = [regex]::Replace($text, '(?s)```.*?```', '')
  foreach ($m in [regex]::Matches($text, $linkRx)) {
    $target = $m.Groups[1].Value
    if ($target -match '^(https?:|mailto:|#)') { continue }
    $pathPart = ($target -split '#')[0]
    if (-not $pathPart) { continue }
    $resolved = Join-Path $md.DirectoryName ([Uri]::UnescapeDataString($pathPart))
    if (-not (Test-Path -LiteralPath $resolved)) {
      $rel = $md.FullName.Substring($root.Length + 1).Replace('\', '/')
      [void]$failures.Add("Broken link in ${rel}: $target")
    }
  }
}

if ($failures.Count -gt 0) {
  Write-Host "Documentation check FAILED ($($failures.Count) problem(s)):" -ForegroundColor Red
  $failures | Select-Object -First 200 | ForEach-Object { Write-Host "  - $_" }
  if ($failures.Count -gt 200) { Write-Host "  ... and $($failures.Count - 200) more" }
  Write-Host "If the public API changed, run: pwsh ./scripts/check-docs.ps1 -Update" -ForegroundColor Yellow
  exit 1
}

Write-Host "Documentation check passed: API reference map, member references, and relative links are up to date." -ForegroundColor Green
exit 0
