param()

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$root = Split-Path -Parent $PSScriptRoot
$errors = [System.Collections.Generic.List[string]]::new()

function Add-Error([string]$Message) {
    $script:errors.Add($Message)
}

function Read-Xml([string]$RelativePath) {
    $path = Join-Path $root $RelativePath
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        Add-Error "Missing file: $RelativePath"
        return $null
    }

    try {
        $document = [System.Xml.XmlDocument]::new()
        $document.Load($path)
        return $document
    }
    catch {
        Add-Error "Invalid XML in $RelativePath : $($_.Exception.Message)"
        return $null
    }
}

Get-ChildItem -LiteralPath $root -Recurse -File -Filter "*.xml" | ForEach-Object {
    try {
        $document = [System.Xml.XmlDocument]::new()
        $document.Load($_.FullName)
    }
    catch {
        Add-Error "Invalid XML in $($_.FullName) : $($_.Exception.Message)"
    }
}

$about = Read-Xml "About/About.xml"
if ($null -ne $about) {
    $versions = @($about.ModMetaData.supportedVersions.li | ForEach-Object { [string]$_ })
    if (($versions -join ",") -ne "1.7") {
        Add-Error "About/About.xml must declare RimWorld 1.7 only."
    }

    $dependencyIds = @($about.ModMetaData.modDependencies.li | ForEach-Object { [string]$_.packageId })
    if ($dependencyIds -notcontains "adaptive.storage.framework") {
        Add-Error "Adaptive Storage Framework dependency is missing."
    }

    if ($about.ModMetaData.packageId -ne "Lilly.InfiniteStorage") {
        Add-Error "Unexpected packageId in About/About.xml."
    }

    if ($null -ne $about.ModMetaData.SelectSingleNode("modClass")) {
        Add-Error "About/About.xml must not contain <modClass>; RimWorld 1.7 ModMetaDataInternal does not define this field."
    }

    $descriptionBytes = [System.Text.Encoding]::UTF8.GetByteCount([string]$about.ModMetaData.description)
    if ($descriptionBytes -gt 8000) {
        Add-Error "About description exceeds 8000 UTF-8 bytes."
    }
}

$loadFolders = Read-Xml "LoadFolders.xml"
if ($null -ne $loadFolders) {
    $versionNode = $loadFolders.SelectSingleNode("/loadFolders/v1.7")
    $paths = @($versionNode.li | ForEach-Object { [string]$_ })
    if ($paths -notcontains "/" -or $paths -notcontains "1.7") {
        Add-Error "LoadFolders.xml must load both / and 1.7 for v1.7."
    }
}

$thingDoc = Read-Xml "1.7/Defs/ThingDefs/LillyInfiniteStorage.xml"
if ($null -ne $thingDoc) {
    $thing = $thingDoc.Defs.ThingDef
    if ($thing.ParentName -ne "AdaptiveStorageMinifiableBase") {
        Add-Error "Storage ThingDef must inherit AdaptiveStorageMinifiableBase."
    }
    if ($thing.thingClass -ne "AdaptiveStorage.ThingClass") {
        Add-Error "Storage ThingDef must use AdaptiveStorage.ThingClass."
    }
    if ($thing.size -ne "(1,1)") {
        Add-Error "Storage footprint must be (1,1)."
    }
    if ([int64]$thing.building.maxItemsInCell -ne 2147483647) {
        Add-Error "maxItemsInCell must be 2147483647."
    }
    if ($null -ne $thing.SelectSingleNode("researchPrerequisites")) {
        Add-Error "Storage ThingDef must not have a research prerequisite."
    }

    $extension = @($thing.modExtensions.li | Where-Object { $_.Class -eq "AdaptiveStorage.Extension" }) | Select-Object -First 1
    if ($null -eq $extension -or $null -eq $extension.temperature) {
        Add-Error "AdaptiveStorage.Extension.temperature is missing."
    }
    else {
        if ([double]$extension.temperature.coolingOffset -le 0) {
            Add-Error "Temperature coolingOffset must be greater than zero."
        }
        if ([double]$extension.temperature.coolingMin -ge 0) {
            Add-Error "Temperature coolingMin must be below zero."
        }
        if ([string]$extension.temperature.requiresPower -ne "false") {
            Add-Error "Temperature control must not require power."
        }
    }
}

