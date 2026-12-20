const cats=[
['Nara','Pemanah','Belah Fajar',85,16,'Serang 2×. Jika perisai pecah, serang 3×.','Pecahkan perisai dengan serangan biasa, lalu gunakan Belah Fajar.','Kurir istana yang membawa surat kematiannya sendiri.'],
['Bram','Penjaga','Benteng',118,11,'Serang dan beri seluruh tim pelindung 22 HP.','Gunakan Benteng sebelum hantaman berat.','Mantan sipir yang mengingat nama setiap tahanan yang ia bebaskan.'],
['Lumi','Tabib','Embun',79,12,'Pulihkan 26 HP semua anggota yang masih berdiri.','Terima satu serangan lalu pulihkan HP dengan Embun.','Ia mendengar suara ibunya dari pipa air yang sudah kering.'],
['Sable','Pengintai','Sabotase',82,17,'Serang 1,5× dan hancurkan semua lapisan perisai.','Gunakan Sabotase saat lawan masih berperisai.','Ia menjual peta palsu kepada dua pihak untuk membiayai dapur umum.'],
['Piko','Teknisi','Dinamo',94,14,'Serang dan tambah 3 daya tim.','Gunakan Dinamo dua kali sebelum menang.','Perancang pompa yang dulu ia kira akan menghapus kemiskinan.'],
['Veyr','Peramal','Gerhana',84,18,'Serang 2× dan batalkan satu serangan musuh.','Batalkan hantaman berat dengan Gerhana.','Pewaris takhta yang diam-diam meminta rakyat melupakan namanya.']]
let R=s.story??={team:[0,1,2],units:cats.map(()=>({lv:1,xp:0,skin:0,master:false,path:0})),done:0,choices:[],fort:0,eco:true,stars:0,record:0}
if(!R.sera){
R.sera=true;R.legacy={done:R.done,choices:R.choices,world:R.world}
R.have=Array.from({length:Math.min(6,3+R.done)},(_,i)=>i);R.done=0;R.world=null;R.choices=[];R.tickets=8;R.pity=0;R.wardrobe=[0];R.read=-1
}
let inRPG=true,F=null,page=0,focus=0,pose=0,fxid=0,flash=0,stageClock=0,lock=false,preview=-1
const box=$('box'),unit=i=>R.units[i],nameOf=i=>cats[i][0],owned=()=>R.have.length,needed=i=>40+unit(i).lv*15,
maxLife=i=>cats[i][3]+(unit(i).lv-1)*11+R.fort*5+(unit(i).path===2?32:0),
powerOf=i=>cats[i][4]+(unit(i).lv-1)*3+(unit(i).path===1?5:0)+(unit(i).master?3:0),
pic=(i,big=false)=>'<div class="portrait '+(big?'big':'')+'" style="background-position:'+(i%3*50)+'% '+(i<3?0:100)+'%"></div>',
btn=(t,fn,cl='',off=false)=>'<button class="'+cl+'" onclick="'+fn+'" '+(off?'disabled':'')+'>'+t+'</button>',
bar=(v,m)=>'<div class=bar><i style="width:'+Math.max(0,Math.min(100,v/m*100))+'%"></i></div>',
pad=n=>String(n).padStart(2,'0'),title=i=>chapters[chapter()][0],current=()=>chapter()
const furs=['#fff4e4','#ffa94e','#e4daff','#484764','#ffcd91','#676094'],cloaks=['#ed3453','#4b8ada','#bd6bee','#27c9ae','#f78c31','#b91752']
function palette(i){let k=unit(i).skin;return {white:furs[i],ivory:furs[i],navy:['#282148','#18555e','#61245b'][k],blue:['#415982','#1d9f9d','#ab4780'][k],red:[cloaks[i],'#70fff3','#ffca44'][k],gold:['#ffc343','#aedfff','#fff490'][k],aqua:['#63ffff','#c7ff74','#ff86fd'][k]}}
function modal(t,body){box.innerHTML='<div class=row><h2>'+t+'</h2>'+btn('✕','box.close()','glass')+'</div><div class=stack>'+body+'</div>';if(!box.open)box.showModal();box.scrollTop=0}
box.onclose=()=>{preview=-1}
function commit(){save()}
function row(i,combat=false){
let a=unit(i),t=combat?F.life[i]:a.xp,m=combat?battleMax(i):needed(i)
return btn(pic(i)+'<div class=space><b>'+nameOf(i)+'</b> <span>Lv. '+a.lv+'</span><small>'+cats[i][1]+'</small>'+bar(t,m)+'<small>'+(combat?'HP ':'XP ')+t+' / '+m+(combat&&F.guard[i]?' ◆'+F.guard[i]:'')+'</small></div>',combat?'info('+i+')':'profile('+i+')','unit '+(combat?(t<=0?'ko':actor()===i?'turn':''):''))
}
function home(){
box.close();shooting=false;preview=-1;F=null;lock=false;resetMotion();dead=0;slash=0;py=0;run=0;hit=0;quake=0;warning=false;particles=[];sparks=[];rings=[]
$('game').className='field';restoreField();commit()
}
function eco(){R.eco=!R.eco;save();party()}
function dialogue(k){
let i=chapter(),a=chapters[i],speaker=a[k?6:4],id=cats.findIndex(c=>c[0]===speaker)
modal('Zaman '+(age()+1)+' / '+a[1],k<2?'<div class=row>'+(id>=0?pic(id):'')+'<b>'+speaker+'</b></div><p>“'+a[k?7:5]+'”</p>'+btn('Lanjut →','dialogue('+(k+1)+')','gold'):'<p>Hadapi '+a[2]+'. Pilihanmu menentukan peninggalan regu di masa depan.</p>'+btn(a[8]+'<small>+20 HP tiap anggota</small>','start(0,'+i+',0)','choice')+btn(a[9]+'<small>Mulai dengan 55 energi</small>','start(0,'+i+',1)','choice'))
}
function atlas(){modal('Jalur hujan',chapters.map((a,i)=>btn(pad(i+1)+' · '+a[0]+'<small>'+(i<R.done?'✓ '+a[8+R.choices[i]]:i===R.done?a[1]:'Terkunci')+'</small>',i===R.done?'guide()':'journal('+i+')','choice '+(i===R.done?'mark':''),i>R.done)).join('')+(R.done===10?btn('Epilog · '+ending(),'atlas()','choice'):'')+btn('Kembali','party()'))}
function journal(i){let a=chapters[i];modal(a[1],'<p>'+a[3]+'</p><p>'+a[4]+' — '+a[5]+'</p><p>'+a[6]+' — '+a[7]+'</p><b>'+a[8+R.choices[i]]+'</b><p>'+a[10]+'</p>'+btn('Kembali ke peta','atlas()'))}
function roster(slot=-1){
modal('Formasi 3 anggota','<small>'+(slot<0?'Pilih anggota aktif yang ingin diganti.':'Pilih pengganti untuk '+nameOf(R.team[slot])+'.')+'</small>'+cats.map((a,i)=>btn(pic(i)+'<div><b>'+a[0]+' · '+a[1]+'</b><small>'+(!R.have.includes(i)?'Panggil atau tamatkan bab '+(i-2)*2:'Lv. '+unit(i).lv+(R.team.includes(i)?' • Aktif':' • Cadangan'))+'</small></div>',slot<0?(R.team.includes(i)?'roster('+R.team.indexOf(i)+')':'profile('+i+')'):'swap('+slot+','+i+')','unit '+(R.team[slot]===i?'mark':''),!R.have.includes(i))).join('')+btn('Selesai','home()','gold'))}
function swap(slot,i){let j=R.team.indexOf(i);if(j>=0)R.team[j]=R.team[slot];R.team[slot]=i;home();roster()}
function info(i){modal(nameOf(i),pic(i)+'<b>'+cats[i][2]+'</b>'+cats[i][5]+'<small>ATK '+powerOf(i)+' · HP '+maxLife(i)+'</small>')}
function xp(i,n){let a=unit(i);a.xp+=n;while(a.xp>=needed(i)){a.xp-=needed(i);a.lv++}}
function train(i){let cost=60*unit(i).lv;if(s.cash<cost)return;s.cash-=cost;xp(i,35);tone(710);profile(i)}
function profile(i){
preview=i;let a=unit(i),q=cats[i],price=60*a.lv
modal(q[0]+' · '+q[1],'<div class=row>'+pic(i,true)+'<div class=space><b>Lv. '+a.lv+' · '+powerOf(i)+' ATK · '+maxLife(i)+' HP</b>'+bar(a.xp,needed(i))+'<small>'+a.xp+' / '+needed(i)+' XP</small></div></div><small>'+['Pembawa lonceng terakhir dari Sumur Kesembilan.','Pelindung anak-anak tanpa nomor.','Penyembuh penjaga benih.','Pemburu pengintai SERA.','Teknisi pemecah kode menara.','Pemimpin perlawanan klan besi.'][i]+'</small><div class=line><b>'+skillNames[i]+'</b> · '+skillDesc[i]+'</div>'+btn('+35 XP  ·  '+price+' koin','train('+i+')','',s.cash<price)+(a.lv>=3?'<small>Spesialisasi Lv. 3 · Bebas diganti</small><div class=row>'+[1,2].map(j=>btn(j===1?'+5 ATK':'+32 HP','unit('+i+').path='+j+';profile('+i+')',a.path===j?'mark':'')).join('')+'</div>':'<small>Lv. 3 membuka spesialisasi serangan atau ketahanan.</small>')+btn('Toko pakaian','shop('+i+')')+btn('Lihat model 3D','catView('+i+')','mark')+'<b>Skin 3D</b><div class=row>'+['Asli','Oasis','Surya'].map((t,j)=>btn(t,'dress('+i+','+j+')',a.skin===j?'mark':'',j===1&&a.lv<2||j===2&&!a.master)).join('')+'</div><small>Oasis terbuka di Lv. 2. Taklukkan ujian pribadi untuk Surya dan +3 ATK.</small><div class=line>'+'Ujian solo · Gunakan jurus dan elak minimal sekali, lalu menang.</div>'+btn(a.master?'✓ Ujian selesai':'Ujian solo · Lv. 2','start(1,'+i+')','gold',a.master||a.lv<2)+btn('Kembali','home()'))
commit();refreshUnits()}
function dress(i,j){unit(i).skin=j;tone(610);profile(i)}
function refreshUnits(){}
function camp(){let price=R.fort+1
modal('Markas · Lv. '+price,'<p>Setiap peningkatan menambah 5 HP untuk tiap kucing dan memperkuat regu untuk bab berikutnya.</p><small>✦ '+R.stars+' lencana · Menangkan bab atau ujian untuk mendapatkannya.</small>'+btn(R.fort===4?'Markas maksimal':'Bangun · '+price+' lencana','upgradeCamp()','gold',R.stars<price||R.fort>=4)+btn('Kembali','party()'))}
function upgradeCamp(){R.stars-=++R.fort;home();camp()}
function finish(ok){
if(F.kind===4){home();modal('Latihan selesai',btn('Kembali','openMenu()'));return}
let f=F,trial=f.kind===1,id=f.id,story=f.kind===0,fail=trial&&(!f.task||!f.dashes)
if(!ok||fail){home();modal(ok?'Syarat belum terpenuhi':'Regu mundur','<p>'+(trial?'Gunakan jurus dan elak minimal sekali.':'Keluar dari zona merah, tekan Elak saat musuh menyerang, dan ganti anggota saat HP menipis.')+'</p>'+btn('Coba lagi','start('+f.kind+','+id+','+f.choice+')','gold')+btn('Atur regu','home()'));return}
let reward=story?75+id*8:trial?55:f.kind===2?115:42,coins=story?160+id*50:65,old=f.team.map(i=>unit(i).lv),recruit=''
for(let i of f.team)xp(i,reward)
if(f.kind===3)W.victory=true;R.tickets+=story?3:1;
if(story){
R.done++;R.choices.push(f.choice);R.stars++;s.gem+=2
if([1,3,5].includes(id)){let j=3+(id-1)/2;if(!R.have.includes(j)){R.have.push(j);unit(j).lv=Math.max(unit(j).lv,R.done+1);recruit='<div class="row line">'+pic(j)+'<div><b>'+nameOf(j)+' bergabung!</b><br>'+cats[j][1]+' · Lv. '+unit(j).lv+'</div></div>'}
else{unit(j).rank=(unit(j).rank||0)+1;recruit='<small>Resonansi '+nameOf(j)+' naik satu tingkat.</small>'}}}
if(trial){unit(id).master=true;R.stars++}
if(f.kind===2){R.record++;s.gem+=2}
earn(coins);tone(980,.5);home()
modal(story?'Bab '+(id+1)+' selesai':trial?'Ujian ditaklukkan':'Menang!',(story?'<p>'+chapters[id][10]+'</p>':'')+recruit+'<b class=mint>+'+reward+' XP per anggota · +'+coins+' koin · +'+(story?3:1)+' tiket</b><small>'+f.team.map((j,k)=>nameOf(j)+' Lv. '+old[k]+' → '+unit(j).lv).join(' · ')+'</small>'+(trial?'<b>Skin Surya, +3 ATK dan 1 lencana terbuka.</b>':story?'<b>+1 lencana · +2 kristal</b>':'')+btn(story&&id===9?'Baca epilog':'Kembali ke dunia',story&&id===9?'epilogue()':story?'backWorld()':'home()','gold')+(recruit?btn('Ganti formasi','roster()'):''))
}
