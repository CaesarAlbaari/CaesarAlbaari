let W,objects=[],buildings=[],touch=null,near=null,trail=[],tags=[],timer=0,running=false,started=false,angles=0
const distance=o=>dist(px-o.x,pz-o.z),region=()=>chapter()%6,colors=['#ffbf4a','#79fcff','#f28cff'],glyph=['Surya','Bulan','Bintang']
const routes=[
[-2,5,-7,1,6,1,0,-5,0,-12,'01'],
[3,6,8,0,-7,-3,-2,2,-6,-12,'210'],
[-4,4,-8,-4,1,0,8,-4,6,-12,'102'],
[2,4,-8,1,8,-4,-2,-6,-5,-12,'201'],
[-3,5,7,2,-7,-3,3,-5,4,-12,'120'],
[2,5,-7,-4,7,-4,0,1,0,-12,'021']]
const people=['Mira','Orin','Suster Ilya','Sang Juru Mudi','Arsiparis','Penjaga Laut']
const clues=['Sentuh matahari sebelum bulan.','Mulai dari bintang, lalu bulan. Akhiri dengan matahari.','Bulan membuka jalan bagi matahari. Bintang menutupnya.','Bintang muncul sebelum matahari. Bulan datang terakhir.','Bulan memanggil bintang. Matahari membakar jejak terakhir.','Bangunkan matahari, susul dengan bintang. Biarkan bulan beristirahat hingga akhir.']
const treasures=['Kunci tembaga','Peta pasang','Lonceng garam','Kompas utara','Cakram tua','Botol hujan']
function resetMotion(){ax=az=run=0;running=false;keys={};touch=null;$('thumb').style.transform=''}
function restoreField(){
if(!R.world||R.world.chapter!==R.done)R.world={chapter:R.done,x:0,z:10,face:pi,cam:0,met:false,opened:false,code:'',victory:false}
if(W!==R.world)track='';W=R.world;px=W.x;pz=W.z;cam=W.cam;face=W.face;trail=[];near=null
let i=region(),a=routes[i],point=(type,name,x,z)=>({type,name,x,z})
objects=[point('npc',people[i],a[0],a[1]),point('gate',R.done===10?'Menara':'Gerbang',a[8],a[9]),point('chest','Peti',i%2?-8:8,7),point('mob','Patroli',a[8],-8)]
if(R.done<10)for(let k=0;k<a[10].length;k++)objects.push(point('r'+k,glyph[k],a[2+k*2],a[3+k*2]))
buildings=[]
for(let j of [-1,1])for(let k=0;k<6;k++)buildings.push([j*(11.8+sin(k*7+i)*.7),10-k*4.8,2.8+(k+i)%3])
for(let j of [-1,1])buildings.push([j*5,12.8,2.5],[j*5,5.5,2.25])
outskirts();buildings=buildings.filter(([x,z])=>objects.every(o=>dist(x-o.x,z-o.z)>3.25))
$('world').style.backgroundImage='url(era'+age()+'.webp)';$('world').style.filter='none'
$('chapter').textContent=R.done===10?'EPILOG · NEKO MIRAGE':'ZAMAN '+(age()+1)+'  /  BAB '+pad(chapter()+1)
$('place').textContent=title(i)
$('tutorial').textContent=matchMedia('(pointer: coarse)').matches?'Gerakkan joystick · Geser layar untuk memutar kamera':'WASD untuk bergerak · Geser kamera · E untuk aksi · Shift untuk lari'
hud()
}
function sequence(){return routes[region()][10]}
function solved(){return R.done===10||W.code===sequence()}
function activeObjects(){return objects.filter(o=>!(W.opened&&o.type==='chest'||W.victory&&o.type==='mob'))}
function objective(){
if(track)return objects.find(o=>o.type===track);if(R.done===10)return objects[1]
if(!W.met)return objects[0]
if(!solved())return objects[4+Number(sequence()[W.code.length])]
return W.victory?objects[1]:objects[3]}
function caption(id,value){let e=$(id);if(e.textContent!==value)e.textContent=value}
function hud(){
let target=objective(),a=Math.atan2(target.x-px,target.z-pz)-cam
let arrow=['↓','↘','→','↗','↑','↖','←','↙'][(8+Math.round(a*4/pi))%8]
let goal=track?'Cari '+target.name:!track&&!solved()&&W.met?'Segel '+W.code.length+'/'+sequence().length+' · Lihat petunjuk':(target.type==='npc'?'Temui ':target.type==='mob'?'Hadapi ':'Masuki ')+target.name
caption('mission',(!track&&!solved()&&W.met?'◇ ':arrow+' ')+goal+(!track&&!solved()&&W.met?'':' · '+Math.round(distance(target))+' m'))
near=activeObjects().filter(o=>distance(o)<(o.type==="air"?5.5:2.35)).sort((a,b)=>distance(a)-distance(b))[0]
$('use').className=near?'ready':''
caption('use',near?({npc:'Bicara',gate:'Masuk',mob:'Lawan',chest:'Buka'}[near.type]||(near.type[0]==='r'&&near.type.length===2?'Sentuh':'Periksa')):'Aksi')
}
function party(){openMenu()}
function units(){
resetMotion();modal('Regu pengelana','<div class=row><b style="color:#ffcf66">'+Math.floor(s.cash).toLocaleString('id-ID')+' koin</b><small>'+s.gem+' kristal · '+owned()+'/6 kucing</small></div>'+R.team.map(i=>row(i)).join('')+'<div class=tools>'+btn('Formasi','roster()')+btn('Markas','camp()')+btn('Jurnal','atlas()')+btn('Peta','guide()')+btn('Grafis · '+(R.eco?'Hemat':'Halus')+(fps?' · '+fps+' FPS / '+cpuCost.toFixed(1)+' ms':''),'eco()')+btn('Panggil','summon()')+'</div><small>Ketuk potret untuk ganti skin dan mengikuti ujian. Anggota pertama menjadi pemimpin saat menjelajah.</small>'+btn('Lanjut berjalan','box.close()','gold'))
}
function guide(){
resetMotion()
const pin=(o,sym,col)=>'<span style="left:'+(50+o.x*1.28)+'%;top:'+(50+o.z*1.39)+'%;color:'+col+'"><i>'+sym+'</i>'+(o.name==='Kamu'?'':o.name)+'</span>'
modal(title(region()),btn('Jejak laut purba · '+W.found.length+'/4','expedition()','gold')+'<div id=map>'+activeObjects().filter(o=>o.type!=='mob'||solved()).map(o=>pin(o,/^r[0-2]$/.test(o.type)?'◆':o.type==='gate'?'⛩':o.type==='mob'?'⚔':'●',/^r[0-2]$/.test(o.type)?colors[+o.type[1]]:'#fff1cb')).join('')+pin({name:'Kamu',x:px,z:pz},'▲','#62ffb7')+'</div><b>'+chapters[chapter()][1]+'</b><span>'+(R.done===10?ending():!W.met?'Bicaralah dengan '+people[region()]+'.':!solved()?clues[region()]+' ('+W.code.length+' / '+sequence().length+')':!W.victory?'Kalahkan patroli di depan gerbang.':'Lewati gerbang untuk menghadapi penjaga.')+'</span><small>▲ menunjukkan posisimu. Utara di atas. Ketuk tanah untuk berjalan. Dekati objek lalu tekan Aksi atau E.</small>'+btn('Hadap utara','cam=W.cam=0;save();box.close()')+btn('Kembali','box.close()','gold'))
}
function epilogue(){modal('Hujan pertama','<p>'+ending()+'</p>'+btn('Jelajahi laut','box.close()','gold'))}
function useObject(){
if(F||box.open)return
hud();let o=near;resetMotion()
if(!o){say('Dekati objek untuk berinteraksi');return}
let i=region(),t=o.type
face=W.face=Math.atan2(o.x-px,o.z-pz)
if(o.type==="air"&&distance(o)<5.5||distance(o)<2.35){if(inspect(o))return}
if(t==='npc'){
if(R.done===10)return epilogue()
modal(people[i],'<p>'+chapters[chapter()][3]+'</p><div class=line>“'+clues[i]+'”</div><small>Datangi setiap segel dan sentuh sesuai urutan. Peta menyimpan petunjuk ini.</small>'+btn('Terima petunjuk','W.met=true;save();box.close();hud()','gold'))
}else if(t==='chest'){
W.opened=true;earn(90+20*i);s.gem++;R.team.forEach(j=>xp(j,15));tone(920,.35);spray(o.x,1,o.z,gold,28);say(treasures[i]+' · +'+(90+20*i)+' koin · +15 XP · +1 kristal')
}else if(t==='mob'){if(!solved())return say('Segel melindungi patroli. Periksa peta.');start(3,chapter())}
else if(t==='gate'){
if(R.done===10)return start(2,R.record)
if(!solved())return say('Gerbang masih tersegel')
if(!W.victory)return say('Kalahkan patroli di depan gerbang')
dialogue(0)
}else{
if(!W.met)return say('Tanyakan urutan segel kepada '+people[i])
if(solved())return say('Semua segel sudah menyala')
if(sequence()[W.code.length]===t[1]){W.code+=t[1];tone(420+130*W.code.length,.32);spray(o.x,1,o.z,aqua,25);say(solved()?'Gerbang terbuka! Hadapi patroli.':o.name+' menyala · '+W.code.length+'/'+sequence().length)}
else{W.code='';tone(126,.4);say('Urutan keliru. Cek petunjuk di peta.')}
}
save();if(!F)hud()}
function joy(e){let r=$('stick').getBoundingClientRect(),x=e.clientX-r.left-r.width/2,z=e.clientY-r.top-r.height/2,m=Math.max(r.width*.34,dist(x,z));ax=x/m;az=z/m;touch=null;$('thumb').style.transform='translate('+ax*r.width*.32+'px,'+az*r.width*.32+'px)'}
bind($('stick'),joy,joy,()=>{ax=az=0;$('thumb').style.transform=''})
bind($('sprint'),()=>running=true,()=>{},()=>running=false)
let mx,my,drag=0
bind(c,e=>{mx=e.clientX;my=e.clientY;drag=0},e=>{if(F)return;let dx=e.clientX-mx;drag+=Math.abs(dx)+Math.abs(e.clientY-my);mx=e.clientX;my=e.clientY;if(inspectCat>=0){turning=true;inspectAngle+=dx*.012;return}if(drag>5)cam=W.cam=cam+dx*.007},e=>{
if(inspectCat>=0||F||drag>6||box.open)return
let r=c.getBoundingClientRect(),x=e.clientX-r.left,y=e.clientY-r.top
let pick=tags.find(v=>dist(v[0]-x,v[1]-y)<32)
if(pick){touch=[pick[2].x,pick[2].z,1.52];if(distance(pick[2])<2.35)useObject();return}
let b=(y-viewY)/scale,Z=clamp(b*zoom/Math.max(.2,.55*zoom+.835*b),-13,6),X=(x-sw)*(zoom-Z*.835)/scale/zoom
touch=[px+X*ca+Z*sa,pz-X*sa+Z*ca,.16]})
onkeydown=e=>{if(menuOpen())return;if(inspectCat>=0){if(e.code==="Escape")closeView();return}if(box.open)return;if(F){fightKey(e);return}if(e.repeat&&['KeyE','Space','KeyM','KeyP'].includes(e.code))return;keys[e.code]=1;if(['KeyE','Space'].includes(e.code)){e.preventDefault();useObject()}if(e.code==='KeyM')guide();if(e.code==='KeyP')party()}
onkeyup=e=>keys[e.code]=0
onblur=()=>{shooting=false;resetMotion();if(F&&!box.open)pauseCombat()}
function clearPath(x,z){
if(Math.abs(x)>33||z< -27||z>29)return false
if(!solved()&&z< -6.65&&Math.abs(x)<10.6)return false
if(Math.abs(x+25)<3.7&&((x+25)/3.7)**2+((z-4)/2.5)**2<1)return false
if(Math.abs(x-23)<5.36&&Math.abs(z-6)<1.04)return false
if(buildings.some(([u,v])=>Math.abs(x-u)<1.82&&Math.abs(z-v)<1.63))return false
return activeObjects().every(o=>o.type==='mob'||dist(x-o.x,z-o.z)>(o.type==='gate'?.9:1.06))}
function explore(dt){
if(box.open||menuOpen()){run=0;return}
if(keys.KeyQ||keys.KeyR)cam=W.cam=cam+((keys.KeyR||0)-(keys.KeyQ||0))*dt*2
ca=cos(cam);sa=sin(cam)
let x=ax+(keys.KeyD||keys.ArrowRight||0)-(keys.KeyA||keys.ArrowLeft||0),z=az+(keys.KeyS||keys.ArrowDown||0)-(keys.KeyW||keys.ArrowUp||0)
let dx=ca*x+sa*z,dz=-sa*x+ca*z
if(dist(dx,dz)>.08)touch=null
if(touch){dx=touch[0]-px;dz=touch[1]-pz;if(dist(dx,dz)<=touch[2]){dx=dz=0;touch=null}}
let d=dist(dx,dz);run=0
if(d>.08){
let speed=dt*(running||keys.ShiftLeft?7.4:4.45)
if(touch)speed=Math.min(d,speed)
dx*=speed/d;dz*=speed/d;face=W.face=Math.atan2(dx,dz)
let X=px,Z=pz
if(clearPath(px+dx,pz))px+=dx
if(clearPath(px,pz+dz))pz+=dz
let moved=dist(px-X,pz-Z)
if(!moved){touch=null;if(pz< -6.3&&!solved()&&timer<=0){say('Aktifkan segel untuk menurunkan penghalang');timer=3}}
else{run=1;walk+=moved*3.65;W.x=px;W.z=pz
if(!trail.length||dist(px-trail[0][0],pz-trail[0][1])>.18){trail.unshift([px,pz,face]);if(trail.length>22)trail.pop()}
if(!started){started=true;$('tutorial').textContent=''}
if(rand()<.3)sparks.push([px,.05,pz,0,1.6,0,'#ffcc88',.33])
}}
timer-=dt
let district=pz>16?'Lembah Kubah':px< -15?(pz< -7?'Pilar Senja':'Oasis Nila'):px>15?(pz< -7?'Pesisir Cahaya':'Bazar Tembaga'):pz< -16?'Dataran Tinggi':title(region())
caption('place',district)
let m=objects[3];m.x=m.x*.92+(routes[region()][8]+1.6*sin(clock*1.2))*.08
hud()
}
function floorPoly(points,col){
let a=points.map(p=>project(p[0],.01,p[1]))
if(a.some(p=>p[2]<.45))return
ctx.fillStyle=col;ctx.beginPath();for(let p of a)ctx.lineTo(p[0],p[1]);ctx.closePath();ctx.fill()}
function terrain(){
let y=viewY-.55/.835*scale*zoom
let g=ctx.createLinearGradient(0,y,0,h)
g.addColorStop(0,'#ffb56500');g.addColorStop(.18,['#feba72','#f2b392','#c9b1df','#f79e5e','#eda9cb','#85e9da'][region()]);g.addColorStop(1,['#b74941','#933952','#66448f','#923141','#733a69','#29577e'][region()]);ctx.fillStyle=g;ctx.fillRect(0,y,w,h)
for(let i=Math.floor(px/2)*2-18;i<=px+18;i+=2)for(let j=Math.floor(pz/2)*2-18;j<=pz+18;j+=2){
if(!visible(i,j,18))continue
let n=.5+.5*sin(456*i+23*j)
if((i-px)*sa+(j-pz)*ca>6.6)continue
let x=i+.45*n,z=j+.53*cos(i+j*9)
floorPoly([[x,z],[x+.34+n,z-.14],[x+1.44*n,z+.11],[x-.22,z+.18]],n>.5?'#ffefaa38':'#70173723')
}
for(let j=-26;j<30;j++)if(visible(0,j,20))for(let k=-1;k<=0;k++)floorPoly([[k*1.3,j],[k*1.3+1.25,j],[k*1.3+1.25,j+.94],[k*1.3,j+.94]],j%2?'#70264543':'#832a402e')
for(let j=-28;j<29;j++)for(let k of [3,-2,-10,16])if(visible(j,k,19))floorPoly([[j,k],[j+.94,k],[j+.94,k+1.26],[j,k+1.26]],'#ffdb8842')
}
function house(x,z,H){
let Z=(x-px)*sa+(z-pz)*ca
if(Z>1.35||!visible(x,z,24,3))return
let xx=project(x,0,z)[0];if(xx< -scale*3||xx>w+scale*3)return
let {b}=model(x,0,z,0),col=['#b45b57','#48618c','#7e648f','#bf6646','#7f4a80','#318587'][region()]
b(0,H*.5,0,3,H,2.5,col,4,.92)
let dd=dist(x-px,z-pz)
if(dd<12){
b(0,.14,0,3.22,.28,2.68,'#61243a')
b(0,H-.26,0,3.02,.11,2.66,gold)
b(0,.1,1.63,1.54,.18,.83,'#f5b670')
b(0,.21,1.52,1.29,.17,.58,'#eb8e55')
for(let j of [-1,1]){
b(j*.52,.94,1.34,.105,1.86,.15,gold)
b(j*.12,.84,1.37,.07,.19,.12,gold)
b(j*.98,1.5,1.33,.052,.7,.04,ink)
b(j*.98,1.5,1.34,.48,.057,.04,ink)
b(j*1.27,.8,1.79,.084,1.73,.091,'#603045')
b(j*1.24,1.53,1.92,.17,.37,.18,'#ffd768',5,.75)
b(j*1.15,.32,1.42,.51,.62,.51,'#ce6747',6,.72)
b(j*1.15,.64,1.42,.43,.08,.43,gold,6)}
if(H>3){
b(0,2.86,1.22,1.2,.58,.1,'#2cf6ed');b(0,2.86,1.34,.07,.64,.09,ink)
b(0,2.52,1.41,1.72,.14,.44,navy)}
}
b(0,H,0,3.17,.21,2.76,'#412343')
if(dd>13)return
if(region()===2||region()===4){
for(let i of [-1,1])b(i*.84,H+.94,0,.84,1.88,.93,region()===2?'#cebfff':'#674389',5,.04)
}else b(0,H+.46,0,2.6,.9,2.42,'#653058',8,.64)
b(0,H+1.16,0,1.68,.62,1.58,'#f8af50',8,.03)
b(0,.83,1.26,.85,1.68,.13,'#3b1b38')
for(let j of [-1,1]){
b(j*.98,1.5,1.24,.37,.63,.1,'#ffd67e')
b(j*1.49,1.42,0,.09,.74,.46,aqua)}
b(0,1.97,1.45,2.74,.18,1.13,x>0?'#197f89':'#c42c54')
for(let j of [-1,0,1])b(.78*j,1.81,1.96,.34,.33,.12,gold,4,.5)}
function placeObject(o){
let {x,z,type:t}=o,[u,v,D]=project(x,0,z)
if(D<1.6||D>35||u< -160||u>w+160)return
let {b,line:L}=model(x,0,z,0),high=2.42,col='#fff1cd',a=objective()===o&&t[0]!=='r'
ground(x,z,.8,'#48133644')
let landmark=outpost(o)
if(landmark){high=landmark;col=aqua}
else if(t==='npc'){
let r=run;run=0;hero(x,z,[4,3,2,1,5,0][region()],Math.atan2(px-x,pz-z),.83,0);run=r
}else if(t==='mob'){if(!solved())return;ex=x;ez=z;monster();col='#ff97a7';high=2}
else if(t==='gate'){
for(let j of [-1,1]){b(j*1.53,2,0,.79,4,.91,navy);b(j*1.53,4.48,0,.91,.97,1,gold,4,0);b(j*1.53,2,.53,.19,3,.08,aqua)}
b(0,3.72,0,4,.58,1,navy);b(0,4.11,0,3.66,.26,.76,gold)
for(let j=0;j<16;j++){let a=j*pi/8;L([1.17*cos(a),1.81+sin(a)*1.63,0],[1.17*cos(a+pi/8),1.81+sin(a+pi/8)*1.63,0],.14,solved()?aqua:rose)}
high=4.72
}else if(t==='chest'){b(0,.36,0,1.26,.72,.93,'#852841');b(0,.78,0,1.37,.31,.99,gold);b(0,.52,.5,.32,.33,.12,aqua);for(let j of [-1,1])b(j*.43,.51,0,.092,.91,1.03,gold);high=1.22}
else{
let k=+t[1],lit=W.code.includes(t[1]);col=lit?aqua:colors[k]
b(0,.2,0,1.53,.4,1.53,ink,8,.79);b(0,.76,0,.87,1.12,.87,navy,6,.73);b(0,1.3,0,1.08,.13,1.08,col,6)
let crystal=model(x,1.95+.14*sin(clock*2+k),z,clock)
crystal.b(0,.23,0,.88,.57,.88,col,5,.05);crystal.b(0,-.26,0,.04,.48,.04,col,5,22)
if(lit)ring(x,z,1,aqua);high=2.85
}
if(a||distance(o)<12||t[0]==='r'){
let p=project(x,high,z);tags.push([p[0],p[1]-16,o,a?gold:col,a])}
}
function field(dt){
if(dt>.05){explore(dt/2);explore(dt/2)}else explore(dt)
side=false;ca=cos(cam);sa=sin(cam);zoom=11;sw=w/2;viewY=h*.63;scale=Math.min(w/8.6,h/10.8)
tags=[];terrain()
for(let p of buildings)house(...p)
scenery()
if(!solved())for(let j=-10;j<10;j++){if(!visible(j,-7,21))continue;
let {b}=model(j+.5,0,-7);b(0,.24,0,.98,.48,.6,navy);b(0,.62,0,1,.12,.23,rose)
if(j%3===0)b(0,1,0,.34,2,.41,gold,4,.5)
}
for(let o of activeObjects())placeObject(o)
for(let k=2;k>0;k--){
let p=trail[k*10]||[px+(k===1?-1:1)*1.66*ca+1.64*sa,pz+1.64*ca-(k===1?-1:1)*1.66*sa,face]
if(dist(p[0]-px,p[1]-pz)>.87)hero(p[0],p[1],R.team[k],p[2],.69,0)
}
hero(px,pz,R.team[0],face,1.04,0)
if(touch)ring(touch[0],touch[1],.4,aqua)
}
function labels(){
ctx.textAlign='center';ctx.font='bold '+(w<550?12:14)+'px system-ui'
for(let [x,y,o,col,a] of tags.sort((i,j)=>Number(i[4])-Number(j[4]))){
if(y<50||y>h-65)continue
let txt=(a?'◆  ':'')+o.name+(/^r[0-2]$/.test(o.type)&&W.code.includes(o.type[1])?' ✓':'')
let r=ctx.measureText(txt).width/2+11;ctx.fillStyle='#150e27e8';ctx.beginPath();ctx.roundRect(x-r,y-14,r*2,27,10);ctx.fill();ctx.fillStyle=col;ctx.fillText(txt,x,y+4)
}}
home();openMenu();lastFrameSample=performance.now();scheduleFrame()
setInterval(save,3000);addEventListener('pagehide',save);document.addEventListener('visibilitychange',()=>{resetMotion();save()})