$graphicsDoc = Read-Xml "1.7/Defs/GraphicsDefs/LillyInfiniteStorageGraphics.xml"
if ($null -ne $graphicsDoc) {
    $graphics = $graphicsDoc.SelectSingleNode("/Defs/AdaptiveStorage.GraphicsDef")
    if ($null -eq $graphics) {
        Add-Error "AdaptiveStorage.GraphicsDef is missing."
    }
    elseif ([string]$graphics.showContainedItems -ne "false") {
        Add-Error "Contained item rendering must remain disabled for the high-capacity single cell."
    }
}

$sourceFiles = @(
    "Source/Mod.csproj",
    "Source/InfiniteStorageMod.cs",
    "Source/InfiniteStorageSettings.cs",
    "Source/AutoSelectAllStorageFilters.cs",
    "Build.bat",
    ".github/workflows/build.yml",
    "1.7/Languages/English/Keyed/Settings.xml",
    "1.7/Languages/Korean/Keyed/Settings.xml",
    "Textures/Lilly_64.png",
    "1.7/Textures/Things/Building/LillyInfiniteStorage.png",
    "1.7/Languages/English/DefInjected/ThingDef/LillyInfiniteStorage.xml",
    "1.7/Languages/Korean/DefInjected/ThingDef/LillyInfiniteStorage.xml"
)
foreach ($relativePath in $sourceFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $root $relativePath) -PathType Leaf)) {
        Add-Error "Missing required file: $relativePath"
    }
}

$project = Read-Xml "Source/Mod.csproj"
if ($null -ne $project -and $project.Project.PropertyGroup.TargetFramework -ne "net10.0") {
    Add-Error "Source/Mod.csproj must target net10.0 for RimWorld 1.7."
}

$settingsPath = Join-Path $root "Source/InfiniteStorageSettings.cs"
if (Test-Path -LiteralPath $settingsPath -PathType Leaf) {
    $settingsSource = [System.IO.File]::ReadAllText($settingsPath)
    foreach ($settingName in @("autoSelectAllStorageFilters", "autoAddNewModItems")) {
        if ($settingsSource -notmatch "$settingName\s*=\s*true") {
            Add-Error "$settingName must default to true."
        }
        if ($settingsSource -notmatch "Scribe_Values\.Look\([\s\S]*?$settingName[\s\S]*?true\s*\)") {
            Add-Error "$settingName must be saved with a true default."
        }
    }
}

$patchPath = Join-Path $root "Source/AutoSelectAllStorageFilters.cs"
if (Test-Path -LiteralPath $patchPath -PathType Leaf) {
    $patchSource = [System.IO.File]::ReadAllText($patchPath)
    if ($patchSource -notmatch 'Building_Storage\.SpawnSetup') {
        Add-Error "Automatic filter initialization must run after Building_Storage.SpawnSetup."
    }
    if ($patchSource -notmatch 'SetAllowAll\(null,\s*false\)') {
        Add-Error "Automatic filter initialization must use the game's all-storable-items filter."
    }
    if ($patchSource -notmatch 'AllowedDefCount\s*>\s*0') {
        Add-Error "Existing non-empty user filters must be preserved."
    }
    if ($patchSource -notmatch 'EverStorable\(willMinifyIfPossible:\s*true\)') {
        Add-Error "New-item tracking must include only game-storable ThingDefs."
    }
    if ($patchSource -notmatch 'knownStorableThingDefKeys') {
        Add-Error "The known storable ThingDef baseline must be persisted."
    }
    if ($patchSource -notmatch 'SetAllow\(thingDef,\s*true\)') {
        Add-Error "Newly introduced storable ThingDefs must be allowed in existing filters."
    }
}

foreach ($obsoletePath in @(
    "1.7/Defs/ResearchProjectDefs/LillyInfiniteStorageResearch.xml",
    "1.7/Languages/English/DefInjected/ResearchProjectDef/LillyInfiniteStorageResearch.xml",
    "1.7/Languages/Korean/DefInjected/ResearchProjectDef/LillyInfiniteStorageResearch.xml"
)) {
    if (Test-Path -LiteralPath (Join-Path $root $obsoletePath) -PathType Leaf) {
        Add-Error "Obsolete research file must not exist: $obsoletePath"
    }
}

foreach ($oldVersion in @("1.4", "1.5", "1.6")) {
    if (Test-Path -LiteralPath (Join-Path $root $oldVersion)) {
        Add-Error "Old game-version folder must not exist: $oldVersion"
    }
}

if ($errors.Count -gt 0) {
    Write-Host "Validation failed:" -ForegroundColor Red
    foreach ($message in $errors) {
        Write-Host " - $message" -ForegroundColor Red
    }
    exit 1
}

Write-Host "Validation passed. XML, settings defaults, and RimWorld 1.7 source requirements are valid." -ForegroundColor Green
exit 0
