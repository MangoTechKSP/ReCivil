"""Build a local day/night model review page after tools/unity.ps1."""
import argparse
import csv
import shutil
import json
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument("--previous", type=Path, help="Optional directory of previous renders with matching filenames")
args = parser.parse_args()
folder = Path(__file__).resolve().parents[1] / "Checks"
with (folder / "landmarks.csv").open(encoding="utf-8-sig") as f:
    inventory = {row["id"]: row for row in csv.DictReader(f)}
groups = {
    "Shanghai and Dubai": "JinMao-front JinMao JinMao-crown JinMao-spire Shanghai-top Shanghai Burj",
    "New York · Midtown and Lower Manhattan": "ESB ESB-east ESB-crown Chrysler Chrysler-crown Chrysler-trim Vanderbilt WTC Oculus",
    "New York · History and culture": "StPatrickNY WashingtonArch NYLibrary GuggenheimNY RadioCity RadioCity-entry",
    "New York · Contemporary architecture": "Verre Vessel Shed NYTimes WinterGarden",
    "Europe, West Asia and Africa": "Colosseum ElJem BlueMosque Khazneh Stonehenge Djenne Axum",
    "East, South and Southeast Asia": "AngkorWat Borobudur Himeji Dayan Shwedagon Boudha",
    "The Americas and Oceania": "Tikal TikalII MachuPicchu Teotihuacan Tongariki Exhibition Beehive"
}
items = []
for region, keys in groups.items():
    for key in keys.split():
        entry = inventory[key.split("-")[0]].copy()
        for light in ("day", "night"):
            if not (folder / f"{key}-{light}.png").exists():
                raise FileNotFoundError(f"Missing {key}-{light}.png. Run tools/unity.ps1 first.")
        if key.endswith(("-top", "-crown")):
            entry["name"] += " · Crown"
        if key.endswith("-spire"):
            entry["name"] += " · Fins and spire"
        if key.endswith("-trim"):
            entry["name"] += " · Level 31 frieze"
        if key.endswith("-entry"):
            entry["name"] += " · Lobby"
        if key.endswith("-front"):
            entry["name"] += " · Front elevation"
        if key.endswith("-east"):
            entry["name"] += " · Aerial"
        if args.previous and all((args.previous/f"{key}-{part}.png").is_file() for part in ("day","night")):
            (folder/"Previous").mkdir(exist_ok=True)
            for part in ("day","night"):
                file = f"{key}-{part}.png"
                shutil.copyfile(args.previous/file,folder/"Previous"/file)
            entry["before"] = True
            entry["name"] += " · Comparison"
        items.append(dict(entry, region=region, key=key))
