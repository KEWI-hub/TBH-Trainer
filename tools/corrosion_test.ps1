param(
    [switch]$Run,          # without -Run it is a dry run: reads the cube and the bag, changes nothing
    [int]$Slot = -1,       # bag slot to corrode; -1 = the first gear below lv90
    [int]$Key = 0          # item key the slot must hold (required with -Run: the bag moves between runs)
)
if ($Run -and $Key -le 0) { throw '-Run needs -Key <item key from the dry run>: the bag can move between a dry run and a run' }
# Hook command 70: corrode ONE gear item below lv90 through the cube, the way the game's own
# trigger button does (game 1.3.2 only). Needs the game + trainer connected (TBHTrainerHeroes).
# -Run deletes that item for good and is a server action. The hook refuses if the cube is not empty.
Add-Type -AssemblyName System.Core
$ErrorActionPreference = 'Stop'

$heroes = [System.IO.MemoryMappedFiles.MemoryMappedFile]::OpenExisting('TBHTrainerHeroes')
$hv = $heroes.CreateViewAccessor(0, 524288)
if ($hv.ReadInt32(0) -ne 0x48524854) { throw 'TBHTrainerHeroes magic mismatch' }

$hv.Write([long]16, [int]70)
$hv.Write([long]20, [int]$Slot)
$hv.Write([long]24, [single]$(if ($Run) { 1 } else { 0 }))
$hv.Write([long]28, [int]$Key)
$hv.Write([long]8, [int]0)
$hv.Write([long]12, [int]0)
$hv.Write([long]4, [int]($hv.ReadInt32(4) + 1))

$deadline = (Get-Date).AddSeconds(35)
while ((Get-Date) -lt $deadline) {
    $done = $hv.ReadInt32(8)
    if ($done -eq 1 -or $done -lt 0) {
        $len = [Math]::Min([Math]::Max($hv.ReadInt32(12), 0), 524288 - 33)
        $buf = New-Object byte[] $len
        [void]$hv.ReadArray([long]32, $buf, 0, $len)
        [System.Text.Encoding]::UTF8.GetString($buf)
        return
    }
    Start-Sleep -Milliseconds 50
}
'ERROR: no answer from the hook within 35 s (is the new TBHHook.dll loaded?)'
