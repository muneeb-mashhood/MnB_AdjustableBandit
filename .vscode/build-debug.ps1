$ErrorActionPreference = "Stop"

. "$PSScriptRoot\load-env.ps1"
Load-EnvFile (Join-Path $PSScriptRoot "..\.env")

# Visual Studio's MSBuild is used when present; otherwise the plain .NET SDK builds the project.
$msbuild = if ($env:MSBUILD_PATH) { $env:MSBUILD_PATH } else { "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe" }
if (Test-Path $msbuild) {
  & $msbuild "AdjustableBandits.csproj" "/restore" "/t:Build" "/p:Configuration=Debug" "/p:Platform=x64"
}
else {
  & dotnet build "AdjustableBandits.csproj" -c Debug "-p:Platform=x64"
}
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
