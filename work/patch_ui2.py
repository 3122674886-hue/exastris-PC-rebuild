import io

c = r"D:\Desktop\ExAstris\demo\style.css"
s = io.open(c, encoding="utf-8").read()

idx = s.find("/* ---- battle */")
if idx >= 0:
    s = s[:idx]

s += '''/* ---- battle (game-like) */
#battle { position: absolute; inset: 0; pointer-events: none; font-family: inherit; }
#battle.hidden { display: none; }
#battle button { pointer-events: auto; font-family: inherit; }

.btop { position: absolute; right: 16px; top: 12px; display: flex; align-items: center; gap: 10px; }
.turnpill {
  padding: 7px 20px; font-size: 13px; letter-spacing: 1px; color: #eaf0f7;
  background: linear-gradient(180deg, rgba(30,38,50,.92), rgba(16,21,28,.92));
  border: 1px solid rgba(140,170,200,.35); border-radius: 16px 4px 16px 4px;
  box-shadow: 0 2px 14px rgba(0,0,0,.5);
}
.turnpill.enemy { color: #ffb0a0; border-color: rgba(200,110,90,.5); }
.endturn {
  width: 40px; height: 40px; border-radius: 50%; font-size: 15px; color: #dfe8f2; cursor: pointer;
  background: radial-gradient(circle at 35% 30%, rgba(120,160,200,.35), rgba(12,16,22,.9));
  border: 1px solid rgba(150,180,210,.45);
}
.endturn:hover { border-color: #9fc6ea; color: #fff; }

.bhpbar { position: absolute; width: 230px; transform: translate(-50%, -100%); text-align: center; }
.bhpbar.hidden { display: none; }
.bhname { font-size: 12px; color: #dfe7f0; margin-bottom: 3px; text-shadow: 0 1px 6px #000; }
.bhskull { font-style: normal; font-size: 10px; color: #ff7a6a; margin-left: 5px; }
.bhtrack {
  position: relative; height: 12px; border-radius: 6px; overflow: hidden;
  background: rgba(8,12,18,.85); border: 1px solid rgba(120,150,180,.35);
}
.bhtrack i {
  display: block; height: 100%; width: 100%;
  background: linear-gradient(90deg, #46c2d8, #7fe6f4); transition: width .3s ease;
}
.bhtrack span {
  position: absolute; left: 0; right: 0; top: -1px; font-size: 10px; line-height: 13px;
  color: #0a1016; font-weight: 700; letter-spacing: .5px; text-shadow: 0 1px 0 rgba(255,255,255,.25);
}

.bparty { position: absolute; right: 22px; top: 96px; display: flex; flex-direction: column; gap: 12px; }
.bp {
  position: relative; width: 62px; height: 62px; border-radius: 50%; overflow: hidden; cursor: pointer;
  border: 2px solid rgba(150,175,200,.35); background: radial-gradient(circle at 50% 35%, #24303f, #0d1218);
  box-shadow: 0 4px 18px rgba(0,0,0,.55), inset 0 0 18px rgba(90,130,170,.25);
}
.bp img { width: 100%; height: 100%; object-fit: cover; object-position: 50% 20%; }
.bp.on { border-color: #ffd479; box-shadow: 0 0 16px rgba(255,212,121,.55), inset 0 0 18px rgba(255,180,80,.35); }
.bp .btag { position: absolute; left: 0; right: 0; bottom: 0; font-size: 9px; text-align: center;
  background: rgba(6,9,13,.72); color: #b9c6d4; line-height: 14px; }

.bact { position: absolute; left: 22px; bottom: 22px; display: flex; gap: 14px; }
.bmove {
  width: 66px; height: 66px; border-radius: 14px; cursor: pointer; color: #eaf1f8;
  background: linear-gradient(160deg, rgba(38,48,62,.96), rgba(14,19,26,.96));
  border: 1px solid rgba(140,170,200,.35); box-shadow: inset 0 0 20px rgba(80,120,160,.2), 0 4px 16px rgba(0,0,0,.5);
  transform: rotate(-6deg);
}
.bmove b { font-size: 14px; letter-spacing: 1px; font-weight: 600; }
.bmove:hover { border-color: #9fc6ea; box-shadow: inset 0 0 24px rgba(120,170,220,.35); }
.bmove.dim { opacity: .42; cursor: not-allowed; transform: rotate(4deg); }

.bsub {
  position: absolute; left: 50%; bottom: 26px; transform: translateX(-50%);
  max-width: 52%; text-align: center; font-size: 14px; color: #e8eef6; text-shadow: 0 2px 10px #000;
}
.bsub span:first-child { color: #ffd479; margin-right: 8px; }

.bap {
  position: absolute; right: 26px; bottom: 20px; width: 78px; height: 78px; border-radius: 50%;
  display: flex; flex-direction: column; align-items: center; justify-content: center;
  background: radial-gradient(circle at 40% 32%, rgba(70,190,210,.55), rgba(10,26,32,.92));
  border: 1px solid rgba(120,220,240,.5); box-shadow: 0 0 22px rgba(60,190,220,.35);
}
.bap b { font-size: 24px; color: #eafcff; line-height: 1; }
.bap span { font-size: 9px; color: #9fd8e4; letter-spacing: 2px; }

.blog {
  position: absolute; left: 22px; bottom: 100px; font-size: 12px; color: #93a0b1; line-height: 1.7;
  text-shadow: 0 1px 6px #000;
}
.blog b { color: #ffd479; }

#bresult {
  position: absolute; left: 50%; top: 40%; transform: translate(-50%, -50%);
  font-size: 42px; letter-spacing: 8px; font-weight: 700; color: #ffd479;
  text-shadow: 0 8px 40px rgba(0,0,0,.85);
}
#bresult.lose { color: #ff8a7a; }
.brestart {
  position: absolute; right: 30px; bottom: 110px; padding: 7px 16px; cursor: pointer;
  background: rgba(12,17,24,.9); color: #9fb0c2; border: 1px solid rgba(140,170,200,.35); border-radius: 8px;
}
.brestart:hover { color: #fff; border-color: #7fa8cc; }

.bskilllist {
  position: absolute; left: 96px; bottom: 100px; display: flex; flex-direction: column; gap: 6px;
  padding: 8px; background: rgba(9,13,18,.96); border: 1px solid rgba(140,170,200,.3); border-radius: 10px;
}
.bskilllist.hidden { display: none; }
.bsrow { display: flex; gap: 10px; justify-content: space-between; min-width: 190px; padding: 7px 10px;
  color: #dbe4ee; background: #141b24; border: 1px solid #232d3a; border-radius: 7px; cursor: pointer; font-size: 12.5px; }
.bsrow:hover { border-color: #ffd479; color: #fff; }
.bsrow span { color: #7b8797; }

.dmg { position: absolute; z-index: 9; transform: translate(-50%, -50%); font-size: 26px; font-weight: 700;
  text-shadow: 0 2px 12px rgba(0,0,0,.95); transition: transform .8s ease-out, opacity .8s ease-out; pointer-events: none; }
'''
io.open(c, "w", encoding="utf-8").write(s)
print("battle css rewritten")
