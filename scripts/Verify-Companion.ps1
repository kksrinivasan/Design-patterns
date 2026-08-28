[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if ($PSVersionTable.PSEdition -eq 'Core' -and -not $IsWindows) {
    throw 'This verification script requires Windows, Visual Studio 2022, and .NET Framework developer packs.'
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$msbuild = Get-Command msbuild.exe -ErrorAction SilentlyContinue
if (-not $msbuild) {
    $msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
}
if (-not $msbuild) {
    throw 'MSBuild was not found. Run this from a Visual Studio 2022 Developer PowerShell window.'
}

$nuget = Get-Command nuget.exe -ErrorAction SilentlyContinue
if (-not $nuget) {
    $nuget = Get-Command nuget -ErrorAction SilentlyContinue
}
if (-not $nuget) {
    throw 'NuGet.exe was not found. Install NuGet or run this through the included GitHub Actions workflow.'
}

$packageRestores = @(
    @{ Config = 'examples\01-student-enrollment\desktop\projStudentEnrollment\packages.config'; Directory = 'examples\01-student-enrollment\desktop\packages' },
    @{ Config = 'examples\01-student-enrollment\web\projStudentEnrollmentASP\packages.config'; Directory = 'examples\01-student-enrollment\web\packages' },
    @{ Config = 'examples\02-bach-flower\src\BACHFLOWERXML\packages.config'; Directory = 'examples\02-bach-flower\src\BACHFLOWERXML\packages' },
    @{ Config = 'examples\03-shakthi-astrology\desktop\ShakthiWindowsApp\packages.config'; Directory = 'examples\03-shakthi-astrology\desktop\packages' },
    @{ Config = 'examples\04-railway-reservation\desktop\projRailwayReservation\packages.config'; Directory = 'examples\04-railway-reservation\desktop\packages' },
    @{ Config = 'examples\04-railway-reservation\web\projASPWebRailways\packages.config'; Directory = 'examples\04-railway-reservation\web\packages' }
)

foreach ($restore in $packageRestores) {
    $configPath = Join-Path $repositoryRoot $restore.Config
    $packageDirectory = Join-Path $repositoryRoot $restore.Directory
    Write-Host "Restoring $($restore.Config)"
    & $nuget.Source restore $configPath -PackagesDirectory $packageDirectory -NonInteractive
    if ($LASTEXITCODE -ne 0) {
        throw "NuGet restore failed for $($restore.Config)."
    }
}

$projects = @(
    'examples\01-student-enrollment\desktop\projStudentEnrollment\projStudentEnrollment.csproj',
    'examples\01-student-enrollment\web\projStudentEnrollmentASP\projStudentEnrollmentASP.csproj',
    'examples\02-bach-flower\src\BACHFLOWERXML\BACHFLOWERXML.csproj',
    'examples\02-bach-flower\src\BachFlowerFacade\projBachFlowerFacade.csproj',
    'examples\03-shakthi-astrology\desktop\ShakthiWindowsApp\ShakthiWindowsApp.csproj',
    'examples\04-railway-reservation\desktop\projRailwayReservation\projRailwayReservation.csproj',
    'examples\04-railway-reservation\web\projASPWebRailways\projASPWebRailways.csproj'
)

foreach ($project in $projects) {
    $projectPath = Join-Path $repositoryRoot $project
    Write-Host "Building $project"
    & $msbuild.Source $projectPath /t:Rebuild /p:Configuration=$Configuration /m /nologo /verbosity:minimal
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed for $project."
    }
}

function Assert-SolutionProjectPath {
    param(
        [System.IO.FileInfo]$SolutionFile,
        [string]$RelativeProjectPath
    )

    if ([string]::IsNullOrWhiteSpace($RelativeProjectPath) -or $RelativeProjectPath.Contains('$(')) {
        return
    }

    $normalisedPath = $RelativeProjectPath.Replace([char]'\', [System.IO.Path]::DirectorySeparatorChar)
    $projectPath = Join-Path $SolutionFile.DirectoryName $normalisedPath
    if (-not (Test-Path -LiteralPath $projectPath -PathType Leaf)) {
        throw "Solution $($SolutionFile.FullName) refers to a missing project: $RelativeProjectPath"
    }
}

$solutionFiles = @(Get-ChildItem -Path (Join-Path $repositoryRoot 'examples') -Recurse -File |
    Where-Object { $_.Extension -in '.sln', '.slnx' })
$solutionProjectReferencesChecked = 0

foreach ($solutionFile in $solutionFiles) {
    if ($solutionFile.Extension -eq '.slnx') {
        [xml]$solutionXml = Get-Content -Path $solutionFile.FullName -Raw
        foreach ($projectNode in $solutionXml.SelectNodes('//*[local-name()="Project"]')) {
            $relativeProjectPath = $projectNode.GetAttribute('Path')
            Assert-SolutionProjectPath -SolutionFile $solutionFile -RelativeProjectPath $relativeProjectPath
            $solutionProjectReferencesChecked++
        }
        continue
    }

    foreach ($line in Get-Content -Path $solutionFile.FullName) {
        $projectMatch = [regex]::Match($line, '^Project\([^)]*\)\s*=\s*.*?,\s*"([^"]+\.csproj)"')
        if ($projectMatch.Success) {
            $relativeProjectPath = $projectMatch.Groups[1].Value
            Assert-SolutionProjectPath -SolutionFile $solutionFile -RelativeProjectPath $relativeProjectPath
            $solutionProjectReferencesChecked++
        }
    }
}

$databaseScripts = Get-ChildItem -Path (Join-Path $repositoryRoot 'examples') -Filter setup.sql -Recurse
if ($databaseScripts.Count -ne 4) {
    throw "Expected four database setup scripts, found $($databaseScripts.Count)."
}

foreach ($script in $databaseScripts) {
    $scriptText = Get-Content -Path $script.FullName -Raw
    if ($scriptText -notmatch 'CREATE DATABASE' -or $scriptText -notmatch 'PRINT') {
        throw "Database setup file is incomplete: $($script.FullName)"
    }
}

$sourceFiles = Get-ChildItem -Path (Join-Path $repositoryRoot 'examples') -Filter *.cs -Recurse
$machinePaths = $sourceFiles | Select-String -Pattern '^[^/]*[A-Z]:\\' -CaseSensitive
if ($machinePaths) {
    $machinePaths | ForEach-Object { Write-Host $_ }
    throw 'Active machine-specific Windows paths remain in source files.'
}

Write-Host ''
Write-Host "PASS: restored $($packageRestores.Count) package sets"
Write-Host "PASS: built $($projects.Count) .NET Framework projects ($Configuration)"
Write-Host "PASS: checked $solutionProjectReferencesChecked project links across $($solutionFiles.Count) solution files"
Write-Host "PASS: checked $($databaseScripts.Count) database setup scripts"
Write-Host 'PASS: no active machine-specific drive paths found'
