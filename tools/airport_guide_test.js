// Run the offline atlas against a minimal DOM without launching a browser or KSP.
"use strict";
const fs=require("fs"), path=require("path"), vm=require("vm"), assert=require("assert");
const file=path.resolve(process.argv[2]), html=fs.readFileSync(file,"utf8");
const source=html.match(/<script>([\s\S]+?)<\/script>/)[1];
const links=Array.from(html.matchAll(/(?:href|src)="([^"]+)"/g),m=>m[1]).filter(s=>!s.startsWith("#"));
for(const href of links){
    assert(!href.includes("..") && !href.includes(":"),href);
    assert(fs.statSync(path.join(path.dirname(file),href)).isFile(),href);
}
assert.equal(links.filter(x=>x.endsWith(".zip")).length,1);
class Element {
    constructor(text,value){this.textContent=text;this.value=value;this.children=[];}
    replaceChildren(...children){this.children=children;if(children.length)this.value=children[0].value;}
    get firstElementChild(){return this.children[0];}
    appendChild(child){this.children.push(child);}
    setAttribute(key,value){if(typeof value==="number")assert.ok(Number.isFinite(value),key);this[key]=value;}
    click(){this.onclick();}
}
const elements=new Map();
const document={
    getElementById(id){
        if(!elements.has(id)){
            assert(html.includes('id="'+id+'"'),id);
            elements.set(id,new Element());
        }
        return elements.get(id);
    },
    createElement:()=>new Element(),createElementNS:()=>new Element()
};
const context=vm.createContext({document,Option:Element,assert});
vm.runInContext(source,context,{timeout:5000});
const result=vm.runInContext('['+
    'data,measure,draw,query,search,list,byId("panel"),byId("ends"),byId("metrics"),byId("start")]',
    context);
const [data,measure,draw,query,search,list,panel,ends,metrics,start]=result;
assert.equal(data.length,2766);
assert.equal(ends.children.length,data[list.value][6]?9:8);
ends.children[1].click();
assert(metrics.textContent.includes("31L") && start.textContent.includes("994.56"));
query.value="lhr";search();assert.equal(data[list.value][0],"EGLL");
query.value="tokyo";search();assert(list.children.length>0);
for(const [term,code] of [["São Paulo","SBGR"],["Zürich","LSZH"],["México","MMMX"],["O’Hare","KORD"],
                          ["tts","KTTS"],["xmr","KXMR"]]){
    query.value=term;search();assert.equal(data[list.value][0],code,term);
}
query.value="~no match~";search();assert(panel.hidden && list.disabled);
query.value="";search();assert(!panel.hidden && list.children.length===data.length);
let count=0;
for(const site of data)site[5].forEach((r,i)=>{
    for(const reverse of [false,true]){
        const m=measure(r,reverse);
        assert(m.f>0 && m.f<1 && m.heading>=0 && m.heading<360);
        assert(Math.abs(m.lat)<90 && Math.abs(m.lon)<=180);
        const rad=Math.PI/180,from=r[reverse?4:2],meridian=r[reverse?5:3];
        const dist=Math.hypot(m.lat-from,((m.lon-meridian+540)%360-180)*Math.cos((r[2]+r[4])*.5*rad))*111195;
        assert(Math.abs(dist-105-m.off)<1,site[0]);
        draw(site,i,reverse);
        assert(metrics.textContent.includes(m.end) && start.textContent.includes(m.lat.toFixed(7)));
        count++;
    }
});
assert.equal(count,7564);
let aprons=0;
for(const site of data){
    if(!site[6])continue;
    draw(site,0,false,true);
    // Include the half-width of every butt-ended taxi/apron stroke.
    const strips=document.getElementById("plan").children.filter(e=>e.stroke==="#609d9e");
    assert(strips.length>=2,site[0]);
    for(const e of strips){
        const dx=e.x2-e.x1,dy=e.y2-e.y1,half=e["stroke-width"]/(2*Math.hypot(dx,dy));
        const rx=Math.abs(dy)*half,ry=Math.abs(dx)*half;
        assert(Math.min(e.x1,e.x2)>=rx && Math.max(e.x1,e.x2)+rx<=900 &&
               Math.min(e.y1,e.y2)>=ry && Math.max(e.y1,e.y2)+ry<=418,"clipped apron at "+site[0]);
    }
    assert(metrics.textContent.includes("Apron") && start.textContent.includes(site[6][1].toFixed(7)));
    aprons++;
}
if(aprons){
    const version=html.match(/<title>ReCivil ([^ ]+)/)[1];
    const old=/^1\.3\./.test(version) || /^1\.4\.0-beta\.([1-9]|1[0-4])$/.test(version);
    assert.equal(aprons,old?2661:2655);
    for(const code of ["KHHR","MYCA","PHHN","RJKI","RPUY","VTCH"])
        assert.equal(Boolean(data.find(row=>row[0]===code)[6]),old,code);
}
console.log("Checked",aprons,"apron diagrams");
console.log("Atlas passed",count,"runway ends,",links.length,"local links, code and city queries and empty results");
