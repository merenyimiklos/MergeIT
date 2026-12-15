param(
 [Parameter(Mandatory)][string]$Bundle,
 [Parameter(Mandatory)][ValidatePattern('^emulator-[0-9]+$')][string]$Serial,
 [string]$Sdk='C:\Sdk',
 [string]$Jdk='C:\jdk'
)
# For an isolated, disposable emulator only. Never uninstall or clear app data.
$ErrorActionPreference='Stop'
$adb=Join-Path $Sdk 'platform-tools\adb.exe'
$java=Join-Path $Jdk 'bin\java.exe'
$tool=(Get-ChildItem "$env:ProgramFiles\dotnet\packs\Microsoft.Android.Sdk.Windows\*\tools\bundletool.jar" |
 Sort-Object LastWriteTime -Descending | Select-Object -First 1).FullName
$aapt=(Get-ChildItem "$Sdk\build-tools\*\aapt2.exe" |
 Where-Object { $_.Directory.Name -match '^\d+\.\d+\.\d+$' } |
 Sort-Object { [version]$_.Directory.Name } -Descending | Select-Object -First 1).FullName
$pkg='hu.mergeit.techempire'
function Invoke-DeviceCommand {
 $result=& $adb -s $Serial @args
 if($LASTEXITCODE){throw "Device operation failed on $Serial"}
 $result
}
function Invoke-BundleCommand {
 & $java -jar $tool @args
 if($LASTEXITCODE){throw "Bundletool failed"}
}
if((Invoke-DeviceCommand shell getprop ro.kernel.qemu) -ne '1'){throw 'Expected an emulator'}
if((Invoke-BundleCommand dump manifest "--bundle=$Bundle" '--xpath=/manifest/@package') -ne $pkg){throw 'Wrong package'}
$apks=[System.IO.Path]::ChangeExtension((Resolve-Path $Bundle).Path,'smoke.apks')
Invoke-BundleCommand build-apks "--bundle=$Bundle" "--output=$apks" --overwrite "--aapt2=$aapt" --connected-device "--adb=$adb" "--device-id=$Serial"
Invoke-BundleCommand install-apks "--apks=$apks" "--adb=$adb" "--device-id=$Serial"
for($attempt=1;$attempt -le 2;$attempt++){
 Invoke-DeviceCommand shell am force-stop $pkg
 $component=(Invoke-DeviceCommand shell cmd package resolve-activity --brief $pkg | Select-Object -Last 1)
 if(!$component.StartsWith("$pkg/")){throw 'Missing launcher'}
 Invoke-DeviceCommand shell am start -W -n $component
 Start-Sleep -Seconds 12
 $running=& $adb -s $Serial shell pidof $pkg
 $focused=Invoke-DeviceCommand shell dumpsys activity activities | Select-String 'mResumedActivity|topResumedActivity'
 if(!$running -or !($focused -match [regex]::Escape($pkg))){
  & $adb -s $Serial logcat -d -b crash -t 100 | Select-String 'UnsatisfiedLinkError|MainActivity.n_onCreate|FATAL EXCEPTION' | Select-Object -Last 4
  throw "Release startup failed on launch $attempt"
 }
 Write-Output "Release startup $attempt OK"
}
