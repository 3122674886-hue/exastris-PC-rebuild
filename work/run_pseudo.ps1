$ErrorActionPreference = 'Continue'
$root = 'D:\Desktop\ExAstris\work'
$jdk = "$root\jdk21\jdk-21.0.13.1+2"
$gh = 'D:\harnessworking\_apkdev\ghidra_extract\ghidra_12.1.4_PUBLIC'
$cp = "$gh\Ghidra\Framework\Utility\lib\Utility.jar"
$so = $env:PSEUDO_SO
$map = "$root\ghidra_map.tsv"
$outdir = $env:PSEUDO_OUT
New-Item -ItemType Directory -Force -Path $outdir | Out-Null

$total = 112502
$shards = 8
$size = [math]::Ceiling($total / $shards)

$procs = @()
for ($k = 0; $k -lt $shards; $k++) {
    $start = $k * $size
    $end = [math]::Min($start + $size, $total)
    $proj = "$root\gh_p$k"
    $homek = "$root\gh_home$k"
    $scrk = "$root\ghidra_s$k"
    Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
    New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
    Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
    $out = "$outdir\shard$k.c"
    Remove-Item -Force $out -ErrorAction SilentlyContinue
    $log = "$outdir\shard$k.log"
    $env:APPDATA = "$root\gh_appdata"
    $env:LOCALAPPDATA = "$root\gh_local"
    $env:TEMP = "$root\gh_tmp$k"
    $env:TMP = "$root\gh_tmp$k"
    New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
    $argList = @(
        '-Xmx2g',
        '-Djava.system.class.loader=ghidra.GhidraClassLoader',
        "-Djava.io.tmpdir=$root\gh_tmp$k",
        "-Duser.home=$homek",
        '-cp', $cp,
        'ghidra.Ghidra',
        'ghidra.app.util.headless.AnalyzeHeadless',
        $proj, "exa$k",
        '-import', $so,
        '-noanalysis',
        '-processor', 'AARCH64:LE:64:v8A',
        '-scriptPath', $scrk,
        '-postScript', 'ExportDecomp.java', $map, $out, "$start", "$end"
    )
    $p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $argList -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
    $procs += $p
    "started shard $k pid=$($p.Id) rows $start..$end"
}
$procs | ForEach-Object { $_.WaitForExit() }
"ALL SHARDS DONE"
foreach ($k in 0..($shards - 1)) {
    $o = "$outdir\shard$k.c"
    if (Test-Path $o) { "shard$k MB=" + [math]::Round((Get-Item $o).Length/1MB, 2) }
}
