let engine,materialMap=new Map(),shooting=false,resumeTime=0
fetch('engine.wasm').then(r=>r.arrayBuffer()).then(b=>WebAssembly.instantiate(b)).then(r=>{engine=r.instance.exports;materialMap.clear()}).catch(()=>{})
function surface(hex,fuzz){
let key=hex+fuzz;if(materialMap.has(key))return materialMap.get(key)
let c=document.createElement('canvas');c.width=c.height=96;let g=c.getContext('2d')
if(engine){let p=engine.material(parseInt(hex.slice(1),16),+fuzz);g.putImageData(new ImageData(new Uint8ClampedArray(engine.memory.buffer,p,96*96*4),96,96),0,0)}
else{let fill=g.createRadialGradient(32,21,0,48,48,48);fill.addColorStop(0,shade(hex,1.2));fill.addColorStop(.78,hex);fill.addColorStop(1,shade(hex,.72));g.fillStyle=fill;g.beginPath();g.arc(48,48,48,0,7);g.fill()}
materialMap.set(key,c);return c}
function orb(P,X,Y,Z,hex,fuzz=false){
let [x,y,D]=project(...P);if(D<1)return
let k=scale*zoom/D;faces.push([D-Z*.72,hex,null,0,[surface(hex,fuzz),x-X*k,y-Y*k,2*X*k,2*Y*k]])}
const skillNames=['Panah Fajar','Benteng Bara','Embun Bulan','Belati Angin','Meriam Ion','Gerhana']
const skillDesc=['Lima panah menyebar lalu berbelok ke sasaran.','Perisai tiga detik sambil menghantam lawan.','Pulihkan 35% HP seluruh regu.','Rentetan tujuh anak panah beracun.','Ledakan ion mengisi 35 energi tambahan.','Hentikan serangan musuh selama tiga detik.']
function start(kind,id,choice=0){
box.close();resetMotion();shooting=false;inspectCat=-1;let solo=kind===1,team=solo?[id]:R.team.slice(),stage=kind===2?id+10:chapter(),cap=kind===0?330+stage*163:solo?260+powerOf(id)*9:kind===2?1440+id*182:kind===4?540:180+stage*82
F={kind,id,team,choice,stage,cap,hp:cap,life:{},idx:0,t:0,cd:0,evade:0,ifr:0,skill:{},energy:kind===0&&choice?55:12,cycle:0,anim:0,burst:0,combo:0,angle:0,warning:0,stun:0,charge:2.1,style:0,shots:[],title:solo?'Bayang '+nameOf(id):kind===2?'Menara '+(id+1):kind===4?'Simulasi SERA':kind===3?'Pemburu SERA':chapters[id][2],task:0,dashes:0}
for(let i of team){F.life[i]=maxLife(i)+(kind===0&&!choice?20:0);F.skill[i]=0}
px=0;pz=3.6;ex=0;ez=-3.6;face=pi;cam=0;ca=1;sa=0;dead=0;hit=quake=0;warning=false;trail=[];particles=[];sparks=[]
$('game').className='duel';$('world').style.backgroundImage='url(era5.webp)';$('world').style.filter='none';$('enemyName').textContent=F.title
unitHUD();combatHUD();tone(185,.35)
}
function actor(){return F.team[F.idx]}
function unitHUD(){
$('switches').innerHTML=F.team.map((k,j)=>btn(pic(k)+'<span>'+nameOf(k)+'<small id="life'+j+'"></small></span>','swapFighter('+j+')',j===F.idx?'selected':'',F.life[k]<=0)).join('')}
function combatHUD(){
let f=F,i=actor()
caption('healthText',Math.ceil(f.hp)+' / '+f.cap)
$('enemyHP').style.width=100*f.hp/f.cap+'%'
for(let j=0;j<f.team.length;j++)caption('life'+j,Math.ceil(f.life[f.team[j]])+' HP')
caption('powerShot',f.skill[i]>0?Math.ceil(f.skill[i])+' dtk':skillNames[i])
caption('dash',f.evade>0?f.evade.toFixed(1):'Elak')
caption('nova',f.energy>=100?'NOVA':Math.floor(f.energy)+'%')
$('nova').classList.toggle('charged',f.energy>=100)
let alert=f.stun>0?'SERA terhenti':f.warning>0?['KELUAR DARI LINGKARAN','HINDARI RENTETAN','JAUHI JALUR MERAH'][f.style]:f.ifr>.6?'Perisai aktif':f.kind===1?'Gunakan jurus dan elak setidaknya sekali':f.t<5?'Tahan Panah • Geser joystick untuk bergerak':f.combo>2?'Kombo ×'+f.combo:''
caption('danger',alert)}
function swapFighter(j){if(!F||box.open||F.life[F.team[j]]<=0||j===F.idx||!Number.isInteger(F.team[j])||(F.swapLock>0&&F.life[actor()]>0))return;F.swapLock=.75;F.idx=j;F.ifr=Math.max(F.ifr,.29);F.energy=Math.min(100,F.energy+4);F.anim=.31;unitHUD();spray(px,1,pz,aqua,22);tone(600)}
function direction(){
let x=ax+(keys.KeyD||keys.ArrowRight||0)-(keys.KeyA||keys.ArrowLeft||0),z=az+(keys.KeyS||keys.ArrowDown||0)-(keys.KeyW||keys.ArrowUp||0),l=dist(x,z)
return l>.1?[x/l,z/l]:[0,0]}
function evade(){
if(!F||F.evade>0||box.open)return
let [x,z]=direction()
if(!x&&!z)x=px>0?-1:1
F.dx=x;F.dz=z;F.dash=.21;F.ifr=Math.max(F.ifr,.46);F.evade=1.3;F.dashes++;tone(310,.15);spray(px,.5,pz,aqua,14)}
function launch(x,z,a,speed,power,col,bad=false,arc=0){
let list=F.shots;if(list.length>=120)return
list.push({x,z,vx:sin(a)*speed,vz:cos(a)*speed,power,col,bad,arc,life:1.75,t:0})}
function fire(type=0){
if(!F||box.open)return
let f=F,i=actor(),damage=powerOf(i)*(1+.075*(unit(i).rank||0)),angle=Math.atan2(ex-px,ez-pz)
if(type===0&&f.cd>0||type===1&&f.skill[i]>0||type===2&&f.energy<100)return
let count=1,speed=16,col=cloaks[i]
f.anim=.34;f.cycle++;f.cd=.34
if(type===0){if(f.cycle%4===0){count=2;damage*=.8}if(f.cycle%3===0)damage*=1.4}
if(type===1){
f.skill[i]=5;f.task++;damage*=1.8;count=[5,2,1,7,3,3][i];col=aqua
if(i===1)f.ifr=3
if(i===2)for(let j of f.team)if(f.life[j]>0)f.life[j]=Math.max(f.life[j],Math.min(maxLife(j),f.life[j]+Math.ceil(maxLife(j)*.35)))
if(i===4)f.energy=Math.min(100,f.energy+35)
if(i===5)f.stun=3
}
if(type===2){f.energy=0;f.burst=.8;f.ifr=1.25;count=12;damage*=1.48;col='#ffdb78';speed=13;f.stun=1.1;shake(.12)}
for(let k=0;k<count;k++){let off=(k-(count-1)/2)*(type===2?.37:.18);launch(px,pz,angle+off,speed,damage,col,false,off)}
spray(px,1.3,pz,col,type?24:7);tone(type===2?980:420+f.cycle%4*70,.12)}
function shake(v){quake=Math.max(quake,v)}
function hurt(){
let f=F;if(f.ifr>0)return
let i=actor(),n=Math.round((f.kind===1?13:13+f.stage*2)*(i===1?.71:1));f.life[i]=Math.max(0,f.life[i]-n);f.combo=0;f.ifr=.68;shake(.18);tone(97,.26);spray(px,1,pz,red,22)
let [x,y]=project(px,2,pz);burst(x,y,'−'+n,5)
if(!f.life[i]){let j=f.team.findIndex(k=>f.life[k]>0);if(j>=0)swapFighter(j)}}
function moveShots(dt){
let arr=F.shots,ptr=engine?.shots(),buf=engine?new Float32Array(engine.memory.buffer,ptr,768):null
for(let k=0;k<arr.length;k++){
let p=arr[k];p.ox=p.x;p.oz=p.z
if(!p.bad){let a=Math.atan2(ex-p.x,ez-p.z)+p.arc*Math.max(0,1-p.t*4),v=dist(p.vx,p.vz);p.vx=sin(a)*v;p.vz=cos(a)*v}
if(buf)buf.set([p.x,p.z,p.vx,p.vz,p.life,p.t],k*6)
else {p.x+=p.vx*dt;p.z+=p.vz*dt;p.t+=dt;p.life-=dt}}
if(buf)engine.advance(ptr,arr.length,dt)
for(let k=arr.length-1;k>=0;k--){
let p=arr[k],j=k*6
if(buf){p.x=buf[j];p.z=buf[j+1];p.life=buf[j+4];p.t=buf[j+5]}
let x=p.bad?px:ex,z=p.bad?pz:ez,r=p.bad?.56:1
if(engine?engine.contact(p.ox,p.oz,p.x-p.ox,p.z-p.oz,x,z,r):dist(p.x-x,p.z-z)<r){
if(p.bad)hurt()
else{
let n=Math.round(p.power*(1+Math.min(.35,F.combo*.015)));F.hp=Math.max(0,F.hp-n);F.combo++;F.energy=Math.min(100,F.energy+6)
hit=.088;spray(ex,1,ez,p.col,7)
let [u,v]=project(ex,2.35,ez);if(F.combo%2||arr.length<4)burst(u,v,''+n,3)
}
arr.splice(k,1)
}else if(p.life<0)arr.splice(k,1)}
}
function updateCombat(dt){
let f=F;f.t+=dt;let [dx,dz]=direction()
for(let k of ['swapLock','cd','evade','ifr','anim','burst','dash'])f[k]=Math.max(0,(f[k]||0)-dt)
for(let i of f.team)f.skill[i]=Math.max(0,f.skill[i]-dt)
if(f.dash>0){dx=f.dx*3.5;dz=f.dz*3.5}
run=dx||dz?1:0;walk+=run*dt*13
px=clamp(px+dx*dt*5,-6.25,6.25);pz=clamp(pz+dz*dt*5,-4.45,4.45)
if(f.dash>0)spray(px,.7,pz,aqua,2)
if(shooting||keys.KeyJ)fire()
face=Math.atan2(ex-px,ez-pz)
if(f.stun>0)f.stun-=dt
else if(f.warning>0){
f.warning-=dt
if(f.warning<=0){
if(f.style===0){if(dist(px-f.tx,pz-f.tz)<2.2)hurt();spray(f.tx,.55,f.tz,rose,38)}
if(f.style===1)for(let i=-4;i<=4;i++)launch(ex,ez,f.angle+i*.22,6+age(),0,red,true)
if(f.style===2){if(engine?engine.contact(ex,ez,f.tx-ex,f.tz-ez,px,pz,1.13):dist(px-f.tx,pz-f.tz)<2)hurt();ex=f.tx;ez=f.tz;spray(ex,.6,ez,rose,28)}
f.charge=Math.max(.58,1.48-f.stage*.07);tone(126,.2)}
}else{
ex+=dt*1.45*(4.1*sin(f.t*.79)-ex);ez+=dt*1.7*(-2.3+.89*cos(f.t*1.57)-ez)
f.charge-=dt
if(f.charge<=0){f.style=(f.style+1)%3;f.warning=1.22-age()*.08;f.tx=px;f.tz=pz;f.angle=Math.atan2(px-ex,pz-ez);tone(208,.21)}}
moveShots(dt)
if(!f.hp||!f.team.some(i=>f.life[i]>0)){finish(f.hp<=0);return}
combatHUD()}
function showStage(dt){
let f=F
if(!box.open){updateCombat(dt);if(F!==f)return}
zoom=18;cam=0;sa=0;ca=1;side=false;sw=w/2+quake*(rand()-.5)*42;viewY=h*.56;scale=Math.min(w/16.2,h/10.6)
hit=Math.max(0,hit-dt);quake=Math.max(0,quake-dt);warning=f.warning>0
let g=ctx.createLinearGradient(0,h*.16,0,h);g.addColorStop(0,'#16113300');g.addColorStop(.36,'#332258');g.addColorStop(1,'#0e0e2a');ctx.fillStyle=g;ctx.fillRect(0,h*.16,w,h)
for(let k=-6;k<=6;k++)line([k,.01,-5],[k,.01,5],.015,'#626291')
for(let k=-5;k<=5;k++)line([-6.5,.01,k],[6.5,.01,k],.017,'#626291')
if(f.warning>0){
if(f.style===0){ring(f.tx,f.tz,2.2,red);ring(f.tx,f.tz,Math.min(f.warning,1)*2.2,'#ffae55')}
else if(f.style===1){for(let j=-4;j<=4;j++)line([ex,.12,ez],[ex+sin(f.angle+j*.22)*9,.12,ez+cos(f.angle+j*.22)*9],.035,rose)}
else line([ex,.06,ez],[f.tx,.06,f.tz],1.7,'#cd2857')}
monster();let j=actor()
if(f.ifr>0)ring(px,pz,1.02,aqua)
hero(px,pz,j,face,.94,f.anim)
if(f.burst>0)ring(px,pz,10*(.82-f.burst),gold)
}
function shotEffects(){
let f=F
ctx.save();ctx.globalCompositeOperation='lighter';ctx.lineCap='round'
for(let p of f.shots){
let height=p.bad?.95:1.36+Math.abs(p.arc)*sin(p.t*6)*.62
let [x,y]=project(p.x,height,p.z),[x0,y0]=project(p.x-p.vx*.105,height,p.z-p.vz*.105),a=Math.atan2(y-y0,x-x0)
for(let j of [10,4,1.6]){ctx.globalAlpha=j===10?.23:.92;ctx.strokeStyle=j<2?'#ffffef':p.col;ctx.lineWidth=j;ctx.beginPath();ctx.moveTo(x0,y0);ctx.lineTo(x,y);ctx.stroke()}
ctx.fillStyle='#fff6c5';ctx.beginPath();ctx.moveTo(x+8*cos(a),y+8*sin(a));ctx.lineTo(x+4*sin(a),y-4*cos(a));ctx.lineTo(x-4*sin(a),y+4*cos(a));ctx.fill()}
if(f.burst>0){ctx.globalAlpha=f.burst*.43;ctx.fillStyle='#ffc33d';ctx.fillRect(0,0,w,h)}
ctx.restore()}
function pauseCombat(){shooting=false;resetMotion();modal('Jeda','<p>Joystick untuk bergerak. Tahan Panah untuk rangkaian tembakan. Hindari tanda merah dan kumpulkan energi untuk Nova.</p>'+btn('Lanjut','box.close()','gold')+btn('Mundur','home()'))}
function fightKey(e){keys[e.code]=1;if(e.repeat)return;let map={KeyK:()=>fire(1),KeyL:()=>fire(2),Space:evade,Escape:pauseCombat,Digit1:()=>swapFighter(0),Digit2:()=>swapFighter(1),Digit3:()=>swapFighter(2)};map[e.code]?.()}
