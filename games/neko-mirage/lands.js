const outposts=[
['air','Oasis',-25,4],['market','Bazar',23,6],['ruin','Reruntuhan',-22,-17],['beacon','Mercusuar',24,-15],['vault','Kubah',0,25]]
const charms=['Mutiara','Lensa','Prasasti','Nyala']
let track='',props=[],rocks=[],palms=[],hintText=''
function outskirts(){
W.found??=[];W.vault??=false
for(let [type,name,x,z] of outposts)objects.push({type,name,x,z})
for(let j of [-1,1]){
for(let z of [-23,-18,18,23])buildings.push([j*12,z,2.8+sin(z)])
for(let x of [18,23,28])buildings.push([x,11,2.75+cos(x)])
}
for(let k=0;k<7;k++)buildings.push([-10+k*3.4,-23,3.3+sin(k)])
props=[];rocks=[];palms=[]
for(let j of [-1,1]){
for(let k of [-18,-9,0,9,18,25]){props.push([j*15.7,k]);props.push([j*3.1,k+.43])}
for(let k of [-5,3,10,17])palms.push([j*9.25,k])
}
for(let a=0;a<7;a++)palms.push([-25+6*cos(a*1.16),4+5*sin(a*1.16)])
for(let k=0;k<50;k++){let x=-32+((k*29)%64),z=-24+((k*43)%52);if(Math.abs(x)>16||Math.abs(z)>17)rocks.push([x,z,.65+.42*sin(k*9)])}
for(let x=-36;x<=36;x+=4)for(let j of [-1,1])rocks.push([x,j*32,3+sin(x)])
for(let z=-32;z<=32;z+=4)for(let j of [-1,1])rocks.push([j*37,z,3+cos(z)])
}
function expedition(){
let items=outposts.map(([t,n,x,z],i)=>btn((W.found.includes(i)||i===4&&W.vault?'✓ ':'')+n+' · '+Math.round(dist(px-x,pz-z))+' m','track=\''+t+'\';box.close()','choice')).join('')
modal('Jejak laut purba','<p>Empat benda membentuk kunci Kubah Selatan. Kumpulkan semuanya sebelum meninggalkan bab ini. Pilih lokasi untuk memasang penunjuk arah.</p><b>'+W.found.length+'/4 · '+(W.found.map(i=>charms[i]).join(' · ')||'Belum ada temuan')+'</b>'+items+btn('Kembali ke misi utama','track=\'\';box.close()','gold'))
}
function inspect(o){
let i=outposts.findIndex(a=>a[0]===o.type)
if(i<0)return false
if(track===o.type)track=''
if(i===4){
if(W.vault){say('Kubah ini sudah terbuka');return true}
if(W.found.length<4){expedition();return true}
W.vault=true;earn(350);s.gem+=4;R.stars++;R.team.forEach(n=>xp(n,65));save();tone(830,.44)
modal('Kubah Selatan','<p>Air tawar memancar dari celah batu. Di dasarnya ada nama setiap desa yang pernah dihapus istana.</p><b>+350 koin · +4 kristal · +1 lencana · +65 XP tiap anggota</b>'+btn('Lanjutkan','box.close()','gold'));return true}
if(W.found.includes(i)){expedition();return true}
const tests=[
['Di bawah daun palma, tiga riak bergerak berlawanan arah. Hanya satu yang melawan angin dari barat.','Ke timur','Ke barat',1],
['Pedagang menukar dua keping kaca dengan satu lensa. Tiga lensa memerlukan berapa keping?','Enam','Lima',0],
['Tulisan di pilar berulang setiap tiga lambang. Ombak, bulan, bintang, ombak, bulan…','Ombak','Bintang',1],
['Penjaga berbisik, “Padamkan cahaya yang tak punya bayangan sendiri.”','Pantulan di cermin','Obor di menara',0]]
let a=tests[i]
modal(o.name+' · '+charms[i],'<p>'+a[0]+'</p>'+[0,1].map(k=>btn(a[k],k===a[3]?'collect('+i+')':'box.close();say(\'Belum tepat. Coba lagi.\')','choice')).join(''));return true}
function collect(i){if(W.found.includes(i))return;W.found.push(i);save();box.close();tone(780);say(charms[i]+' diperoleh · '+W.found.length+'/4');spray(px,1,pz,gold,18);if(W.found.length===4)track='vault'}
function visible(x,z,range=20,margin=2){
let X=x-px,Z=z-pz,d=X*sa+Z*ca
if(d>5||X*X+Z*Z>range*range)return false
return Math.abs(X*ca-Z*sa)<w*(zoom-.835*d)/2/scale/zoom+margin}
function scenery(){
for(let [x,z,s] of rocks)if(visible(x,z,28)){
let {b}=model(x,0,z,x);b(0,s*.49,0,s*1.4,s,1.32*s,'#9e4b50',5,.59)
if(s>1.5)b(0,s,0,s*.87,.33,s*.88,'#ed8a58',5,.7)}
for(let [x,z] of props)if(visible(x,z,13)&&dist(x-px,z-pz)>1){
let {b,line:L}=model(x,0,z)
L([0,0,0],[0,2.33,0],.085,ink);L([0,2.27,0],[.54,2.27,0],.09,gold)
b(.44,1.94,0,.31,.5,.29,'#ffce54',5,.8);b(.44,1.67,0,.32,.09,.32,red)
b(0,.17,0,.43,.34,.43,navy,5,.6)}
for(let [x,z] of palms)if(visible(x,z,19)&&dist(px-x,pz-z)>1.3){
let {b,line:L,pt}=model(x,0,z,x)
L([0,0,0],[.25,2.8,0],.24,'#87404a')
for(let j=0;j<7;j++){
let a=j*.898+.06*sin(clock+x),u=cos(a),v=sin(a)
poly([pt(.25,2.8,0),pt(.25+u*.91-v*.35,3.13,v*.91+u*.35),pt(.25+1.8*u,2.28+.3*sin(j),1.8*v),pt(.25+u*.91+v*.35,3.13,v*.91-u*.35)],j%2?'#148e81':'#43c29b')}
b(.32,2.62,0,.45,.47,.45,'#e68338',6)}
}
function outpost(o){
let {x,z,type:t}=o,i=outposts.findIndex(a=>a[0]===t)
if(i<0)return 0
let {b,line:L}=model(x,0,z),high=3
if(!i){
for(let j=0;j<3;j++)b(0,.04+j*.04,0,8.8-j*1.3,.07,6.3-j*.91,['#ffe590','#18aebe','#48e0d9'][j],14)
b(0,.5,0,1.23,.82,1.23,navy,7,.8)
b(0,1.18,0,.91,1.06,.91,'#e3faff',7,.1);high=2
}else if(i===1){
for(let j of [-1,0,1]){
let X=j*3.7;b(X,.48,0,3.1,.94,1.42,'#7b3045')
for(let k of [-1,1])L([X+k*1.35,0,0],[X+k*1.35,2.56,0],.13,gold)
for(let k=-3;k<=3;k++){b(X+k*.46,2.45,0,.46,.24,2.5,k%2?'#ffcb80':'#c02454')
b(X+k*.37,1.11,.22,.33,.38,.36,[aqua,red,gold][(k+3)%3],5,.55)}}}
else if(i===2){
for(let k of [-3,-1.6,1.6,3]){let H=3.8+sin(k);b(k,H/2,0,1,H,1,'#a55e55',6,.77);b(k,H,0,1.4,.4,1.3,gold);b(k,H*.6,0,.96,.12,.91,aqua)}
b(0,1,0,1,2,.7,ink);b(0,1.3,.4,.52,.7,.14,aqua)}
else if(i===3){
b(0,2.9,0,2.8,5.8,2.8,'#723b55',8,.61);b(0,5.7,0,2.7,.32,2.7,gold,8)
b(0,6.5,0,1.31,1.5,1.31,aqua,8,.5);b(0,7.53,0,2.39,1.24,2.39,navy,8,0)
for(let k=1;k<5;k++)b(0,k,1.4-k*.09,.33,.54,.13,gold);high=4
}else{
for(let j of [-1,1])b(j*2,1.8,0,1.3,3.6,2,navy,5,.82)
b(0,4,0,5.1,1,2,'#ffac4c',5,.74)
for(let j=0;j<4;j++)b(-1.35+j*.91,4.03,1,.38,.41,.38,W.found.includes(j)?aqua:ink)
b(0,1.57,0,2.9,3.15,.53,W.vault?aqua:'#452948');high=4.8}
return high}
async function fullscreen(quiet=false){
let root=document.documentElement
try{
if(document.fullscreenElement||document.webkitFullscreenElement){
await (document.exitFullscreen||document.webkitExitFullscreen).call(document);return}
await (root.requestFullscreen||root.webkitRequestFullscreen).call(root,{navigationUI:'hide'})
try{await screen.orientation.lock('landscape')}catch{}
}catch(err){console.warn('Fullscreen',err.name,err.message);if(!quiet)say('Layar penuh dibatasi browser. Coba buka langsung di Chrome dan putar HP.')}}
function resizeScreen(){
let active=!!(document.fullscreenElement||document.webkitFullscreenElement)
$('expand').textContent=active?'↙':'⛶'
$('expand').setAttribute('aria-label',active?'Keluar layar penuh':'Layar penuh')
resetMotion()}
document.addEventListener('fullscreenchange',resizeScreen)
document.addEventListener('webkitfullscreenchange',resizeScreen)
function tryLandscape(){
if(document.fullscreenElement||document.webkitFullscreenElement||!matchMedia('(orientation: landscape) and (pointer: coarse)').matches)return
if(matchMedia('(display-mode: fullscreen)').matches)return
fullscreen(true)
}
document.addEventListener('pointerup',function firstTouch(e){
if(e.target.id==='expand'||document.fullscreenElement){document.removeEventListener('pointerup',firstTouch);return}
if(e.pointerType==='touch'&&matchMedia('(orientation: landscape)').matches){document.removeEventListener('pointerup',firstTouch);tryLandscape()}
})
