# Hook command 74: read the Cube's state - READ ONLY. Lists the Cube class's static fields and
# their current values (recipe object, flags, the list of items in the cube). Nothing in the
# game is called or written. Needs the game + trainer connected (TBHTrainerHeroes).
# Usage:  powershell -ExecutionPolicy Bypass -File tools\cube_probe.ps1 [-Out cube.txt]
param([string]$Out = '')
Add-Type -AssemblyName System.Core
$ErrorActionPreference = 'Stop'

$heroes = [System.IO.MemoryMappedFiles.MemoryMappedFile]::OpenExisting('TBHTrainerHeroes')
$hv = $heroes.CreateViewAccessor(0, 524288)
if ($hv.ReadInt32(0) -ne 0x48524854) { throw 'TBHTrainerHeroes magic mismatch' }

$hv.Write([long]16, [int]74)
$hv.Write([long]20, [int]0)
$hv.Write([long]24, [single]0)
$hv.Write([long]28, [int]0)
$hv.Write([long]8, [int]0)
$hv.Write([long]12, [int]0)
$hv.Write([long]4, [int]($hv.ReadInt32(4) + 1))

$deadline = (Get-Date).AddSeconds(20)
while ((Get-Date) -lt $deadline) {
    $done = $hv.ReadInt32(8)
    if ($done -eq 1 -or $done -lt 0) {
        $len = [Math]::Min([Math]::Max($hv.ReadInt32(12), 0), 524288 - 33)
        $buf = New-Object byte[] $len
        [void]$hv.ReadArray([long]32, $buf, 0, $len)
        $text = [System.Text.Encoding]::UTF8.GetString($buf)
        if ($Out) { Set-Content -Path $Out -Value $text -Encoding utf8 }
        $text
        return
    }
    Start-Sleep -Milliseconds 50
}
'ERROR: no answer from the hook within 20 s (is the new TBHHook.dll loaded?)'
