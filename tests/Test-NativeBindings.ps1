#requires -Version 7.0
param(
    [string]$GameDir = $env:GameDir,
    [string]$ProfileDir = $env:ProfileDir
)

$ErrorActionPreference = 'Stop'
if (!$GameDir) { throw 'Set GameDir or pass -GameDir to select the Super Fantasy Kingdom installation.' }
if (!$ProfileDir) { throw 'Set ProfileDir or pass -ProfileDir to select the BepInEx profile root.' }
Add-Type -Path (Join-Path $ProfileDir 'BepInEx/core/Mono.Cecil.dll')
$managed = Join-Path $GameDir 'Super Fantasy Kingdom_Data/Managed/Assembly-CSharp.dll'
$assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($managed)
$module = $assembly.MainModule

function Require-Method([string]$Type, [string]$Name, [string]$Return, [string[]]$Parameters = @()) {
    $definition = $module.GetType("SuperFantasyKingdom.$Type")
    $methods = @($definition.Methods | Where-Object {
        $_.Name -ceq $Name -and $_.ReturnType.FullName -ceq $Return -and
        (($_.Parameters | ForEach-Object { $_.ParameterType.FullName }) -join ',') -ceq ($Parameters -join ',')
    })
    if ($methods.Count -ne 1) { throw "Expected one native binding for $Type.$Name." }
    return $methods[0]
}

function Require-CallsInOrder($Method, [string[]]$Calls) {
    $position = 0
    foreach ($instruction in $Method.Body.Instructions) {
        if ($instruction.Operand -is [Mono.Cecil.MethodReference] -and
            $instruction.Operand.FullName.Contains($Calls[$position])) {
            $position++
            if ($position -eq $Calls.Count) { return }
        }
    }
    throw "Missing or reordered call to $($Calls[$position]) in $($Method.FullName)."
}

try {
    $auditedBuilds = @(
        [guid]'da6b1cd7-6dac-4d65-8647-db23f22f811b'
        [guid]'6b060820-5c8c-4893-ac35-475e7ac6a355'
    )
    if ($module.Mvid -notin $auditedBuilds) { throw 'Unsupported game MVID.' }
    $save = Require-Method 'SaveManager' 'Save' 'System.Void' @('System.String', 'System.String', 'System.Boolean')
    Require-CallsInOrder $save @('System.IO.File::Move', 'SaveManager::WriteToFile')
    $load = Require-Method 'SaveManager' 'Load' 'System.String' @('System.String', 'System.Boolean', 'System.Boolean', 'System.Boolean')
    Require-CallsInOrder $load @('System.IO.File::ReadAllText', 'System.IO.File::ReadAllText')
    $ship = Require-Method 'Buildings.BuildingResourceWorld' 'ClickOnMarker' 'System.Void'
    $start = Require-Method 'Buildings.BuildingResourceWorld' 'Start' 'System.Void'
    Require-CallsInOrder $start @('BuildingResourceWorld::ClickOnMarker', '::GenerateResource', 'BuildingResource::GetAmount')
    Require-CallsInOrder $ship @('::GetResourceQuantity', '::RemoveResourceWithoutPackage', 'ResourceAmount::.ctor', 'Vehicle::SetResources', 'Wagon::Init', 'Wagon::Init')
    $cargoConstructors = @($ship.Body.Instructions | Where-Object {
        $_.OpCode.Code -eq 'Newobj' -and $_.Operand.FullName -ceq
        'System.Void SuperFantasyKingdom.ResourceAmount::.ctor(SuperFantasyKingdom.ResourceType,System.Int32)'
    })
    if ($cargoConstructors.Count -ne 1) { throw 'Native shipment constructor is ambiguous.' }

    $repair = Require-Method 'Clickable.BuildingWorldCamp' 'Repair' 'System.Void'
    Require-CallsInOrder $repair @('CityManager::Build', 'BuildingWorldCamp::Do')
    $manager = Require-Method 'GameDataManager' 'Save' 'System.Void'
    Require-CallsInOrder $manager @('::GenerateGameData', '::ToJson', 'SaveManager::Save(System.String,System.String,System.Boolean)')
    $generate = Require-Method 'GameDataManager' 'GenerateGameData' 'SuperFantasyKingdom.GameData'
    Require-CallsInOrder $generate @('::SaveBuildings', '::ToJson', '::GenerateHash')
    $saveBuildings = Require-Method 'GameDataManager' 'SaveBuildings' 'System.Void' @('SuperFantasyKingdom.GameData')
    Require-CallsInOrder $saveBuildings @('BuildingCity::GetQueue')
    $loadBuildings = Require-Method 'GameDataManager' 'LoadBuildings' 'System.Void' @('SuperFantasyKingdom.GameData')
    Require-CallsInOrder $loadBuildings @('CityManager::Build', 'BuildingCity::SetQueue')
    $nullQueue = Require-Method 'Buildings.BuildingCity' 'GetQueue' 'System.Collections.Generic.List`1<System.Int32>'
    if (($nullQueue.Body.Instructions.OpCode.Code -join ',') -ne 'Ldnull,Ret') { throw 'Native camp queue changed.' }
    $nullSetter = Require-Method 'Buildings.BuildingResource' 'SetQueue' 'System.Void' @('System.Collections.Generic.List`1<System.Int32>')
    Require-CallsInOrder $nullSetter @('::ChangeSprite')
    $tavernSave = Require-Method 'Tavern.TavernSaveManager' 'Save' 'System.Void'
    Require-CallsInOrder $tavernSave @('::ToJson', '::GenerateHash', '::ToJson', 'SaveManager::Save(System.String,System.String,System.Boolean)')
    $tavernLoad = Require-Method 'Tavern.TavernSaveManager' 'Load' 'System.Void'
    Require-CallsInOrder $tavernLoad @('SaveManager::LoadGameData', '::ToJson', '::GenerateHash')

    $null = Require-Method 'UI.UIOverlayVariable' 'Generate' 'System.Void' @(
        'SuperFantasyKingdom.Buildings.Building', 'System.Collections.Generic.List`1<SuperFantasyKingdom.UI.UIBuildingOverlayElement>', 'System.String')
    $accept = Require-Method 'UI.UIOverlayMessage' 'SetAccept' 'UnityEngine.UI.Button' @(
        'SuperFantasyKingdom.ResourceAmount', 'UnityEngine.Events.UnityAction', 'System.Boolean')
    Require-CallsInOrder $accept @('UnityEvent::AddListener', 'GamepadManager::SetGameObjectToSelect')
    $coinSetter = Require-Method 'ResourceManager' 'SetCoins' 'System.Void' @('System.Int32')
    if (($coinSetter.Body.Instructions.OpCode.Code -join ',') -ne 'Ldarg_0,Ldarg_1,Stfld,Ret') {
        throw 'Native coin setter is no longer a field assignment.'
    }
    Write-Output "PASS: installed game patch signatures, guards, shipment IL, native queue and save/backup routes, and UI bindings."
} finally {
    $assembly.Dispose()
}
