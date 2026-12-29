<#
.SYNOPSIS
Builds the patched engine and fetches the model into one folder.

.DESCRIPTION
  .\setup.ps1 -ModelDir D:\models\ds41            everything
  .\setup.ps1 -ModelDir D:\models\ds41 -SkipModel engine only (no 170 GB download)
  .\setup.ps1 -ModelDir D:\models\ds41 -SkipEngine model only

Every step is skipped when its result is already there, so the script can be run again after an
interrupted download or a failed build.

Needs: Windows on ARM64, ARM64 Python 3.13 (py -3.13-arm64), git, tar, CMake, Visual Studio 2022 with the
ARM64 C++ tools, LLVM/Clang for ARM64 and Ninja. Set the three tool paths at the top of engine\build.cmd first.
Needs about 175 GB of free disk space for the model and 2 GB for the build.
#>
param(
    [Parameter(Mandatory)][string]$ModelDir,
    [switch]$SkipEngine,
    [switch]$SkipModel
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot

function Invoke-Python {
    & py -3.13-arm64 @args
    if ($LASTEXITCODE) { throw "python $($args -join ' ') failed with exit code $LASTEXITCODE" }
}

New-Item -ItemType Directory -Force $ModelDir, "$ModelDir\round5", "$ModelDir\engine", "$ModelDir\results" | Out-Null
$ModelDir = (Resolve-Path $ModelDir).Path
Copy-Item "$here\model\*.py" $ModelDir -Force
Copy-Item "$here\run\*" "$ModelDir\round5" -Recurse -Force
Copy-Item "$here\engine\*" "$ModelDir\engine" -Force
Push-Location $ModelDir
try {
    if (-not (Test-Path deps\requests) -or -not (Test-Path deps\numpy)) {
        Invoke-Python -m pip install --target deps requests numpy
    }
    $env:PYTHONPATH = "$ModelDir\deps"

    if (-not $SkipEngine) {
        $rev = (Get-Content engine\revision.txt -Raw).Trim()
        if (-not (Test-Path src\CMakeLists.txt)) {
            if (-not (Test-Path src.tar.gz)) {
                Invoke-WebRequest "https://github.com/ggml-org/llama.cpp/archive/$rev.tar.gz" -OutFile src.tar.gz
            }
            New-Item -ItemType Directory -Force src | Out-Null
            tar -xzf src.tar.gz -C src --strip-components=1
            if ($LASTEXITCODE) { throw 'Unpacking llama.cpp failed' }
        }
        if (-not (Test-Path src\.a16-patched)) {
            Push-Location src
            try {
                git -c core.longpaths=true apply --whitespace=nowarn ..\engine\a16-round5.patch
                if ($LASTEXITCODE) { throw 'The patch did not apply. src must be llama.cpp at the commit in engine\revision.txt, unmodified.' }
                Set-Content .a16-patched $rev
            }
            finally { Pop-Location }
        }
        cmd /c engine\build.cmd
        if ($LASTEXITCODE) { throw 'The engine build failed. Check the tool paths at the top of engine\build.cmd.' }
    }

    if (-not $SkipModel) {
        Invoke-Python fetch.py        # five IQ1_S shards, about 104 GB, resumable, checked against published SHA-256
        Invoke-Python layout.py       # writes the .header files overlay.py reads
        Invoke-Python q2download.py   # Engram lookup table, 64.5 GB, resumable, checked, then attached as shard 6
        Invoke-Python get_edit.py     # published OpenUncensored edit: basis and strengths
        if (-not (Test-Path OpenUncensored-1214-r2.gguf)) {
            Invoke-Python overlay.py  # rank-2 adapter computed from the edit and the quantized weights
        }
    }
    Write-Host "Done. Try: py -3.13-arm64 `"$ModelDir\round5\run5.py`" --test"
}
finally { Pop-Location }
