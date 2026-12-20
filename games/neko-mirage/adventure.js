const sin=Math.sin,cos=Math.cos,pi=Math.PI,rand=Math.random,dist=Math.hypot,clamp=(x,l,r)=>Math.min(r,Math.max(l,x))
let side=!!s.side,auto=false,help='',warning=false,keys={},ax=0,az=0,cam=.42,spin=0,
px=0,pz=0,py=0,vy=0,face=1.65,walk=0,run=0,clock=0,slash=0,delay=0,hit=0,
ex=4,ez=-2,hp=15,maxhp=15,dead=0,quake=0,wave=0,shock=0,enemyTimer=3,
frame=0,faces=[],viewY,scale,zoom,ca,sa,ox,oz,sw,sh,loot=[],sparks=[],rings=[],aim=false
const ink='#211837',white='#fff4e4',ivory='#fffafa',rose='#fd5980',gold='#ffc343',aqua='#55fff4',navy='#30234b',blue='#405088',red='#ec2652'
function bind(el,down,move,up){let id=null;el.onpointerdown=e=>{e.preventDefault();id=e.pointerId;el.setPointerCapture(id);down(e)};el.onpointermove=e=>{if(id===e.pointerId)move(e)};el.onlostpointercapture=e=>{if(id===e.pointerId){id=null;up(e)}};el.onpointerup=el.onpointercancel=e=>{if(id===e.pointerId){id=null;up(e)}}}
function spray(x,y,z,col,n=20){for(let i=0;i<n;i++)sparks.push([x,y,z,rand()*8-4,rand()*6,rand()*8-4,col,.25+rand()*.55])}
function project(x,y,z){
let dx=x-(F?0:px),dz=z-(F?0:pz),X=ca*dx-sa*dz,Z=sa*dx+ca*dz
let cosT=F?.80:inspectCat>=0?.954:.835,sinT=F?.60:inspectCat>=0?.30:.55,D=zoom-Z*cosT-y*sinT, k=side?scale:scale*zoom/Math.max(.05,D)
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
const coats=['#fdf3e5','#eaa05c','#d2ced5','#494751','#f5dbac','#646879']
const stripes=['#d5b79c','#974d23','#716a78','#24232d','#944821','#353748']
const iris=['#40cbb7','#a1c657','#88bada','#d5be55','#3fa9da','#f6bc41']
let inspectCat=-1,inspectAngle=0,turning=false
function hero(x=px,z=pz,n=R.team[0],a=face,S=1,attack=0){
let portrait=inspectCat>=0,player=x===px&&z===pz,walking=portrait?0:(player||R.team.includes(n)&&dist(x-px,z-pz)<5?run:0)
let t=clock,phase=walk+(player?0:n*1.8),bounce=-walking*.046*cos(phase*2)+.016*sin(t*3+n),jump=.25*sin(attack*9)
let cloth=clothes(n),fur=coats[n],dark=stripes[n],light=n===3||n===5?'#b6b3ae':'#fff8eb',p=palette(n),detail=portrait||player||F&&S>.85
ground(x,z,.61*S,'#4b203f66')
let {pt,line:L}=model(x,jump,z,a,S)
function body(u,v,q,X,Y,Z,color,quality=detail?9:6){
if(color[0]==='#'){
let P=pt(u,v,q),fuzz=color===fur||color===light
orb(P,X*S,Y*S,Z*S,color,fuzz);return}
if(portrait&&quality>6)quality+=5
let sections=quality>=11?8:quality>=8?5:3,prior
for(let k=0;k<=sections;k++){
let lat=pi*(k/sections-.5),r=cos(lat),row=[],y=v+Y*sin(lat)
for(let j=0;j<quality;j++){let theta=2*pi*j/quality
row.push(pt(u+X*r*cos(theta),y,q+Z*r*sin(theta)))}
if(prior)for(let j=0;j<quality;j++){let l=(j+1)%quality,theta=(j+.5)*2*pi/quality
let f=.91+.14*sin(lat-.25)+.095*cos(theta+a+1.5)
poly([prior[j],prior[l],row[l],row[j]],shade(color,Math.round(f*20)/20))}
prior=row
}}
function tuft(u,v,q,size,col,j=1){
poly([pt(u-j*size*.55,v,q),pt(u+j*.56*size,v+.04,q-.014),pt(u+j*size*.68,v-size*1.27,q+.01)],col,-.022)}
function hairs(y,z,X,Y,Z,count){
if(!portrait&&!detail)return
for(let k=0;k<count;k++){
let phi=k*2.39996,b=(k+.5)/count*1.88-.94,r=Math.sqrt(1-b*b),u=r*cos(phi),q=r*sin(phi)
if(q*cos(a-cam)+u*sin(cam-a)+.42*b<.05)continue
let col=k%5===1?shade(fur,.88):shade(fur,.96)
L([u*X,y+b*Y,z+q*Z],[u*(X+.018),y+b*Y-.026-.018*(k%3),z+q*(Z+.012)],portrait?.005:.012,col,-.029)
}}
let tail=[0,.86+bounce,-.18]
for(let k=1;k<=16;k++){
let f=k/16,v=[(.76+.15*sin(t*2))*f+.22*f*sin(3*t-4*f),.86+bounce-.53*sin(f*pi*.98)+.44*f*f-walking*.23*f,-.18-1.21*f+.57*f*f*f-walking*.52*f]
L(tail,v,.183-.068*f,k>14?light:(k%4===2||k===13?dark:fur));tail=v}
for(let j of [-1,1]){
let phaseJ=phase+(j===1?pi:0),swing=walking*cos(phaseJ),lift=walking*.24*Math.max(0,sin(phaseJ)),u=j*.204
let ankle=[u,.24+lift,swing*.39-.056],heel=[u,.414+lift*.64,swing*.29-.144],knee=[u,.595+lift*.63,.124+swing*.25]
L([u,.904+bounce,0],knee,.31,fur);L(knee,heel,.238,fur);L(heel,ankle,.17,fur)
L(ankle,[u,.117+lift,.049+swing*.39],.193,light)
body(u,.10+lift,.098+swing*.39,.149,.111,.207,light,6)
if(detail)for(let k=-1;k<=1;k++)L([u+k*.072,.101+lift,.18+swing*.39],[u+k*.072,.082+lift,.267+swing*.39-.026*Math.abs(k)],.076,light)
}
let lean=walking*.128+attack*.41
body(0,.909+bounce,-.028,.396,.399,.346,cloth[1])
body(0,1.31+bounce,lean,.411,.454,.367,cloth[1])
body(0,1.12+bounce,lean,.428,.098,.399,cloth[3])
L([-.23,1.58+bounce,lean+.32],[.22,1.1+bounce,lean+.39],.073,cloth[2])
L([-.23,1.58+bounce,lean-.32],[.22,1.1+bounce,lean-.39],.073,cloth[2])
for(let j of [-1,1])body(j*.36,1.49+bounce,lean,.158,.184,.207,cloth[2])

for(let j of [-1,1]){
let strike=j>0?attack*2.9:attack*.81,arm=-walking*.31*j*cos(phase)
let shoulder=[j*.316,1.53+bounce,lean],elbow=[j*.422,1.245+bounce+strike*.27,lean-.02+arm*.6],paw=[j*(.393+strike*.13),1.006+bounce+strike*.55+.042*sin(t*3+j),lean+.151+arm+strike*.65]
if(F){paw=j<0?[-.44,1.36+bounce,.9]:[.01,1.36+bounce,.5-attack*1.28];elbow=j<0?[-.51,1.32+bounce,.48]:[.39,1.38+bounce,.17-attack]}
L(shoulder,elbow,.224,cloth[1]);L(elbow,paw,.183,cloth[2])
body(...paw,.124,.156,.139,light,6)
if(detail)for(let k=-1;k<=1;k++)L([paw[0]+k*.06,paw[1]-.051,paw[2]+.048],[paw[0]+k*.06,paw[1]-.108,paw[2]+.085],.052,light)
}
if(F||portrait||player){
let side=F?.56:-.49,pull=F?attack*1.28:0,high=F?1.36:1.23
let prev=null
for(let l=-8;l<=8;l++){
let q=l/8,r=[-.44+q*.23,high+q*.89+bounce,side+.34*(1-q*q)]
if(prev)L(prev,r,Math.abs(l)>5?.045:.067,Math.abs(l)>5?cloth[3]:p.aqua)
if(Math.abs(l)===8)L(r,[.01,high+bounce,side-.06-pull],.013,'#fff3cc')
prev=r}
if(F)L([0,high,side-.06-pull],[-.44,high,1.61],.029,p.aqua)}
body(0,1.664+bounce,lean,.355,.103,.344,p.red,9)
L([0,1.651+bounce,lean+.327],[0,1.516+bounce,lean+.37],.074,p.gold)
body(0,1.509+bounce,lean+.39,.067,.082,.04,p.aqua,6)
let H=2.046+bounce+.019*sin(t*2+n),look=walking?.045*sin(phase):.206*sin(1.21*t+n)
let neck=model(x+(.061+lean)*S*sin(a),jump+H*S,z+(.061+lean)*S*cos(a),a+look,S)
pt=neck.pt;L=neck.line
body(0,0,.031,.526,.451,.457,fur,detail?12:8)
body(0,-.245,.246,.327,.169,.26,light,detail?9:6)
hairs(0,.031,.532,.459,.461,portrait?760:55)
for(let j of [-1,1]){
let twitch=.025*sin(t*2.4+j)+.046*Math.max(0,sin(t*4+j))**15
let tip=pt(j*(.447+twitch),.669+twitch,-.079),base=pt(j*.092,.289,.173),edge=pt(j*.486,.131,.125),back=pt(j*.279,.158,-.305)
poly([tip,edge,back],dark);poly([tip,back,base],fur);poly([base,edge,back],fur)
poly([tip,base,edge],fur,-.03)
poly([pt(j*(.425+twitch),.581+twitch,-.007),pt(j*.176,.317,.199),pt(j*.428,.216,.161)],'#db8786',-.072)
for(let k=0;k<4;k++)tuft(j*(.253+.039*k),.31+.018*k,.18,.052,light,j)
for(let k=0;k<4;k++)tuft(j*(.444-k*.023),.076-.089*k,.227,.124,k%2?light:fur,j)
for(let k=0;k<3;k++){
L([j*.478,.06-k*.092,.191],[j*.366,.01-k*.087,.346],.027,dark)
L([j*.429,.055-k*.087,-.18],[j*.21,.114-k*.1,-.365],.052,dark)}
let blink=(t+n*.62)%4.9<.11?.008:.102
body(j*.211,.037,.441,.127,blink,.041,'#2f2427',detail?9:6)
if(blink>.09){
body(j*.208,.032,.468,.101,.088,.036,iris[n],detail?9:6)
L([j*.201,-.014,.512],[j*.201,.092,.512],.047,ink)
L([j*.178,.074,.529],[j*.178,.089,.529],.028,'#ffffff')}
body(j*.106,-.147,.467,.149,.114,.117,light,detail?9:6)
L([j*.175,.389,.257],[j*.124,.226,.412],.031,dark)
L([j*.04,.442,.136],[j*.045,.302,.368],.043,dark)
L([0,-.191,.57],[j*.083,-.21,.568],.013,'#734145')
for(let k=0;k<3;k++){
L([j*.144,-.123-k*.026,.573],[j*(.708-k*.025),-.114-k*.089,.511],.009,'#fffbed')
if(detail)L([j*.121,-.131-k*.02,.582],[j*.122,-.13-k*.02,.582],.014,'#644448')}}
poly([pt(-.078,-.079,.591),pt(.078,-.079,.591),pt(0,-.146,.613)],'#bf7475',-.065)
L([0,-.139,.596],[0,-.191,.571],.013,'#734145')
if(attack>0)for(let j=-1;j<=1;j++){let prev;for(let k=0;k<12;k++){let u=k/7-.75,q=[sin(u)*1.28,-1.33+attack*3+.48*k/12+j*.13,cos(u)*1.62];if(prev)L(prev,q,.034,p.aqua);prev=q}}
}
function catView(i){
box.close();inspectCat=i;inspectAngle=0;turning=false;resetMotion()
$('travel').style.display='none';$('showcase').hidden=false;$('catName').textContent=nameOf(i)+' · '+cats[i][1]
}
function closeView(){
let i=inspectCat;inspectCat=-1;$('travel').style.display='';$('showcase').hidden=true;restoreField();profile(i)}
function portraitScene(dt){
if(!turning)inspectAngle+=dt*.32
px=pz=0;cam=0;ca=1;sa=0;zoom=13;sw=w*.5;viewY=h*.838;scale=Math.min(w/3.1,h/3.72)
let g=ctx.createLinearGradient(0,0,0,h);g.addColorStop(0,'#1d1733bf');g.addColorStop(.7,'#5b314eb0');g.addColorStop(1,'#161225');ctx.fillStyle=g;ctx.fillRect(0,0,w,h)
ring(0,0,1.18,'#ffd784');hero(0,0,inspectCat,inspectAngle,1,0)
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
if(menuOpen()){frame=ms;lastFrameSample=ms;frames=0;fallback=setTimeout(()=>draw(performance.now()),160);return}
if(document.hidden||ms-frame<(box.open?220:R.eco?31:15)){scheduleFrame();return}
let began=performance.now()
if(!box.open){frames++;if(ms-lastFrameSample>1200){fps=Math.round(frames*1000/(ms-lastFrameSample));lastFrameSample=ms;frames=0}}
else{frames=0;lastFrameSample=ms}
let dt=Math.min(.10,(ms-frame)/1000);frame=ms;clock+=dt
w=c.clientWidth;h=c.clientHeight
let ratio=Math.min(R.eco?1:1.4,devicePixelRatio||1,(R.eco?1000*pixelBudget:1600*pixelBudget)/Math.max(w,h))
if(c.width!==Math.round(w*ratio)||c.height!==Math.round(h*ratio)){c.width=Math.round(w*ratio);c.height=Math.round(h*ratio);ctx.setTransform(ratio,0,0,ratio,0,0)}
ctx.clearRect(0,0,w,h);faces=[]
if(inspectCat>=0)portraitScene(dt);else if(F)showStage(dt);else field(dt)
faces.sort((a,b)=>b[0]-a[0])
ctx.lineJoin=ctx.lineCap='round'
for(let [D,col,ps,d,sprite] of faces){
if(sprite){ctx.drawImage(...sprite);continue}
ctx.beginPath();ctx.moveTo(ps[0][0],ps[0][1]);for(let i=1;i<ps.length;i++)ctx.lineTo(ps[i][0],ps[i][1])
if(!d){ctx.closePath();ctx.fillStyle=col;ctx.fill()}
if(d||!R.eco){ctx.lineWidth=d||.53;ctx.strokeStyle=col;ctx.stroke()}}
if(F)shotEffects();else if(inspectCat<0)labels()
for(let p of sparks){p[7]-=dt;p[4]-=10*dt;for(let j=0;j<3;j++)p[j]+=p[j+3]*dt;let [x,y,D]=project(...p);if(!side&&D<1)continue;ctx.fillStyle=p[6];ctx.fillRect(x,y,7*p[7],7*p[7])}sparks=sparks.filter(p=>p[7]>0)
for(let i=0;i<38;i++){let x=(i*173+ms*.024)%w,y=h-(i*83+ms*.013*(1+i%3))%h;ctx.fillStyle='#ffdf82';ctx.globalAlpha=.46+.4*sin(i+clock*4);ctx.fillRect(x,y,3,2)}
for(let o of particles){ctx.globalAlpha=Math.min(1,o.l*2);o.x+=o.vx*dt*60;o.y+=o.vy*dt*60;o.l-=dt*1.42;if(o.str){ctx.font='900 21px system-ui';ctx.textAlign='center';ctx.lineWidth=4;ctx.strokeStyle=ink;ctx.strokeText(o.str,o.x,o.y);ctx.fillStyle='#ffefa5';ctx.fillText(o.str,o.x,o.y)}else{ctx.fillStyle=o.color;ctx.fillRect(o.x,o.y,5,5);o.vy+=dt*12}}
particles=particles.filter(o=>o.l>0);ctx.globalAlpha=1
if(!box.open){cpuCost=cpuCost*.85+(performance.now()-began)*.15;workload+=performance.now()-began
if(++perfCount===24){let budget=R.eco?29:16;pixelBudget=clamp(pixelBudget+(workload/24>budget?-.1:workload/24<budget*.6?.05:0),.72,1);workload=perfCount=0}}
scheduleFrame()}
