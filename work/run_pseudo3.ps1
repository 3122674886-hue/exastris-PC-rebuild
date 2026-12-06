$ErrorActionPreference = 'Continue'
$root = 'D:\Desktop\ExAstris\work'
$jdk = "$root\jdk21\jdk-21.0.13.1+2"
$gh = 'D:\harnessworking\_apkdev\ghidra_extract\ghidra_12.1.4_PUBLIC'
$cp = "$gh\Ghidra\Framework\Utility\lib\Utility.jar"
$so = "$root\native\libil2cpp.so"
$map = "$root\ghidra_map2.tsv"
$list = "$root\todo_idx.txt"
$outdir = "$root\pseudoC"
New-Item -ItemType Directory -Force -Path $outdir | Out-Null
$procs = @()
$proj = "$root\gh_r0"; $homek = "$root\gh_homer0"; $scrk = "$root\ghidra_r0"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard0.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard0.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr0"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr0","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar0",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'0','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r0 pid=$($p.Id)"
$proj = "$root\gh_r1"; $homek = "$root\gh_homer1"; $scrk = "$root\ghidra_r1"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard1.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard1.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr1"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr1","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar1",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'1','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r1 pid=$($p.Id)"
$proj = "$root\gh_r2"; $homek = "$root\gh_homer2"; $scrk = "$root\ghidra_r2"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard2.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard2.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr2"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr2","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar2",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'2','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r2 pid=$($p.Id)"
$proj = "$root\gh_r3"; $homek = "$root\gh_homer3"; $scrk = "$root\ghidra_r3"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard3.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard3.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr3"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr3","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar3",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'3','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r3 pid=$($p.Id)"
$proj = "$root\gh_r4"; $homek = "$root\gh_homer4"; $scrk = "$root\ghidra_r4"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard4.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard4.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr4"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr4","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar4",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'4','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r4 pid=$($p.Id)"
$proj = "$root\gh_r5"; $homek = "$root\gh_homer5"; $scrk = "$root\ghidra_r5"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard5.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard5.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr5"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr5","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar5",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'5','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r5 pid=$($p.Id)"
$proj = "$root\gh_r6"; $homek = "$root\gh_homer6"; $scrk = "$root\ghidra_r6"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp2.java" $scrk
$out = "$outdir\shard6.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard6.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpr6"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpr6","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exar6",'-import',$so,' -noanalysis'.Trim(),'-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,' -postScript'.Trim(),'ExportDecomp2.java',$map,$out,$list,'6','7')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started r6 pid=$($p.Id)"
$procs | ForEach-Object { $_.WaitForExit() }
"ALL R DONE"
