param(
    [string]$MSBuildPath = 'msbuild',
    [string]$ReferenceAssembliesPath,
    [string]$CustomBuildTargetsPath
)

$ErrorActionPreference = 'Stop'
$repositoryPath = $PSScriptRoot
$artifactPath = Join-Path $repositoryPath 'artifacts'
$expectedVersion = '3.10.3.960'
$payloadFiles = [ordered]@{
    'SafeExamBrowser.exe' = 'SafeExamBrowser.Runtime'
    'SafeExamBrowser.Client.exe' = 'SafeExamBrowser.Client'
    'SafeExamBrowser.Browser.dll' = 'SafeExamBrowser.Browser'
    'SafeExamBrowser.Configuration.dll' = 'SafeExamBrowser.Configuration'
    'SafeExamBrowser.Monitoring.dll' = 'SafeExamBrowser.Monitoring'
    'SafeExamBrowser.UserInterface.Contracts.dll' = 'SafeExamBrowser.UserInterface.Contracts'
    'SafeExamBrowser.UserInterface.Desktop.dll' = 'SafeExamBrowser.UserInterface.Desktop'
    'SafeExamBrowser.UserInterface.Mobile.dll' = 'SafeExamBrowser.UserInterface.Mobile'
}

New-Item -ItemType Directory -Path $artifactPath -Force | Out-Null
$buildArguments = @(
    '-nologo', '-v:minimal', '-p:Configuration=Release', '-p:LangVersion=latest',
    '-p:UseSharedCompilation=false', '-p:GenerateResourceMSBuildRuntime=CurrentRuntime',
    '-p:GenerateResourceMSBuildArchitecture=CurrentArchitecture',
    "-p:SolutionDir=$repositoryPath\"
)

if ($ReferenceAssembliesPath) {
    $buildArguments += "-p:TargetFrameworkRootPath=$([IO.Path]::GetFullPath($ReferenceAssembliesPath))\"
}

if ($CustomBuildTargetsPath) {
    $buildArguments += "-p:CustomAfterMicrosoftCommonTargets=$([IO.Path]::GetFullPath($CustomBuildTargetsPath))"
}

foreach ($architecture in @('x64', 'x86')) {
    foreach ($project in @('SafeExamBrowser.Client', 'SafeExamBrowser.Runtime')) {
        Write-Host "Building $project ($architecture)..."
        $projectPath = Join-Path $repositoryPath "$project\$project.csproj"
        $logPath = Join-Path $artifactPath "build-$project-$architecture.log"
        & $MSBuildPath $projectPath @buildArguments "-p:Platform=$architecture" > $logPath 2>&1

        if ($LASTEXITCODE -ne 0) {
            throw "Build failed. See $logPath"
        }
    }

    $stagingPath = Join-Path $artifactPath "payloads\$architecture"
    New-Item -ItemType Directory -Path $stagingPath -Force | Out-Null

    foreach ($payload in $payloadFiles.GetEnumerator()) {
        $sourcePath = Join-Path $repositoryPath "$($payload.Value)\bin\$architecture\Release\$($payload.Key)"
        $sourceFile = Get-Item -LiteralPath $sourcePath

        if ($sourceFile.Extension -eq '.exe' -and $sourceFile.VersionInfo.FileVersion -ne $expectedVersion) {
            throw "Unexpected version for $sourcePath"
        }

        $bytes = [IO.File]::ReadAllBytes($sourcePath)
        $peOffset = [BitConverter]::ToInt32($bytes, 0x3c)
        $machine = [BitConverter]::ToUInt16($bytes, $peOffset + 4)
        $expectedMachine = if ($architecture -eq 'x64') { 0x8664 } else { 0x14c }

        if ($machine -ne $expectedMachine) {
            throw "Unexpected architecture for $sourcePath"
        }

        Copy-Item -LiteralPath $sourcePath -Destination (Join-Path $stagingPath $payload.Key) -Force
    }
}

foreach ($architecture in @('x64', 'x86')) {
    $resourcePath = Join-Path $repositoryPath "patch-seb\Resources\$architecture"
    New-Item -ItemType Directory -Path $resourcePath -Force | Out-Null

    foreach ($fileName in $payloadFiles.Keys) {
        Copy-Item -LiteralPath (Join-Path $artifactPath "payloads\$architecture\$fileName") -Destination (Join-Path $resourcePath $fileName) -Force
    }
}

$patcherLog = Join-Path $artifactPath 'build-patcher.log'
& $MSBuildPath (Join-Path $repositoryPath 'patch-seb\patch-seb.csproj') @buildArguments '-p:Platform=AnyCPU' > $patcherLog 2>&1

if ($LASTEXITCODE -ne 0) {
    throw "Patcher build failed. See $patcherLog"
}

Write-Host (Join-Path $repositoryPath 'patch-seb\bin\Release\patch-seb.exe')