template = """<!doctype html>
<html lang="en-US"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>ReCivil · World landmark tour</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#11181e;color:#f2f5f6;font:15px system-ui,"Microsoft Yahei",sans-serif}
header,footer,nav,.toolbar{display:flex;align-items:center;gap:14px}header,footer{padding:17px 3%;justify-content:space-between}
header{border-bottom:1px solid #304048}header b{font-size:20px;letter-spacing:.03em}header b span{color:#96dec6}
main{display:grid;grid-template-columns:224px minmax(0,1fr);gap:24px;margin:20px 3%}
aside{overflow:auto;max-height:calc(100vh - 145px);scrollbar-color:#47616a transparent}
article{min-width:0}h1{font-size:clamp(18px,2vw,30px);margin:0}h2{font-size:13px;color:#90b0b8;margin:20px 10px 8px}
h2:first-child{margin-top:4px}button{background:#25353e;border:1px solid #445660;cursor:pointer;color:inherit;padding:9px 13px;font:inherit;border-radius:7px}
button:hover{background:#364c54}button[aria-pressed=true]{background:#a2e2c8;color:#132621;border-color:#a2e2c8}
aside button{width:96%;text-align:left;background:none;border-color:transparent;margin:2px 0}
#zoom{display:block;position:relative;max-width:calc(69vh * 1.6);margin:auto}
#old{position:absolute;inset:0;clip-path:inset(0 50% 0 0)}
#line{position:absolute;top:0;bottom:0;width:2px;background:#a2e2c8;left:50%}
#compare{margin:14px 0;color:#a2e2c8}#compare:not([hidden]){display:flex;align-items:center;gap:15px}
#split{flex:1;min-width:0;accent-color:#a2e2c8}
[hidden]{display:none!important}
img{display:block;width:100%;max-height:69vh;object-fit:contain;background:#0b1115;border-radius:9px}
nav{margin:0 0 14px;justify-content:space-between;flex-wrap:wrap}.toolbar{gap:6px}
footer,small{color:#adc0c8;font-size:13px;flex-wrap:wrap}footer{border-top:1px solid #304048}p{line-height:1.85;color:#c6d4d7;margin:10px 0}
@media(max-width:770px){main{grid-template-columns:1fr}aside{white-space:nowrap;overflow:auto}aside h2{display:none}aside button{width:auto}header{flex-wrap:wrap}}
</style>
<header><b>ReCivil <span>1.3.0</span>　World landmark tour</b><div class="toolbar"><button id="day">Day</button><button id="night">Night</button></div></header>
<main><aside></aside><article>
<nav><h1></h1><div class="toolbar"><button id="prev" aria-label="Previous">←</button><small id="count"></small><button id="next" aria-label="Next">→</button></div></nav>
<a id="zoom" target="_blank" rel="noopener"><img alt=""><img id="old" alt="Previous version" hidden><span id="line" hidden></span></a>
<div id="compare" hidden><span>Before</span><input type="range" min="0" max="100" value="50" id="split" aria-label="Drag to compare versions"><span>After</span></div>
<p id="metrics"></p>
<small>Click for full resolution. Use ← → for views and N for day or night.</small>
</article></main>
<footer><span>Unity 2019.4 preview with simplified terrain and lighting. In-game results vary.</span><span>OpenFreeMap · © OpenMapTiles · © OpenStreetMap contributors</span></footer>
<script>
const entries=ENTRIES, $=s=>document.querySelector(s), buttons=[]
let index=0, night=false, group=''
entries.forEach((e,i)=>{
  if(e.region!==group){
    const title=document.createElement('h2')
    title.textContent=group=e.region
    $('aside').append(title)
  }
  const button=document.createElement('button')
  button.textContent=e.name
  button.onclick=()=>show(i)
  $('aside').append(button)
  buttons.push(button)
})
function split(){
  const value=$('#split').value
  $('#old').style.clipPath='inset(0 '+(100-value)+'% 0 0)'
  $('#line').style.left=value+'%'
}
$('#split').oninput=split
function show(i){
  index=(i+entries.length)%entries.length
  const e=entries[index], src=e.key+(night?'-night':'-day')+'.png'
  $('h1').textContent=e.name
  $('img').alt=e.name
  $('img').src=$('#zoom').href=src
  $('#old').hidden=$('#line').hidden=$('#compare').hidden=!e.before
  if(e.before){$('#old').src='Previous/'+src;split()}
  $('#count').textContent=(index+1)+' / '+entries.length
  $('#metrics').textContent='Latitude '+e.latitude+'　Longitude '+e.longitude+'　Height '+e.height+' m　Near '+Number(e.near).toLocaleString()+' triangles　Far '+Number(e.far).toLocaleString()+' triangles'
  $('#day').setAttribute('aria-pressed',!night)
  $('#night').setAttribute('aria-pressed',night)
  buttons.forEach((b,j)=>b.setAttribute('aria-pressed',index===j))
  buttons[index].scrollIntoView({block:'nearest',inline:'nearest'})
}
$('#prev').onclick=()=>show(index-1)
$('#next').onclick=()=>show(index+1)
$('#day').onclick=()=>{night=false;show(index)}
$('#night').onclick=()=>{night=true;show(index)}
document.addEventListener('keydown',e=>{
  if(e.target.id==='split')return
  if(e.key==='ArrowLeft')show(index-1)
  if(e.key==='ArrowRight')show(index+1)
  if(e.key.toLowerCase()==='n'){night=!night;show(index)}
})
show(0)
</script></html>"""
target = folder / "Tour.html"
target.write_text(template.replace("ENTRIES", json.dumps(items, ensure_ascii=False)), encoding="utf-8")
print("Verified", 2 * len(items), "images for", target)
