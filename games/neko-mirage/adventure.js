const sin=Math.sin,cos=Math.cos,pi=Math.PI,rand=Math.random,dist=Math.hypot,clamp=(x,l,r)=>Math.min(r,Math.max(l,x))
let side=!!s.side,auto=false,help='',warning=false,keys={},ax=0,az=0,cam=.42,spin=0,
px=0,pz=0,py=0,vy=0,face=1.65,walk=0,run=0,clock=0,slash=0,delay=0,hit=0,
ex=4,ez=-2,hp=15,maxhp=15,dead=0,quake=0,wave=0,shock=0,enemyTimer=3,
frame=0,faces=[],viewY,scale,zoom,ca,sa,ox,oz,sw,sh,loot=[],sparks=[],rings=[],aim=false
const ink='#211837',white='#fff4e4',ivory='#fffafa',rose='#fd5980',gold='#ffc343',aqua='#55fff4',navy='#30234b',blue='#405088',red='#ec2652'
function bind(el,down,move,up){let id=null;el.onpointerdown=e=>{e.preventDefault();id=e.pointerId;el.setPointerCapture(id);down(e)};el.onpointermove=e=>{if(id===e.pointerId)move(e)};el.onlostpointercapture=e=>{if(id===e.pointerId){id=null;up(e)}};el.onpointerup=el.onpointercancel=e=>{if(id===e.pointerId){id=null;up(e)}}}
function spray(x,y,z,col,n=20){for(let i=0;i<n;i++)sparks.push([x,y,z,rand()*8-4,rand()*6,rand()*8-4,col,.25+rand()*.55])}
function project(x,y,z){
let dx=x-px,dz=z-pz,X=ca*dx-sa*dz,Z=sa*dx+ca*dz
let cosT=F?.954:.835,sinT=F?.30:.55,D=zoom-Z*cosT-y*sinT, k=side?scale:scale*zoom/Math.max(.05,D)
return [sw+X*k,viewY+(Z*sinT-y*cosT)*k,side?-Z-y*.08:D]}
function poly(ps,col,bias=0){
let vs=[],depth=0,l=w,r=0,u=h,b=0
for(let p of ps){let v=project(...p);if(!side&&v[2]<.6)return;vs.push(v);depth+=v[2];l=Math.min(v[0],l);r=Math.max(v[0],r);u=Math.min(v[1],u);b=Math.max(v[1],b)}
if(l>w||r<0||u>h||b<0)return
if(ps.length===4&&ps[0][1]!==ps[2][1]){
let [A,B,C]=vs
if((B[0]-A[0])*(C[1]-A[1])-(B[1]-A[1])*(C[0]-A[0])<0)return
}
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
if(top)poly(hi,col,-.01);if(F||y+v*S>3)poly(lo,shade(col,.5),.01)}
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
}
function monster(){
if(dead>0)return
let t=clock,j=!!F,B=F?1.22:.72,angle=Math.atan2(px-ex,pz-ez),Y=j?.9+.26*sin(3*t):.6+.12*sin(6*t),{b,line:L}=model(ex,Y,ez,angle-.5*sin(angle-cam),B),armor=hit>0?'#ffffff':F?['#bd5363','#6359ca','#088891','#d56637','#804594','#ac173b'][F.id%6]:j?'#92466c':'#6a4789'
ground(ex,ez,B,'#41132888')
if(F&&F.id%3===1)for(let dir of [-1,1])for(let l=0;l<4;l++)b(dir*(.69+l*.22),.65+l*.16,0,.29,1.15-l*.12,.32,l%2?gold:aqua,4,.1)
if(F&&F.id%3===2)for(let l=-2;l<=2;l++)b(l*.24,.76,.24,.24,.82,.22,gold,4,.1)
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
function draw(ms){
if(document.hidden||ms-frame<(box.open?200:R.eco?49:32)){requestAnimationFrame(draw);return}
let dt=Math.min(.12,(ms-frame)/1000);frame=ms;clock+=dt
w=c.clientWidth;h=c.clientHeight
let ratio=Math.min(R.eco?1:1.4,devicePixelRatio||1,(R.eco?840:1450)/Math.max(w,h))
if(c.width!==Math.round(w*ratio)||c.height!==Math.round(h*ratio)){c.width=Math.round(w*ratio);c.height=Math.round(h*ratio);ctx.setTransform(ratio,0,0,ratio,0,0)}
ctx.clearRect(0,0,w,h);faces=[]
if(F)showStage(dt);else field(dt)
faces.sort((a,b)=>b[0]-a[0])
ctx.lineJoin=ctx.lineCap='round'
for(let [D,col,ps,d] of faces){
ctx.beginPath();ctx.moveTo(ps[0][0],ps[0][1]);for(let i=1;i<ps.length;i++)ctx.lineTo(ps[i][0],ps[i][1])
if(!d){ctx.closePath();ctx.fillStyle=col;ctx.fill()}
ctx.lineWidth=d||.65;ctx.strokeStyle=col;ctx.stroke()}
if(!F)labels()
for(let p of sparks){p[7]-=dt;p[4]-=10*dt;for(let j=0;j<3;j++)p[j]+=p[j+3]*dt;let [x,y,D]=project(...p);if(!side&&D<1)continue;ctx.fillStyle=p[6];ctx.fillRect(x,y,7*p[7],7*p[7])}sparks=sparks.filter(p=>p[7]>0)
for(let i=0;i<38;i++){let x=(i*173+ms*.024)%w,y=h-(i*83+ms*.013*(1+i%3))%h;ctx.fillStyle='#ffdf82';ctx.globalAlpha=.46+.4*sin(i+clock*4);ctx.fillRect(x,y,3,2)}
for(let o of particles){ctx.globalAlpha=Math.min(1,o.l*2);o.x+=o.vx*dt*60;o.y+=o.vy*dt*60;o.l-=dt*1.42;if(o.str){ctx.font='900 21px system-ui';ctx.textAlign='center';ctx.lineWidth=4;ctx.strokeStyle=ink;ctx.strokeText(o.str,o.x,o.y);ctx.fillStyle='#ffefa5';ctx.fillText(o.str,o.x,o.y)}else{ctx.fillStyle=o.color;ctx.fillRect(o.x,o.y,5,5);o.vy+=dt*12}}
particles=particles.filter(o=>o.l>0);ctx.globalAlpha=1;requestAnimationFrame(draw)}
