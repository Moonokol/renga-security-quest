# Read-only COM probe: dumps the project property registry and every model
# object with its user properties. Does not modify the model.
$ErrorActionPreference = 'Continue'

$outFile = Join-Path $PSScriptRoot 'probe_output.txt'
if (Test-Path $outFile) { Remove-Item $outFile -Force }

$modelPath = (Resolve-Path (Join-Path $PSScriptRoot '..\true_data\security_audit_model.rnp')).Path
$lines = New-Object System.Collections.Generic.List[string]
function Add-Line([string]$text) { $lines.Add($text) | Out-Null }

Add-Line "MODEL_PATH=$modelPath"

$app = New-Object -ComObject 'Renga.Application.1'
try {
    try { $app.Visible = $false } catch { }
    $open = $app.OpenProject($modelPath)
    Add-Line "OPEN_RESULT=$open"
    Add-Line "HAS_PROJECT=$($app.HasProject())"
    Add-Line "PRODUCT=$($app.ProductName) $($app.VersionS)"

    $project = $app.Project
    $pm = $project.PropertyManager
    $propCount = 0
    try { $propCount = $pm.PropertyCount } catch { Add-Line "PropertyCount failed: $($_.Exception.Message)" }
    Add-Line "=== PROJECT_PROPERTIES count=$propCount ==="
    for ($i = 0; $i -lt $propCount; $i++) {
        try {
            $gid = $pm.GetPropertyId([int]$i)
            $name = $pm.GetPropertyNameS([string]$gid)
            $ptype = $pm.GetPropertyTypeS([string]$gid)
            Add-Line ("  [{0}] {1} | name='{2}' | type={3}" -f $i, $gid, $name, $ptype)
        }
        catch {
            Add-Line ("  [{0}] <error> {1}" -f $i, $_.Exception.Message)
        }
    }

    $objects = $project.Model.GetObjects()
    Add-Line "=== OBJECTS count=$($objects.Count) ==="
    for ($i = 0; $i -lt $objects.Count; $i++) {
        $o = $objects.GetByIndex([int]$i)
        Add-Line ("--- ID={0} NAME='{1}' TYPE={2} TYPES='{3}'" -f $o.Id, $o.Name, $o.ObjectType, $o.ObjectTypeS)
        $props = $o.GetProperties()
        $ids = $props.GetIds()
        Add-Line ("      PROPERTY_COUNT={0}" -f $ids.Count)
        for ($j = 0; $j -lt $ids.Count; $j++) {
            $pid = $ids.Get([int]$j)
            $p = $props.Get($pid)
            $val = '<non-string>'
            try { $val = $p.GetStringValue() } catch { }
            $hv = '?'
            try { $hv = $p.HasValue() } catch { }
            Add-Line ("      PID={0} | NAME='{1}' | TYPE={2} | HASVALUE={3} | VALUE='{4}'" -f $pid, $p.Name, $p.Type, $hv, $val)
        }
    }
}
catch {
    Add-Line "FATAL: $($_.Exception.Message)"
}
finally {
    try { $app.Quit() } catch { }
}

$lines | Out-File -FilePath $outFile -Encoding utf8
Write-Output "WROTE=$outFile LINES=$($lines.Count)"
