import io, re

h = r"D:\Desktop\ExAstris\demo\index.html"
t = io.open(h, encoding="utf-8").read()

start = t.index('      <div id="battle" class="hidden">')
end = t.index('      <div id="timeline">')
new_block = '''      <div id="battle" class="hidden">
        <div class="btop">
          <div class="turnpill" id="turnpill">我方回合</div>
          <button id="endturn" class="endturn" title="结束回合">⏭</button>
        </div>

        <div id="bhpbar" class="bhpbar hidden">
          <div class="bhname"><span id="bhname"></span><i class="bhskull">☠</i></div>
          <div class="bhtrack"><i id="bhfill"></i><span id="bhtext"></span></div>
        </div>

        <div id="bparty" class="bparty"></div>

        <div class="bact">
          <button class="bmove" id="battack"><b>攻击</b></button>
          <button class="bmove" id="bskill"><b>技能</b></button>
          <button class="bmove dim" id="bitem"><b>道具</b></button>
        </div>

        <div id="bsub" class="bsub"><span id="bsubwho"></span><span id="bsubtext"></span></div>

        <div id="bap" class="bap"><b id="bapnum">3</b><span>AP</span></div>

        <div id="bresult" class="hidden"></div>
        <button id="brestart" class="brestart">重新开始</button>
        <div id="blog" class="blog"></div>
        <div id="bskilllist" class="bskilllist hidden"></div>
      </div>
'''
t = t[:start] + new_block + t[end:]
io.open(h, "w", encoding="utf-8").write(t)
print("battle html rebuilt")
