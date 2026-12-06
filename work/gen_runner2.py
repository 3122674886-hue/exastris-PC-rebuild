import io, json
r = json.load(io.open(r"D:\Desktop\ExAstris\work\remaining.json", encoding="utf-8"))
lines = []
lines.append("$ErrorActionPreference = 'Continue'")
lines.append("$root = 'D:\\harnessworking\\exastris\\work'")
lines.append("$jdk = \"$root\\jdk21\\jdk-21.0.13.1+2\"")
lines.append("$gh = 'D:\\harnessworking\\_apkdev\\ghidra_extract\\ghidra_12.1.4_PUBLIC'")
lines.append("$cp = \"$gh\\Ghidra\\Framework\\Utility\\lib\\Utility.jar\"")
lines.append("$so = \"$root\\native\\libil2cpp.so\"")
lines.append("$map = \"$root\\ghidra_map2.tsv\"")
lines.append("$outdir = \"$root\\pseudoB\"")
lines.append("New-Item -ItemType Directory -Force -Path $outdir | Out-Null")
lines.append("$procs = @()")
k = 0
for key, (start, end) in r.items():
    if start >= end:
        continue
    lines.append("$k = %d" % k)
    lines.append("$start = %d; $end = %d" % (start, end))
    lines.append("$proj = \"$root\\gh_q$k\"; $homek = \"$root\\gh_homeq$k\"; $scrk = \"$root\\ghidra_q$k\"")
    lines.append("Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue")
    lines.append("New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null")
    lines.append("Copy-Item \"$root\\ghidra\\ExportDecomp.java\" $scrk")
    lines.append("$out = \"$outdir\\shard$k.c\"; Remove-Item -Force $out -ErrorAction SilentlyContinue")
    lines.append("$log = \"$outdir\\shard$k.log\"")
    lines.append("$env:APPDATA = \"$root\\gh_appdata\"; $env:LOCALAPPDATA = \"$root\\gh_local\"")
    lines.append("$env:TEMP = \"$root\\gh_tmpq$k\"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null")
    lines.append("$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',\"-Djava.io.tmpdir=$root\\gh_tmpq$k\",\"-Duser.home=$homek\",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,\"exaq$k\",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,\"$start\",\"$end\")")
    lines.append("$p = Start-Process -FilePath \"$jdk\\bin\\java.exe\" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError \"$log.err\"")
    lines.append("$procs += $p; \"started q$k pid=$($p.Id) $start..$end\"")
    k += 1
lines.append("$procs | ForEach-Object { $_.WaitForExit() }")
lines.append("\"ALL Q DONE\"")
io.open(r"D:\Desktop\ExAstris\work\run_pseudo2.ps1", "w", encoding="utf-8").write("\n".join(lines) + "\n")
print("wrote runner with", k, "shards")
