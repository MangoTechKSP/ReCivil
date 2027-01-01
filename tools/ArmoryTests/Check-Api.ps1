# Read ECMA-335 metadata only. The game and the optional mod are not initialized.
param(
    [Parameter(Mandatory)][string]$Assembly,
    [string]$Cecil=(Get-ChildItem "$HOME\.dotnet\tools\.store\ilspycmd" -Recurse -Filter Mono.Cecil.dll | Select-Object -First 1 -ExpandProperty FullName)
)
$ErrorActionPreference="Stop"
Add-Type -Path $Cecil
$library=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Resolve-Path -LiteralPath $Assembly).Path)
function Confirm-ArmoryType([string]$Name,[string[]]$Methods,[string[]]$Fields,[bool]$Static=$false) {
    $target=$library.MainModule.GetType("BDArmory.$Name")
    if(!$target){throw "Missing BDArmory.$Name"}
    $signatures=@($target.Methods | Where-Object { !$_.IsStatic } | ForEach-Object {
        $_.ReturnType.Name+' '+$_.Name+'('+(@($_.Parameters | ForEach-Object {$_.ParameterType.Name}) -join ',')+')'
    })
    foreach($method in $Methods){
        if($signatures -cnotcontains $method){throw "Missing method $Name.$method"}
    }
    $members=@($target.Fields | Where-Object {$_.IsStatic -eq $Static} | ForEach-Object { $_.FieldType.Name+' '+$_.Name })
    $members+=@($target.Properties | Where-Object {$_.GetMethod -and $_.GetMethod.IsStatic -eq $Static} | ForEach-Object { $_.PropertyType.Name+' '+$_.Name })
    foreach($field in $Fields){
        if($members -cnotcontains $field){throw "Missing member $Name.$field"}
    }
    Write-Host "$Name OK"
}
try {
    if($library.Name.Name -cne 'BDArmory'){throw 'Not a BDArmory library'}
    Write-Host $library.Name.FullName
    $shot=@('Vector3 currentPosition','Vector3 currentVelocity','Single bulletDmgMult')
    Confirm-ArmoryType 'Bullets.PooledBullet' @('Void OnEnable()','Boolean BulletHitAnalysis(BulletHit,Single)','Boolean CheckBulletCollisions(Single)') ($shot+'Single bulletMass')
    Confirm-ArmoryType 'Bullets.BulletHit' @() @('RaycastHit hit')
    Confirm-ArmoryType 'Bullets.PooledRocket' @('Void OnEnable()','Boolean HitAnalysis(RaycastHit)','Boolean CheckCollisions()') ($shot+'Single rocketMass')
    Confirm-ArmoryType 'FX.ExplosionFx' @('Void CalculateBlastEvents()') @('Single Power','Vector3 Position','Single Range','Boolean isFX','Single dmgMult','ExplosionSourceType ExplosionSource')
    Confirm-ArmoryType 'FX.NukeFX' @('Void CalculateBlastEvents()') @('Vector3 Position','Single thermalRadius','Single yield')
    Confirm-ArmoryType 'Weapons.ModuleWeapon' @('Void LaserBeam(String)') @('LineRenderer[] laserRenderers','AnimationState[] fireState','Int32 barrelIndex','Single laserDamage','Boolean pulseLaser','Boolean useRippleFire','Boolean electroLaser','Boolean HeatRay')
    Confirm-ArmoryType 'Settings.BDArmorySettings' @() @('Boolean PAINTBALL_MODE','Single DMG_MULTIPLIER','Single BUILDING_DMG_MULTIPLIER','Single BALLISTIC_DMG_FACTOR','Single EXP_DMG_MOD_BALLISTIC_NEW','Single EXP_DMG_MOD_ROCKET','Single EXP_DMG_MOD_MISSILE','Single EXP_DMG_MOD_BATTLE_DAMAGE') $true
} finally {$library.Dispose()}
