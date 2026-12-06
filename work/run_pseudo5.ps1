$ErrorActionPreference = 'Continue'
$root = 'D:\Desktop\ExAstris\work'
$jdk = "$root\jdk21\jdk-21.0.13.1+2"
$gh = 'D:\harnessworking\_apkdev\ghidra_extract\ghidra_12.1.4_PUBLIC'
$cp = "$gh\Ghidra\Framework\Utility\lib\Utility.jar"
$so = "$root\native\libil2cpp_patched.so"
$map = "$root\ghidra_map.tsv"
$list = "$root\todo_idx3.txt"
$outdir = "$root\pseudoE"
New-Item -ItemType Directory -Force -Path $outdir | Out-Null
$procs = @()
$proj = "$root\gh_e0"; $homek = "$root\gh_homee0"; $scrk = "$root\ghidra_e0"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard0.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard0.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe0"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe0","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae0",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'0','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e0 pid=$($p.Id)"
$proj = "$root\gh_e1"; $homek = "$root\gh_homee1"; $scrk = "$root\ghidra_e1"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard1.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard1.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe1"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe1","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae1",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'1','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e1 pid=$($p.Id)"
$proj = "$root\gh_e2"; $homek = "$root\gh_homee2"; $scrk = "$root\ghidra_e2"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard2.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard2.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe2"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe2","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae2",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'2','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e2 pid=$($p.Id)"
$proj = "$root\gh_e3"; $homek = "$root\gh_homee3"; $scrk = "$root\ghidra_e3"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard3.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard3.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe3"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe3","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae3",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'3','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e3 pid=$($p.Id)"
$proj = "$root\gh_e4"; $homek = "$root\gh_homee4"; $scrk = "$root\ghidra_e4"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard4.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard4.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe4"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe4","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae4",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'4','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e4 pid=$($p.Id)"
$proj = "$root\gh_e5"; $homek = "$root\gh_homee5"; $scrk = "$root\ghidra_e5"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard5.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard5.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe5"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe5","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae5",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'5','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e5 pid=$($p.Id)"
$proj = "$root\gh_e6"; $homek = "$root\gh_homee6"; $scrk = "$root\ghidra_e6"
Remove-Item -Recurse -Force $proj, $homek, $scrk -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $proj, $homek, $scrk | Out-Null
Copy-Item "$root\ghidra\ExportDecomp3.java" $scrk
$out = "$outdir\shard6.c"; Remove-Item -Force $out -ErrorAction SilentlyContinue
$log = "$outdir\shard6.log"
$env:APPDATA = "$root\gh_appdata"; $env:LOCALAPPDATA = "$root\gh_local"
$env:TEMP = "$root\gh_tmpe6"; $env:TMP = $env:TEMP; New-Item -ItemType Directory -Force -Path $env:TEMP | Out-Null
$a = @('-Xmx2g','-Djava.system.class.loader=ghidra.GhidraClassLoader',"-Djava.io.tmpdir=$root\gh_tmpe6","-Duser.home=$homek",'-cp',$cp,'ghidra.Ghidra','ghidra.app.util.headless.AnalyzeHeadless',$proj,"exae6",'-import',$so,'-noanalysis','-processor','AARCH64:LE:64:v8A','-scriptPath',$scrk,'-postScript','ExportDecomp3.java',$map,$out,$list,'6','7','5')
$p = Start-Process -FilePath "$jdk\bin\java.exe" -ArgumentList $a -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
$procs += $p; "started e6 pid=$($p.Id)"
$procs | ForEach-Object { $_.WaitForExit() }
"ALL E DONE"
