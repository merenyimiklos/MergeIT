param([string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.3.2f1\Editor")
$ErrorActionPreference="Stop"
$managed=Join-Path $Editor "Data\Managed"
$mono=Join-Path $Editor "Data\MonoBleedingEdge\lib\mono\4.5"
$refs=@("$mono\mscorlib.dll","$mono\System.dll","$mono\System.Core.dll","$mono\Facades\netstandard.dll","$managed\UnityEditor.dll")
$refs+=(Get-ChildItem "$managed\UnityEngine" -Filter '*.dll').FullName
$arguments=$refs | ForEach-Object { "/reference:$_" }
$compiler=Join-Path $Editor "Data\DotNetSdkRoslyn\csc.dll"
$sources=(Get-ChildItem "$PSScriptRoot\..\Assets" -Filter *.cs -Recurse).FullName
& dotnet $compiler /noconfig /nostdlib /target:library /define:UNITY_ANDROID "/out:$env:TEMP\MergeITCheck.dll" $arguments $sources
exit $LASTEXITCODE
