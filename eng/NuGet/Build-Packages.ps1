$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($env:PACKAGE_OUTPUT)) {
    throw 'PACKAGE_OUTPUT must point to an empty package output directory.'
}
New-Item -ItemType Directory -Path $env:PACKAGE_OUTPUT -Force | Out-Null
if (@(Get-ChildItem -LiteralPath $env:PACKAGE_OUTPUT -Force).Count -ne 0) {
    throw "Package output directory is not empty: $env:PACKAGE_OUTPUT"
}

$projects = @(Get-ChildItem src -Recurse -File -Filter '*.net10.csproj' | Where-Object {
    $projectXml = [xml](Get-Content -LiteralPath $_.FullName -Raw)
    @($projectXml.Project.PropertyGroup.GeneratePackageOnBuild | Where-Object { $_.'#text' -eq 'true' }).Count -gt 0
} | Sort-Object FullName)
if ($projects.Count -eq 0) { throw 'No SDK package projects were found.' }

$toolProjects = @(
    'tools/Senparc.Weixin.CLI/Senparc.Weixin.CLI.csproj',
    'src/Senparc.Weixin.MCP.Server/Senparc.Weixin.MCP.Server.csproj'
)
$expectedIds = @()
foreach ($project in @($projects.FullName) + $toolProjects) {
    $properties = dotnet msbuild $project -nologo -getProperty:PackageId,PackageVersion -p:Configuration=Release
    if ($LASTEXITCODE -ne 0) { throw "Could not evaluate package identity for $project." }
    $identity = ($properties | ConvertFrom-Json).Properties
    if ([string]::IsNullOrWhiteSpace($identity.PackageId) -or [string]::IsNullOrWhiteSpace($identity.PackageVersion)) {
        throw "Missing package identity for $project."
    }
    $expectedIds += $identity.PackageId

    Write-Host "Building $project ($($identity.PackageId) $($identity.PackageVersion))"
    if ($toolProjects -contains $project) {
        dotnet pack $project --configuration Release "-p:PackageOutputPath=$env:PACKAGE_OUTPUT" -p:DebugType=portable -p:IncludeSymbols=true -p:SymbolPackageFormat=snupkg
    } else {
        dotnet build $project --configuration Release "-p:PackageOutputPath=$env:PACKAGE_OUTPUT" -p:DebugType=portable -p:IncludeSymbols=true -p:SymbolPackageFormat=snupkg
    }
    if ($LASTEXITCODE -ne 0) { throw "Build or pack failed for $project." }
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
$packages = @(Get-ChildItem -LiteralPath $env:PACKAGE_OUTPUT -File -Filter '*.nupkg')
$actualIds = @()
foreach ($package in $packages) {
    $symbolPath = [System.IO.Path]::ChangeExtension($package.FullName, '.snupkg')
    if (-not (Test-Path -LiteralPath $symbolPath)) { throw "Missing symbols for $($package.Name)." }
    $archive = [System.IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $nuspec = @($archive.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        if ($nuspec.Count -ne 1) { throw "Expected one nuspec in $($package.Name)." }
        $reader = [System.IO.StreamReader]::new($nuspec[0].Open())
        try { $metadata = [xml]$reader.ReadToEnd() } finally { $reader.Dispose() }
        $actualIds += [string]$metadata.package.metadata.id
    } finally { $archive.Dispose() }

    $symbolArchive = [System.IO.Compression.ZipFile]::OpenRead($symbolPath)
    try {
        if (-not @($symbolArchive.Entries | Where-Object { $_.FullName -like '*.pdb' }).Count) {
            throw "No PDB files in $symbolPath."
        }
    } finally { $symbolArchive.Dispose() }
}
foreach ($id in $expectedIds) {
    if ($id -notin $actualIds) { throw "No package was produced for $id." }
}
if (@(Get-ChildItem -LiteralPath $env:PACKAGE_OUTPUT -File -Filter '*.snupkg').Count -ne $packages.Count) {
    throw 'Package and symbol package counts differ.'
}
Write-Host "Verified $($packages.Count) packages and their symbol packages."
