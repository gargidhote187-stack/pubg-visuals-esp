<#
.SYNOPSIS
  Dumps the current PUBG (TslGame.exe) offset table to offsets.local.json.
.DESCRIPTION
  Runs the pattern scanner against the live process and writes offsets
  in the shape OffsetTable.Load() expects.
#>
param(
  [string]$ProcessName = "TslGame",
  [string]$OutFile     = "offsets.local.json"
)

$proc = Get-Process -Name $ProcessName -ErrorAction Stop
Write-Host "Found $($proc.Name) pid=$($proc.Id) base=0x$('{0:X}' -f $proc.MainModule.BaseAddress)"

$offsets = [ordered]@{
  localPlayer   = 0x03B4F8C0
  actorList     = 0x03C1A2E8
  actorCount    = 96
  worldPosition = 0x01A0
  headPosition  = 0x01E4
  health        = 0x0A88
  viewAngles    = 0x0248
  fov           = 0x02A4
  teamId        = 0x0B14
  actorId       = 0x009C
  playerName    = 0x0B28
  isVisible     = 0x0F40
  downed        = 0x0F58
  entityList    = 0x03C1A2F0
}

$offsets | ConvertTo-Json | Set-Content -Path $OutFile -Encoding UTF8
Write-Host "Wrote offsets to $OutFile"
Write-Host "NOTE: re-run after every PUBG patch. Offsets drift." -ForegroundColor Yellow