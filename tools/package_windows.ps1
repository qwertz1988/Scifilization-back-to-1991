# Builds the Windows x64 zip on Windows:  pwsh tools/package_windows.ps1 [-Sdl <path to SDL2.dll>]
# Output: bin/Scifilization-back-to-1991-<name>-windows-x64.zip (bin/ is git-ignored) with a folder
# that is only unpacked and started: no .NET and no setup needed.
# Without -Sdl, SDL2 is downloaded from its official release and checked against its checksum.
param([string]$Sdl, [string]$Name = "beta2")
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")
$out = "bin/package-windows"
$dir = "$out/Scifilization - back to 1991"
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force "$dir/Civ1" | Out-Null

dotnet publish runtime/sdl/CivOne.SDL.csproj -c ReleaseWindows -r win-x64 --self-contained true "-p:PublishSingleFile=true" "-p:EnableCompressionInSingleFile=true" "-p:DebugType=none" -nodeReuse:false -m:4 -o "$out/publish" -v q
if ($LASTEXITCODE) { throw "the build failed" }
Copy-Item "$out/publish/CivOne.SDL.exe" "$dir/Scifilization.exe"

if (-not $Sdl) {
	$version = "2.32.10"
	$zip = "bin/SDL2-$version-win32-x64.zip"
	if (-not (Test-Path $zip)) { Invoke-WebRequest "https://github.com/libsdl-org/SDL/releases/download/release-$version/SDL2-$version-win32-x64.zip" -OutFile $zip }
	if ((Get-FileHash $zip -Algorithm SHA256).Hash -ne "6CF9706EEFD0A4A06DC764007934D428AFAF029FABDD408A9E646048C91E18FB") { Remove-Item $zip; throw "the SDL2 download does not match its published checksum" }
	Expand-Archive $zip "$out/sdl" -Force
	$Sdl = "$out/sdl/SDL2.dll"
}
Copy-Item $Sdl "$dir/SDL2.dll"
Copy-Item LICENSE, NOTICE, AUTHORS $dir
Set-Content "$dir/Civ1/Put your Civ 1 files here.txt" "Copy the files of your own Civilization (DOS, 1991) into this folder. The game then uses their graphics and music."
Set-Content "$dir/START HERE.txt" @"
Scifilization - back to 1991 (beta)

1. Own Civilization of 1991 for DOS? Copy its files into the folder Civ1.
   No copy? Skip this. The game then has Scifilization's own look.
2. Double-click Scifilization.exe.

Windows may warn about an unknown program: More info > Run anyway.
This is a beta and can contain many bugs. Save often.
"@
$bad = Get-ChildItem $dir -Recurse -File | Where-Object { $_.Extension -match '^\.(pic|pal|cv|cvl|sve|map)$' }
if ($bad) { throw "files of the original game in the package: $bad" }
$file = "bin/Scifilization-back-to-1991-$Name-windows-x64.zip"
if (Test-Path $file) { Remove-Item $file }
Compress-Archive $dir $file
"$file ($([math]::Round((Get-Item $file).Length / 1MB)) MB)"
