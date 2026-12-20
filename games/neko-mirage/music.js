let score,master,beat=0,nextNote=0,battleSong=false
function startScore(){
if(!s.audio)return
try{
if(!score){
score=new AudioContext();master=score.createGain();master.gain.value=.34
let comp=score.createDynamicsCompressor();master.connect(comp);comp.connect(score.destination)
let echo=score.createDelay(),send=score.createGain();send.gain.value=.17;echo.delayTime.value=.34;master.connect(echo);echo.connect(send);send.connect(comp)
setInterval(scheduleMusic,85)
}
if(score.state==='suspended')score.resume()
}catch{}}
addEventListener('pointerdown',startScore,{passive:true});addEventListener('keydown',startScore)
function musicToggle(){s.audio=!s.audio;if(!s.audio){score?.suspend();ac?.suspend()}else{startScore();ac?.resume()}save();party()}
document.addEventListener('visibilitychange',()=>{if(document.hidden)score?.suspend();else if(s.audio)score?.resume()})
function note(m,start,len,gain,type='sine',soft=false){
let o=score.createOscillator(),v=score.createGain(),f=440*2**((m-69)/12);o.type=type==='kick'?'sine':type;o.frequency.value=f
if(type==='kick'){o.type='sine';o.frequency.setValueAtTime(138,start);o.frequency.exponentialRampToValueAtTime(42,start+.16)}
v.gain.setValueAtTime(.0001,start);v.gain.exponentialRampToValueAtTime(gain,start+(soft?.14:.012));v.gain.exponentialRampToValueAtTime(.0001,start+len);o.connect(v);v.connect(master);o.start(start);o.stop(start+len+.01)}
const theme=[0,3,7,10,12,10,7,5,3,5,7,3,2,0,-2,-5,0,7,12,15,14,12,10,7,8,7,3,5,2,3,0,-5]
const reply=[12,14,15,19,17,15,14,10,8,12,10,7,5,7,8,10,12,7,5,3,5,7,10,8,7,3,2,-2,0,0,0,0]
function scheduleMusic(){
if(!s.audio||!score||document.hidden||score.state!=='running')return
if(!!F!==battleSong){beat=0;battleSong=!!F}
let d=60/(F?144:94)/2,root=50+[0,2,-2,5,3][age()]
if(nextNote<score.currentTime)nextNote=score.currentTime+.05
while(nextNote<score.currentTime+.22){
let t=nextNote,i=beat%8,b=Math.floor(beat/8)%8,r=root+[0,-4,3,-2,0,5,-4,-2][b],third=[0,4,5].includes(b)?3:4
if(i===0){for(let k of [0,third,7])note(r+k,t,9*d,.067,'triangle',true)}
note(r+[12,19,12+third,19,24,19,12+third,19][i],t,d*2.7,.052,'triangle')
if(i%2===0||F)note(r-12,t,d*2,.14)
if(beat%2===0&&beat%64!==30){let m=root+12+(beat%128>=64?reply:theme)[Math.floor(beat/2)%32];note(m,t,d*3.3,.12,'sine',true);note(m+12,t,d*2,.017,'triangle')}
if(i===0||i===4||F&&[3,6].includes(i))note(36,t,.29,F?.33:.16,'kick')
if(F&&i%2)note(r+7,t,d*1.2,.086,'triangle')
if(beat%128>=64&&i===2)note(r+7,t,d*5,.044,"triangle",true)
if(F&&i%2===0)note(r+[0,0,7,0,12,0,7,0][i],t,d*.85,.091,"triangle")
nextNote+=d;beat++
}}
