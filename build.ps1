$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = Join-Path $env:windir 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    & $compiler /nologo /target:winexe /optimize+ /resource:DotHue.png /win32icon:Prism.ico /out:DotHue.exe Prism.cs
    if ($LASTEXITCODE) { throw 'Build failed' }
} finally { Pop-Location }
