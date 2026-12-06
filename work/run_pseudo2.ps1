$ErrorActionPreference = 'Continue'
$root = 'D:\Desktop\ExAstris\work'
$jdk = "$root\jdk21\jdk-21.0.13.1+2"
$gh = 'D:\harnessworking\_apkdev\ghidra_extract\ghidra_12.1.4_PUBLIC'
$cp = "$gh\Ghidra\Framework\Utility\lib\Utility.jar"
$so = "$root\native\libil2cpp.so"
$map = "$root\ghidra_map2.tsv"
$outdir = "$root\pseudoB"
New-Item -ItemType Directory -Force -Path $outdir | Out-Null
$procs = @()
$k = 0
$start = 1533; $end = 14063
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 1
$start = 18234; $end = 28126
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 2
$start = 33711; $end = 42189
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 3
$start = 46279; $end = 56252
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 4
$start = 60753; $end = 70315
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 5
$start = 79424; $end = 84378
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$k = 6
$start = 93302; $end = 98441
$proj = "$root\gh_q$k"; $homek = "$root\gh_homeq$k"; $scrk = "$root\ghidra_q$k"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp.java" $scrk
$out = "$outdir\shard$k.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard$k.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpq$k"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpq$k","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exaq$k",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp.java',$map,$out,"$start","$end")
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started q$k pid=$($p.Id) $start..$end"
$procs | ForEach-Object { $_.WaitForExit() }
"ALL Q DONE"
