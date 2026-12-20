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
for(let p of ps){let v=p.screen??(p.screen=project(p[0],p[1],p[2]));if(!side&&v[2]<.6)return;vs.push(v);depth+=v[2];l=Math.min(v[0],l);r=Math.max(v[0],r);u=Math.min(v[1],u);b=Math.max(v[1],b)}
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
const coats=['#fff3df','#ffad57','#d7d1e6','#454157','#f7d498','#686b86']
const stripes=['#e1bda0','#ae4b24','#827897','#241e36','#853f24','#34314c']
const iris=['#12d4cb','#7cbe34','#9a59da','#8cfad2','#3eabf8','#ffc32a']
function hero(x=px,z=pz,n=R.team[0],a=face,S=1,attack=0){
let player=x===px&&z===pz,walking=F?0:(player||R.team.includes(n)&&dist(x-px,z-pz)<5?run:0)
let t=clock,phase=walk+(player?0:n*1.8),bounce=walking*.055*cos(phase*2)+.017*sin(t*3+n),jump=.23*sin(attack*9)
let fur=coats[n],dark=stripes[n],light=n===3||n===5?'#d6c7c0':'#fff6e9',p=palette(n),detail=F||player||(!R.eco&&dist(x-px,z-pz)<5)
ground(x,z,.84*S,'#501a3d55')
let {pt,line:L}=model(x,jump,z,a,S)
function body(u,v,q,X,Y,Z,color,quality=detail?8:6){
let sections=quality>=8?5:3,prior
for(let k=0;k<=sections;k++){
let lat=pi*(k/sections-.5),r=cos(lat),row=[],y=v+Y*sin(lat)
for(let j=0;j<quality;j++){let theta=2*pi*j/quality
row.push(pt(u+X*r*cos(theta),y,q+Z*r*sin(theta)))}
if(prior)for(let j=0;j<quality;j++){let l=(j+1)%quality,theta=(j+.5)*2*pi/quality
let f=.84+.16*sin(lat-.25)+.08*cos(theta+a+1.5)
poly([prior[j],prior[l],row[l],row[j]],shade(color,Math.round(f*10)/10))}
prior=row
}}
function limb(P,Q,d,col){L(P,Q,d,col)}
let tail=[0,.91+bounce,-.61]
for(let k=1;k<=12;k++){let f=k/12,v=[.22*f*sin(3*t-3*f)+.31*f*f,.91+bounce+1.08*sin(1.95*f)-walking*.63*f,-.61-1.12*f+.58*f*f*f-walking*.38*f]
limb(tail,v,.184-.065*f,k>=11?light:(k===9||k===6?dark:fur));tail=v}
for(let j of [-1,1])for(let front of [-1,1]){
let stride=phase+(j===1?pi:0)+(front===1?pi*.78:0),lift=walking*.23*Math.max(0,sin(stride)),reach=walking*.36*cos(stride)
let u=j*.197,v=front*.49,q=v+reach+(front>0?attack*1.7:0),ankle=[u,.18+lift,q-.046],knee=[u,.45+lift*.35,v+reach*.5-front*.12]
limb([u,.83+bounce,v],knee,front>0?.205:.29,fur);limb(knee,ankle,.164,fur)
limb(ankle,[u,.106+lift,q+.105],.18,light)
if(detail)body(u,.102+lift,q+.08,.114,.102,.164,light,5)}
body(0,.814+bounce,-.13,.373,.421,.812,fur)
body(0,.836+bounce,.396,.366,.43,.4,fur)
body(0,.79+bounce,.632,.264,.33,.217,light,6)
for(let j of [-1,1])for(let k=0;k<3;k++){
let q=-.47+k*.26
limb([j*.075,1.224+bounce-.19*q*q,q],[j*.33,1.012+bounce-.15*q*q,q-.067],.056,dark)}
let H=1.37+bounce+.038*sin(t*2+n),look=walking?.035*sin(phase):.24*sin(1.23*t+n)
let neck=model(x+.61*S*sin(a),jump+H*S,z+.61*S*cos(a),a+look,S)
pt=neck.pt;L=neck.line
body(0,-.305,0,.357,.106,.348,p.red,8)
L([0,-.308,.326],[0,-.434,.334],.117,p.gold)
body(0,0,.066,.495,.46,.444,fur,detail?10:7)
for(let j of [-1,1]){
let tip=pt(j*.44,.68+.035*sin(t*4+j),-.08),base=pt(j*.08,.295,.175),edge=pt(j*.467,.155,.117),back=pt(j*.296,.15,-.29)
poly([tip,edge,back],dark);poly([tip,back,base],fur);poly([base,edge,back],fur)
poly([tip,base,edge],fur,-.03)
poly([pt(j*.416,.587,-.015),pt(j*.164,.313,.186),pt(j*.42,.244,.154)],'#ef969c',-.072)
let blink=(t+n*.62)%4.6<.12?.017:.119
body(j*.211,.047,.458,.103,blink,.045,ink,6)
if(blink>.1){
body(j*.209,.041,.491,.08,.093,.027,iris[n],6)
L([j*.203,-.011,.518],[j*.203,.113,.518],.043,ink)
L([j*.18,.081,.53],[j*.18,.094,.53],.031,'#ffffff')}
body(j*.09,-.105,.479,.134,.107,.082,light,6)
L([j*.14,.382,.269],[j*.095,.25,.418],.048,dark)
for(let k=0;k<2;k++)L([j*.17,-.105,.54],[j*.61,-.17+k*.115,.5],.011,light)}
poly([pt(-.068,-.041,.573),pt(.068,-.041,.573),pt(0,-.106,.572)],'#ac5064',-.065)
if(attack>0){let prev;for(let k=0;k<13;k++){let u=k/8-.75,q=[sin(u)*1.34,-1.15+attack*3+.51*k/12,cos(u)*1.51];if(prev)L(prev,q,.043+.004*k,p.aqua);prev=q}}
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
let cpuCost=0,peak=0,frames=0,fps=0,lastFrameSample=0,pixelBudget=1,perfCount=0,workload=0
let raf=0, fallback=0
function scheduleFrame(){
if(document.hidden)return
if(box.open){fallback=setTimeout(()=>draw(performance.now()),220);return}
raf=requestAnimationFrame(ms=>{clearTimeout(fallback);draw(ms)})
fallback=setTimeout(()=>{cancelAnimationFrame(raf);draw(performance.now())},Math.max(8,(R.eco?34:18)-(performance.now()-frame)))
}
document.addEventListener('visibilitychange',()=>{
clearTimeout(fallback);cancelAnimationFrame(raf)
if(!document.hidden){lastFrameSample=frame=performance.now();frames=0;scheduleFrame()}
})
function draw(ms){
if(document.hidden||ms-frame<(box.open?220:R.eco?31:15)){scheduleFrame();return}
let began=performance.now()
if(!box.open){frames++;if(ms-lastFrameSample>1200){fps=Math.round(frames*1000/(ms-lastFrameSample));lastFrameSample=ms;frames=0}}
else{frames=0;lastFrameSample=ms}
let dt=Math.min(.10,(ms-frame)/1000);frame=ms;clock+=dt
w=c.clientWidth;h=c.clientHeight
let ratio=Math.min(R.eco?1:1.4,devicePixelRatio||1,(R.eco?1000*pixelBudget:1600*pixelBudget)/Math.max(w,h))
if(c.width!==Math.round(w*ratio)||c.height!==Math.round(h*ratio)){c.width=Math.round(w*ratio);c.height=Math.round(h*ratio);ctx.setTransform(ratio,0,0,ratio,0,0)}
ctx.clearRect(0,0,w,h);faces=[]
if(F)showStage(dt);else field(dt)
faces.sort((a,b)=>b[0]-a[0])
ctx.lineJoin=ctx.lineCap='round'
for(let [D,col,ps,d] of faces){
ctx.beginPath();ctx.moveTo(ps[0][0],ps[0][1]);for(let i=1;i<ps.length;i++)ctx.lineTo(ps[i][0],ps[i][1])
if(!d){ctx.closePath();ctx.fillStyle=col;ctx.fill()}
if(d||!R.eco){ctx.lineWidth=d||.53;ctx.strokeStyle=col;ctx.stroke()}}
if(!F)labels()
for(let p of sparks){p[7]-=dt;p[4]-=10*dt;for(let j=0;j<3;j++)p[j]+=p[j+3]*dt;let [x,y,D]=project(...p);if(!side&&D<1)continue;ctx.fillStyle=p[6];ctx.fillRect(x,y,7*p[7],7*p[7])}sparks=sparks.filter(p=>p[7]>0)
for(let i=0;i<38;i++){let x=(i*173+ms*.024)%w,y=h-(i*83+ms*.013*(1+i%3))%h;ctx.fillStyle='#ffdf82';ctx.globalAlpha=.46+.4*sin(i+clock*4);ctx.fillRect(x,y,3,2)}
for(let o of particles){ctx.globalAlpha=Math.min(1,o.l*2);o.x+=o.vx*dt*60;o.y+=o.vy*dt*60;o.l-=dt*1.42;if(o.str){ctx.font='900 21px system-ui';ctx.textAlign='center';ctx.lineWidth=4;ctx.strokeStyle=ink;ctx.strokeText(o.str,o.x,o.y);ctx.fillStyle='#ffefa5';ctx.fillText(o.str,o.x,o.y)}else{ctx.fillStyle=o.color;ctx.fillRect(o.x,o.y,5,5);o.vy+=dt*12}}
particles=particles.filter(o=>o.l>0);ctx.globalAlpha=1
if(!box.open){cpuCost=cpuCost*.85+(performance.now()-began)*.15;workload+=performance.now()-began
if(++perfCount===24){let budget=R.eco?29:16;pixelBudget=clamp(pixelBudget+(workload/45>budget?-.1:workload/45<budget*.6?.05:0),.72,1);workload=perfCount=0}}
scheduleFrame()}
