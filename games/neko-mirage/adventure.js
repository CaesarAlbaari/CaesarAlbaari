const sin=Math.sin,cos=Math.cos,pi=Math.PI,rand=Math.random,dist=Math.hypot,clamp=(x,l,r)=>Math.min(r,Math.max(l,x))
let side=!!s.side,auto=true,help='',warning=false,keys={},ax=0,az=0,cam=.42,spin=0,
px=0,pz=0,py=0,vy=0,face=1.65,walk=0,run=0,clock=0,slash=0,delay=0,hit=0,
ex=4,ez=-2,hp=15,maxhp=15,dead=0,quake=0,wave=0,shock=0,enemyTimer=3,
frame=0,faces=[],viewY,scale,zoom,ca,sa,ox,oz,sw,sh,loot=[],sparks=[],rings=[],aim=false
s.kills??=0
s.gates??=0
let gx=7,gz=-7,questing=false
$('quest').onclick=()=>{questing=!questing;if(questing){auto=false;help='Ikuti arah panah ke gerbang';if(!side)cam=Math.atan2(px-gx,pz-gz)+.16}else help='';render()}
function gate(){
let D=dist(gx-px,gz-pz),a=Math.atan2(gx-px,gz-pz)-cam
if(!boss&&D<1.15){
s.gates++;s.gem+=2;let bonus=Math.ceil(target()*.34);earn(bonus);say('Gerbang '+s.gates+' · +2 kristal · +'+fmt(bonus)+' koin')
tone(980,.6);spray(px,1,pz,gold,46);rings.push([px,pz,0,aqua])
gx=px+(rand()<.5?-1:1)*(8+rand()*5);gz=side?pz:pz+(rand()<.5?-1:1)*9;questing=false;help='';save();return}
let arrow=['↓','↘','→','↗','↑','↖','←','↙'][(8+Math.round(a*4/pi))%8]
put('quest',boss?'':arrow+' Gerbang · '+Math.ceil(D)+' m')
if((side&&D>7)||D>18||boss||(!side&&cos(a)>.25&&D<5))return
let {b,line:L}=model(gx,0,gz,side?0:cam)
for(let i of [-1,1]){b(i*1.23,1.62,0,.51,3.24,.55,navy,4,.83);b(i*1.23,3.39,0,.65,.64,.65,gold,4,0);b(i*1.23,1.64,.29,.09,2.82,.1,aqua)}
b(0,3,0,2.75,.4,.54,navy);b(0,3.22,0,2.37,.13,.54,gold)
for(let j=0;j<12;j++){let q=j*pi/6,r=q+pi/6;L([.87*cos(q),1.47+1.19*sin(q),0],[.87*cos(r),1.47+1.19*sin(r),0],.075,aqua)}
b(0,1.45+.15*sin(clock*4),0,.59,.77,.58,'#fa75ff',5,.08)
}
const ink='#211837',white='#fff4e4',ivory='#fffafa',rose='#fd5980',gold='#ffc343',aqua='#55fff4',navy='#30234b',blue='#405088',red='#ec2652'
function mode(b){side=s.side=b;$('side').className=b?'sel':'';$('depth').className=b?'':'sel';help=side?'← → Jalan · ↑ Lompat':'Geser arena untuk memutar kamera';if(side){if(Math.abs(gx-px)<2)gx=px+7;gz=pz;ez=pz;if(Math.abs(ex-px)<1.6)ex=px+2.1}cam=b?0:.11;save()}
$('side').onclick=()=>mode(true);$('depth').onclick=()=>mode(false)
$('full').onclick=async()=>{try{if(document.fullscreenElement)await document.exitFullscreen();else await $('arena').requestFullscreen()}catch{$('arena').classList.toggle('wide')}}
$('auto').onclick=()=>{auto=!auto;questing=false;help=auto?'Berburu otomatis':'Gerakkan joystick untuk berjalan';render()}
$('action').onclick=()=>{if(!boss&&s.xp>=target()){boss=target()*.8;end=Date.now()+20000;ex=px+3.7*ca-2*sa;ez=pz-3.7*sa-2*ca;if(side)ez=pz;dead=0;enemyTimer=2;wave=0;hit=0;tone(105,.6);render()}}
function jump(){if(py<=.01){vy=8.6;tone(580,.22);help=''}}
function bind(el,down,move,up){let id=null;el.onpointerdown=e=>{e.preventDefault();id=e.pointerId;el.setPointerCapture(id);down(e)};el.onpointermove=e=>{if(id===e.pointerId)move(e)};el.onlostpointercapture=e=>{if(id===e.pointerId){id=null;up(e)}};el.onpointerup=el.onpointercancel=e=>{if(id===e.pointerId){id=null;up(e)}}}
function joy(e){let b=$('stick').getBoundingClientRect(),x=e.clientX-b.left-b.width/2,z=e.clientY-b.top-b.height/2,m=Math.max(b.width*.32,dist(x,z));ax=x/m;az=side?0:z/m;$('thumb').style.transform='translate('+ax*b.width*.32+'px,'+az*b.width*.32+'px)';help=''}
bind($('stick'),joy,joy,()=>{ax=az=0;$('thumb').style.transform=''})
let hold=false,mx,drag
bind(c,e=>{mx=e.clientX;drag=0},e=>{let d=e.clientX-mx;drag+=Math.abs(d);mx=e.clientX;if(!inRPG&&!side){cam+=d*.008;help=''}},()=>{if(drag<8)attack()})
bind($('slash'),()=>{hold=true;attack()},()=>{},()=>hold=false)
$('jump').onpointerdown=jump
onkeydown=e=>{if(inRPG)return;if(['Space','ArrowUp','ArrowDown','ArrowLeft','ArrowRight','KeyJ','KeyK'].includes(e.code))e.preventDefault();keys[e.code]=1;if(!e.repeat&&(e.code==='Space'||e.code==='KeyK'))jump();if(e.code==='KeyJ')attack()}
onkeyup=e=>keys[e.code]=0
onblur=()=>{keys={};hold=false;ax=az=0}
function resetHunt(){wave=0;warning=false;dead=.65;hit=0;enemyTimer=3;shock=0}
function spawn(){let sign=side?1:rand()<.3?-1:1;ex=px+sign*4.8*ca-2*sa;ez=side?pz:pz-sign*4.8*sa-2*ca;maxhp=hp=Math.ceil(16*1.68**s.z);enemyTimer=3}
function spray(x,y,z,col,n=20){for(let i=0;i<n;i++)sparks.push([x,y,z,rand()*8-4,rand()*6,rand()*8-4,col,.25+rand()*.55])}
function attack(manual=true){if(inRPG)return;
if(delay>0||shock>0)return
let t=Date.now(),d=dist(ex-px,ez-pz)
if(!manual&&(dead>0||d>(boss?3.45:2.55)))return
if(d<5&&!dead)face=Math.atan2(ex-px,ez-pz)
delay=manual?.19:.78;slash=.31
if(manual){s.taps++;combo=t-last<950?Math.min(combo+1,20):1;last=t;help='';tone(260+combo*16,.13)}
let crit=rand()<.13,n=Math.ceil(tap()*boost()*(manual?1+(combo-1)/20:.7)*(crit?3:1))
if(manual)earn(n)
let near=!dead&&d<=(boss?4.1:3.2)
if(!near){if(manual)burst(w*.45,h*.44,'+'+fmt(n),4);return}
hit=.15;quake=crit?.14:.05;spray(ex,1.2,ez,crit?gold:aqua,crit?28:12)
let [x,y]=project(ex,1.8,ez)
burst(x,y,(crit?'KRIT ':'')+'−'+fmt(n),4)
if(boss){boss-=n;if(boss<=0)win()}
else if((hp-=n)<=0){s.kills++;dead=.65;warning=false;wave=0;let reward=Math.ceil(8*mult());earn(reward);spray(ex,1,ez,gold,28);rings.push([ex,ez,0,gold]);if(s.kills%5===0){s.gem++;say('5 buruan · +1 kristal')}else burst(x,y+45,'+'+fmt(reward)+' koin',4);if(manual)tone(840,.25)}
render()}
function project(x,y,z){
let dx=x-px,dz=z-pz,X=ca*dx-sa*dz,Z=sa*dx+ca*dz
let D=zoom-Z*.954-y*.30, k=side?scale:scale*zoom/Math.max(.05,D)
return [sw+X*k,viewY+(Z*.30-y*.954)*k,side?-Z-y*.08:D]}
function poly(ps,col,bias=0){
let vs=[],depth=0,l=w,r=0,u=h,b=0
for(let p of ps){let v=project(...p);if(!side&&v[2]<.6)return;vs.push(v);depth+=v[2];l=Math.min(v[0],l);r=Math.max(v[0],r);u=Math.min(v[1],u);b=Math.max(v[1],b)}
if(l>w||r<0||u>h||b<0)return
faces.push([depth/ps.length+bias,col,vs])}
let shadeCache={}
function shade(col,f){let key=col+f;if(shadeCache[key])return shadeCache[key];let a=parseInt(col.slice(1),16);return shadeCache[key]='rgb('+[a>>16,a>>8&255,a&255].map((n,i)=>Math.min(255,Math.round(n*f+[28,10,39][i]*(1-f)))).join(',')+')'}
function model(x,y,z,a=0,S=1){
let C=cos(a)*S,A=sin(a)*S
function pt(u,v,q){return [x+u*C+q*A,y+v*S,z+q*C-u*A]}
function solid(u,v,q,B,H,L,col,n=4,top=1,tilt=0,rot=0){
let lo=[],hi=[],o=pi/n+rot,m=n==4?.7071:.5
for(let i=0;i<n;i++){let j=i*2*pi/n+o,X=cos(j)*B*m,Z=sin(j)*L*m;lo.push(pt(u+X,v-H/2,q+Z));hi.push(pt(u+X*top,v+H/2,q+Z*top+tilt))}
for(let i=0;i<n;i++){let k=(i+1)%n;let normal=a+o+(i+.5)*2*pi/n;let bright=(inRPG?.86:.73)+(inRPG?.14:.22)*cos(normal+1.8);poly([lo[i],lo[k],hi[k],hi[i]],shade(col,Math.round(bright*10)/10))}
if(top)poly(hi,col,-.01);poly(lo,shade(col,.5),.01)}
return {pt,b:solid,line:(a,b,d,col)=>line(pt(...a),pt(...b),d*S,col)}}
function line(a,b,d,col,bias=-.03){let i=project(...a),j=project(...b);if(!side&&Math.min(i[2],j[2])<.6)return;faces.push([(i[2]+j[2])/2+bias,col,[i,j],d*scale*(side?1:zoom/i[2])])}
function ground(x,z,r,col){let [X,Y,D]=project(x,.02,z),R=r*scale*(side?1:zoom/D);if(!side&&D<1)return;ctx.fillStyle=col;ctx.beginPath();ctx.ellipse(X,Y,R,R*.25,0,0,pi*2);ctx.fill()}
function hero(px0=px,pz0=pz,n=R.team[0],face0=face,factor=1.04,act=slash){
let px=px0,pz=pz0,face=face0,slash=act
let {white,ivory,navy,blue,red,gold,aqua}=palette(n)

let t=clock,m=walk,k=run,q=py>0,step=sin(m),swing=slash/.31,bob=.045*sin(t*4)+.09*Math.abs(step)*k
let {b,pt,line:L}=model(px,py+bob,pz,face,factor)
ground(px,pz,.85,'#4b203f77')
for(let j of [-1,1]){
let f=q?j*.3:j*step*.36*k,up=q?.15:Math.max(0,j*cos(m))*.19*k
L([j*.18,.64,0],[j*.21,.19+up,f],.25,navy);b(j*.21,.17+up,f,.33,.29,.43,ink);b(j*.21,.28+up,f,.34,.075,.44,gold);b(j*.21,.15+up,f+.13,.34,.17,.29,blue)}
b(0,.82,0,.92,.8,.72,navy,8,.69);b(0,.65,0,.88,.11,.74,gold,8);b(0,.92,.33,.28,.29,.08,aqua,4,.45)
let tail=[0,.62,-.29]
for(let i=1;i<=9;i++){let v=i/9,p=[.28*sin(v*4+t*4),.62-.25*sin(v*pi)+v*v*.54,-.29-v*1.12];L(tail,p,.16+v*.034,i>6?white:'#ffbf7a');tail=p}
for(let j of [-1,1]){let prev=[j*.23,1.17,-.28];for(let i=1;i<=9;i++){let v=i/9,p=[j*(.23+.15*v)+sin(t*5-v*5)*.12,1.19+v*(.14+.15*j)+.11*sin(7*v-t*7),-.28-v*(1.22+j*.28)];L(prev,p,.18*(1-.45*v),j===1?red:'#ff563c');prev=p}}
b(0,1.18,0,1.02,.21,.89,red,8);b(0,1.21,0,1.04,.08,.94,'#ff6442',8)
;({b}=model(px,py+bob,pz,face-Math.sin(face-cam)*(side?.82:.76),factor))
let head=1.78+.04*sin(t*3)
b(0,head,0,1.52,.99,1.32,white,8,.94);b(0,head+.48,0,1.43,.16,1.25,ivory,8,.73)
for(let j of [-1,1]){
b(j*.47,head+.62,0,.55,.66,.53,white,4,.05,-.08)
b(j*.47,head+.61,.153,.36,.46,.29,rose,4,0,-.12)
b(j*.49,head+.45,-.28,.22,.11,.12,gold)
b(j*.31,head+.05,.598,.29,.38,.12,ink,8)
b(j*.31,head+.02,.655,.17,.27,.064,aqua,8)
b(j*.3,head+.1,.697,.09,.105,.035,ivory)
b(j*.46,head-.14,.53,.16,.065,.12,'#ff96aa')
b(j*.7,head,-.13,.12,.34,.35,navy,8);b(j*.753,head,-.13,.075,.21,.23,aqua,8)
;({b}=model(px,py+bob,pz,face,factor))
let hand=[j*.49,.77+(j===1?swing*.38:0),.11-j*step*.16*k+(j===1?.38*swing:0)]
L([j*.38,1,0],hand,.26,blue);b(...hand,.27,.26,.26,white,8);b(j*.4,1.04,0,.37,.25,.54,gold,8,.72)
if(j===1){
let angle=.44+swing*2.9,tip=[hand[0]+.48,hand[1]-cos(angle)*1.33,hand[2]+sin(angle)*1.45]
if(!slash)tip=[.84,1.32,1.37]
if(n===2||n===4){tip=[.76,1.93,.7];b(...tip,.36,.47,.36,aqua,6,.25)}
if(n===1)b(.64,.83,.52,.92,1.1,.23,gold,6,.79)
L(hand,tip,.18,'#1585aa');L(hand,tip,.089,'#9affff',-.1);b(hand[0],hand[1]+.11,hand[2],.38,.12,.28,gold)
}
;({b}=model(px,py+bob,pz,face-Math.sin(face-cam)*(side?.82:.76),factor))
}
b(0,head-.085,.647,.14,.09,.105,'#9e4552',4,.5)
b(0,head+.35,.61,.19,.25,.105,gold,4,.5);b(0,head+.35,.67,.101,.15,.075,aqua)
b(0,head+.22,-.617,.23,.3,.09,gold);b(0,head+.22,-.67,.12,.18,.06,aqua)
if(slash>0){let prev=null;for(let i=0;i<=16;i++){let a=(.5-swing)*3+i*.081-.65,p=[sin(a)*2,1.06+.55*sin(a),cos(a)*2];if(prev)L(prev,p,.025+i*.012,i>12?'#ffffff':aqua);prev=p}}
if(n==1||n==5){for(let i=-1;i<=1;i++)b(i*.24,head+.62,.44,.21,.38,.21,gold,4,0)}
if(n==2||n==4)b(0,head+.59,0,1.69,.12,1.44,navy,8)
if(n==3)b(0,head+.08,.68,1.01,.14,.13,aqua)
if(inRPG)return
let D=model(px-1.12*ca,py+1.92+.19*sin(4*t),pz+1.12*sa,cam,.64)
D.b(0,0,0,1,.75,.92,ink,8,.85);for(let j of [-1,1]){D.b(j*.31,.45,0,.3,.42,.33,navy,4,0);D.b(j*.18,.04,.44,.12,.24,.09,aqua)}D.b(0,-.47,0,.5,.29,.42,aqua,8,.22)}
function monster(){
if(dead>0)return
let t=clock,j=inRPG?true:!!boss,B=inRPG?1.22:j?1.38:1,angle=Math.atan2(px-ex,pz-ez),Y=j?.9+.26*sin(3*t):.6+.12*sin(6*t),{b,line:L}=model(ex,Y,ez,angle-.5*sin(angle-cam),B),armor=hit>0?'#ffffff':inRPG?['#bd5363','#6359ca','#088891','#d56637','#804594','#ac173b'][F.id%6]:j?'#92466c':'#6a4789'
ground(ex,ez,B,'#41132888')
if(inRPG&&F.id%3===1)for(let dir of [-1,1])for(let l=0;l<4;l++)b(dir*(.69+l*.22),.65+l*.16,0,.29,1.15-l*.12,.32,l%2?gold:aqua,4,.1)
if(inRPG&&F.id%3===2)for(let l=-2;l<=2;l++)b(l*.24,.76,.24,.24,.82,.22,gold,4,.1)
if(j)for(let i=0;i<5;i++)b(0,-.7-i*.24,-.26-i*.22,1.24-i*.09,.43,1.24-i*.12,i%2?gold:navy,8)
b(0,.14,0,1.55,.78,1.41,armor,8,.76);b(0,.19,.54,1,.54,.43,ink,8);b(0,.21,.75,.68,.17,.1,warning?gold:'#ff214b')
for(let i of [-1,1]){
b(i*.47,.51,0,.37,j?.83:.4,.53,gold,4,0,-.3)
b(i*.34,-.09,.69,.21,.34,.18,white,4,1.31,.14)
for(let l=-1;l<=1;l++){let X=i*(.96+.11*sin(t*8+l)),Z=l*.43;L([i*.41,.03,Z],[X,.12,Z],.14,armor);L([X,.12,Z],[i*1.12,-.55+.12*sin(l*4+9*t),Z+.08],.115,ink)}
}
if(!j){let prev=[0,0,-.39];for(let i=1;i<=7;i++){let v=i/7,p=[0,v*1.18,-.39-.58*sin(pi*v)];L(prev,p,.17,navy);prev=p}b(0,1.13,-.32,.29,.46,.32,red,4,.3)}
}
function ring(x,z,r,col){for(let i=0;i<36;i++){let a=i*pi/18,b=(i+1)*pi/18;line([x+cos(a)*r,.1,z+sin(a)*r],[x+cos(b)*r,.1,z+sin(b)*r],.08,col)}}
function land(){
let horizon=viewY-(side?h*.31:scale*zoom*.30/.954)
let g=ctx.createLinearGradient(0,horizon,0,h);g.addColorStop(0,'#ffb86400');g.addColorStop(.16,'#ffb45e');g.addColorStop(.65,'#ce5249');g.addColorStop(1,'#572448');ctx.fillStyle=g;ctx.fillRect(0,horizon,w,h)
function noise(i,j){let a=sin(i*311.1+j*135.7)*43985;return a-Math.floor(a)}
for(let i=Math.floor(px/3)-8;i<=px/3+8;i++)for(let j=Math.floor(pz/3)-8;j<=pz/3+8;j++){
let R=noise(i,j),x=i*3+R*1.7,z=j*3+noise(j,i)*2,X=(x-px)*ca-(z-pz)*sa,Z=(x-px)*sa+(z-pz)*ca
if(Z>3||Math.abs(X)>9-Z*.93||Z< -21)continue
if(!side&&Z< -8||side&&Z< -5){if(R<.55)continue}
let [u,v,D]=project(x,.01,z),K=side?scale:scale*zoom/D
if(v<horizon||K<0)continue
ctx.fillStyle=R>.5?'#ffcf7966':'#a839463d';ctx.beginPath();ctx.ellipse(u,v,K*(.17+R),K*.043,0,0,2*pi);ctx.fill()
if(dist(px-x,pz-z)<2||dist(ex-x,ez-z)<1.6||Z>-.8&&Math.abs(X)<3.5)continue
let {b}=model(x,0,z,R*3)
if(R>.958&&Z< -5){
let H=1.7+2.5*noise(i+8,j)
b(0,H/2,0,1.32,H,1.32,'#622e55',4,.52);b(0,H+.37,0,.69,.74,.69,gold,4,0);b(0,H*.75,0,.99,.1,.99,aqua)
b(0,.26,0,1.66,.52,1.66,'#48284e')
}else if(R>.7){
for(let k=-1;k<=1;k++){let H=(1.35-.58*Math.abs(k))*(.5+R);b(k*.36,H*.39,0,.46,.81*H,.48,k?'#b44cff':'#ff77ec',5,.76,.14*k);b(k*.36,H*.9,.14*k,.35,.22*H,.36,'#ffb5ff',5,0)}
}else if(R>.44)b(0,R*.34,0,R*2,R*.77,R*1.45,'#a9454e',6,.61)
}
}
function update(dt){
let t=clock;slash=Math.max(0,slash-dt);hit=Math.max(0,hit-dt);quake=Math.max(0,quake-dt);delay-=dt;shock-=dt
let X=ax+(keys.KeyD||keys.ArrowRight||0)-(keys.KeyA||keys.ArrowLeft||0),Z=side?0:az+(keys.KeyS||keys.ArrowDown||0)-(keys.KeyW||keys.ArrowUp||0),l=dist(X,Z),dx=ca*X+sa*Z,dz=ca*Z-sa*X
let d=dist(px-ex,pz-ez)
if(l>.1){dx/=Math.max(1,l);dz/=Math.max(1,l);help=''}
else if(auto&&!dead&&d>(boss?2.95:2.16)){dx=(ex-px)/d;dz=(ez-pz)/d}
else dx=dz=0
if(shock>0){dx=dz=0}
run=dist(dx,dz)
if(run>.08){face=Math.atan2(dx,dz);walk+=dt*12;px+=dx*dt*4.5;pz+=dz*dt*4.5;if(py===0&&rand()<.42)sparks.push([px,.09,pz,-dx,1,-dz,'#ffce80',.26])}
else if(!dead&&auto)face=Math.atan2(ex-px,ez-pz)
vy-=21*dt;py=Math.max(0,py+dt*vy);if(!py)vy=0
if(dead>0){dead-=dt;if(dead<=0){dead=0;spawn()}}
else{
d=dist(ex-px,ez-pz)
if(d>11)spawn()
else if(d<(boss?2.18:1.7)&&py<.4){let a=Math.atan2(ex-px,ez-pz);if(side)a=ex<px?-pi/2:pi/2;ex=px+sin(a)*(boss?2.18:1.7);ez=pz+cos(a)*(boss?2.18:1.7)}
else if(d>(boss?2.8:1.92)){let speed=dt*(boss?1.45:1.04);ex+=(px-ex)/d*speed;ez+=(pz-ez)/d*speed}
enemyTimer-=dt;warning=enemyTimer<1.05
if(enemyTimer<=0){wave=.01;enemyTimer=boss?3.6:5.5;warning=false;tone(115,.26)}
if(wave){let before=wave;wave+=dt*6.3;if(before<d&&wave>=d&&py<.4){shock=.42;combo=0;quake=.2;spray(px,1,pz,red);if(boss)end-=1600;else if(!auto)say('Terkena gelombang! Lompat saat cincin mendekat')}if(wave>8)wave=0}
}
if(hold||keys.KeyJ)attack();else if(auto)attack(false)
if(!loot.length)for(let i=0;i<8;i++)loot.push([px+(i%2?1:-1)*(4+i),pz+(side?0:Math.floor(i/2)*3-5)])
for(let a of loot){if(side)a[1]=pz;let D=dist(a[0]-px,a[1]-pz);if(D<1||D>19){if(D<1){let n=Math.ceil(22*mult());earn(n);tone(1060,.35);spray(...[a[0],1,a[1],gold]);burst(w*.44,h*.42,'+'+fmt(n),8)}let r=rand()*pi*2;a[0]=px+(side?(rand()<.5?-1:1):cos(r))*(6+7*rand());a[1]=side?pz:pz+sin(r)*10}}
}
function draw(ms){
if(document.hidden||ms-frame<(R.eco?49:32)){requestAnimationFrame(draw);return}
let dt=Math.min(.055,(ms-frame)/1000);frame=ms;clock+=dt
w=c.clientWidth;h=c.clientHeight
let ratio=Math.min(R.eco?1:1.4,devicePixelRatio||1,(R.eco?840:1450)/Math.max(w,h))
if(c.width!==Math.round(w*ratio)||c.height!==Math.round(h*ratio)){c.width=Math.round(w*ratio);c.height=Math.round(h*ratio);ctx.setTransform(ratio,0,0,ratio,0,0)}
ca=cos(cam);sa=sin(cam);scale=Math.min(w/9.2,h/7.3)*(questing&&!boss?.73:1);zoom=side?10:7.3;sw=w*(boss?.34:.405)+(rand()-.5)*quake*57;viewY=h*(questing&&!boss?.71:.655)+(rand()-.5)*quake*48
if(!inRPG)update(dt)
ctx.clearRect(0,0,w,h);faces=[];if(inRPG){showStage(dt)}else{land();gate()
if(boost()>1)ring(px,pz,1+.2*sin(clock*7),aqua)
hero();if(!dead)monster()
for(let [x,z] of loot){if(dist(px-x,pz-z)>11)continue;let {b}=model(x,.88+.14*sin(clock*3+x),z,clock*3);b(0,0,0,.51,.43,.51,gold,5,.8);b(0,.32,0,.41,.29,.41,'#fff8a8',5,0)}
if(wave)ring(ex,ez,wave,'#ff2058')
if(warning)ring(ex,ez,.92+.12*sin(clock*16),'#fff389')
for(let a of rings){a[2]+=dt*6;ring(...a)}rings=rings.filter(a=>a[2]<3)
}
faces.sort((a,b)=>b[0]-a[0])
ctx.lineJoin=ctx.lineCap='round'
for(let [D,col,ps,d] of faces){
ctx.beginPath();ctx.moveTo(ps[0][0],ps[0][1]);for(let i=1;i<ps.length;i++)ctx.lineTo(ps[i][0],ps[i][1])
if(!d){ctx.closePath();ctx.fillStyle=col;ctx.fill()}
ctx.lineWidth=d||.65;ctx.strokeStyle=col;ctx.stroke()}
if(!inRPG&&!dead&&!boss){let [x,y,D]=project(ex,2.21,ez);if(side||D>1){ctx.fillStyle=ink;ctx.fillRect(x-32,y,64,7);ctx.fillStyle=rose;ctx.fillRect(x-30,y+2,60*hp/maxhp,3)}}
for(let p of sparks){p[7]-=dt;p[4]-=10*dt;for(let j=0;j<3;j++)p[j]+=p[j+3]*dt;let [x,y,D]=project(...p);if(!side&&D<1)continue;ctx.fillStyle=p[6];ctx.fillRect(x,y,7*p[7],7*p[7])}sparks=sparks.filter(p=>p[7]>0)
for(let i=0;i<38;i++){let x=(i*173+ms*.024)%w,y=h-(i*83+ms*.013*(1+i%3))%h;ctx.fillStyle=boost()>1?'#52fff5':'#ffdf82';ctx.globalAlpha=.46+.4*sin(i+clock*4);ctx.fillRect(x,y,boost()>1?9:3,2)}
for(let o of particles){ctx.globalAlpha=Math.min(1,o.l*2);o.x+=o.vx*dt*60;o.y+=o.vy*dt*60;o.l-=dt*1.42;if(o.str){ctx.font='900 21px system-ui';ctx.textAlign='center';ctx.lineWidth=4;ctx.strokeStyle=ink;ctx.strokeText(o.str,o.x,o.y);ctx.fillStyle='#ffefa5';ctx.fillText(o.str,o.x,o.y)}else{ctx.fillStyle=o.color;ctx.fillRect(o.x,o.y,5,5);o.vy+=dt*12}}
particles=particles.filter(o=>o.l>0);ctx.globalAlpha=1;requestAnimationFrame(draw)}
now=s.time;tick();mode(side);build();home();render();requestAnimationFrame(draw);setInterval(()=>{tick();render()},300);setInterval(save,3000);window.addEventListener('pagehide',save);document.addEventListener('visibilitychange',()=>{tick();save()})
