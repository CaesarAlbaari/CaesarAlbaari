const cats=[
['Nara','Pendekar','Belah Fajar',85,16,'Serang 2×. Jika perisai pecah, serang 3×.','Pecahkan perisai dengan serangan biasa, lalu gunakan Belah Fajar.','Kurir istana yang membawa surat kematiannya sendiri.'],
['Bram','Penjaga','Benteng',118,11,'Serang dan beri seluruh tim pelindung 22 HP.','Gunakan Benteng sebelum hantaman berat.','Mantan sipir yang mengingat nama setiap tahanan yang ia bebaskan.'],
['Lumi','Tabib','Embun',79,12,'Pulihkan 26 HP semua anggota yang masih berdiri.','Terima satu serangan lalu pulihkan HP dengan Embun.','Ia mendengar suara ibunya dari pipa air yang sudah kering.'],
['Sable','Pengintai','Sabotase',82,17,'Serang 1,5× dan hancurkan semua lapisan perisai.','Gunakan Sabotase saat lawan masih berperisai.','Ia menjual peta palsu kepada dua pihak untuk membiayai dapur umum.'],
['Piko','Teknisi','Dinamo',94,14,'Serang dan tambah 3 daya tim.','Gunakan Dinamo dua kali sebelum menang.','Perancang pompa yang dulu ia kira akan menghapus kemiskinan.'],
['Veyr','Peramal','Gerhana',84,18,'Serang 2× dan batalkan satu serangan musuh.','Batalkan hantaman berat dengan Gerhana.','Pewaris takhta yang diam-diam meminta rakyat melupakan namanya.']]
const chapters=[
['Sumur Kesembilan','Hari tanpa bayangan','Kumbang Pajak','Ayah Nara digantung karena mencuri hujan. Pagi ini, tujuh tahun kemudian, istana menagih pajak air dengan tanda tangannya.','Lumi','Lihat capnya. Tinta ini masih basah. Di baliknya ada nama tiga ratus anak yang belum lahir.','Bram','Kita bisa membobol gudang. Kalau kita buka pintu air, para penjaga akan membakar daftar itu.','Buka pintu air untuk warga','Selamatkan daftar kelahiran','Di dasar gudang ada tengkorak logam dengan suara ayah Nara. Ia menyebut alamat seorang pemalsu peta.'],
['Pasar Kaca','Harga sebuah nama','Elang Sensus','Sable mengenali alamat itu. Bertahun-tahun ia dibayar untuk menghapus desa dari peta kerajaan. Semua desa itu masih berdiri.','Sable','Desa yang hilang dari peta tak lagi membayar pajak. Tapi anak-anaknya juga tak bisa membeli air.','Nara','Ada dua salinan peta. Satu di pasar dan satu lagi dijahit di balik jubahku sejak aku kecil.','Terbitkan peta desa yang hilang','Tukar peta dengan arsip rahasia','Sebuah peta di bawah cahaya bulan ternyata gambar rangkaian mesin. Desa-desa itu membentuk satu pompa raksasa.'],
['Biara Garam','Paduan suara orang mati','Rahib Mekanis','Di bawah biara, Piko menemukan gulungan suara para terhukum. Salah satunya membisikkan doa masa kecil Lumi.','Piko','Mesin ini meramal hujan dengan ingatan para tahanan. Setiap ramalan menghapus satu kenangan.','Lumi','Kalau kita hentikan, ibu tetap ingat aku. Tapi besok dua kota tak akan tahu kapan badai tiba.','Matikan mesin dan evakuasi warga','Salin ramalan terakhir','Ramalan menunjuk ke istana. Nama pembuat keputusan tertua di mesin itu adalah Nara, padahal usianya baru dua puluh tahun.'],
['Pelabuhan Debu','Kembar di dalam mesin','Pemungut Utang','Pangeran Veyr menyerahkan diri. Ia membawa salinan ingatan Nara saat berumur enam tahun, diambil untuk meramal siapa yang akan memberontak.','Veyr','Ayahmu membangun pemberontakan ini mengikuti petunjuk salinanmu. Ia juga memerintahkan penangkapannya sendiri.','Nara','Kalau semua langkahku sudah dihitung, kenapa kau berani datang sendirian?','Adili Veyr di hadapan pengungsi','Sembunyikan Veyr sebagai saksi','Veyr mengaku bahwa badai berikutnya akan membuka laut bawah tanah. Istana berniat menjual air yang sebenarnya akan melimpah.'],
['Arsip Malam','Pemberontakan terjadwal','Sayap Nubuat','Di ruang arsip, Nara kecil menyapa dari balik kaca. Ia sudah menyaksikan 8.011 kemungkinan kemenangan pasukan ini.','Nara kecil','Di setiap kemenangan, orang yang menguasai sumur pertama kelak menjadi raja. Aku lelah menghitung.','Bram','Surat yang kubawa saat menangkap ayahmu ditandatangani olehmu. Aku baru paham sekarang.','Serahkan kunci sumur kepada desa','Simpan kunci untuk audit istana','Salinan itu menunjukkan satu masa depan yang belum dihitung. Tak ada satu pun pemilik kunci yang tahu letak semua sumur.'],
['Laut yang Terkubur','Takhta terakhir','Mahkota Pasang','Ketika pasir mulai mendidih, suara ayah Nara memenuhi lembah. Ia meminta satu hal terakhir. Biarkan mesin memilih penerusnya.','Ayah','Aku pernah membiarkan sebuah desa mati agar sembilan desa bertahan. Maukah kau menanggung pilihan itu?','Nara','Aku memegang dua kabel. Satu terhubung ke menara desa. Satu lagi ke seluruh ingatan yang pernah dicuri kerajaan.','Bagikan kendali lewat menara desa','Bebaskan ingatan lewat arsip','Air pertama jatuh dari langit. Selama satu menit, tiada satu pun suara mesin yang terdengar.']]
let R=s.story??={team:[0,1,2],units:cats.map(()=>({lv:1,xp:0,skin:0,master:false,path:0})),done:0,choices:[],fort:0,eco:true,stars:0,record:0}
let inRPG=true,F=null,page=0,focus=0,pose=0,fxid=0,flash=0,stageClock=0,lock=false,preview=-1
const box=$('box'),unit=i=>R.units[i],nameOf=i=>cats[i][0],owned=()=>Math.min(6,R.done+3),needed=i=>40+unit(i).lv*15,
maxLife=i=>cats[i][3]+(unit(i).lv-1)*11+R.fort*5+(unit(i).path===2?32:0),
powerOf=i=>cats[i][4]+(unit(i).lv-1)*3+(unit(i).path===1?5:0)+(unit(i).master?3:0),
pic=(i,big=false)=>'<div class="portrait '+(big?'big':'')+'" style="background-position:'+(i%3*50)+'% '+(i<3?0:100)+'%"></div>',
btn=(t,fn,cl='',off=false)=>'<button class="'+cl+'" onclick="'+fn+'" '+(off?'disabled':'')+'>'+t+'</button>',
bar=(v,m)=>'<div class=bar><i style="width:'+Math.max(0,Math.min(100,v/m*100))+'%"></i></div>',
pad=n=>String(n).padStart(2,'0'),title=i=>chapters[i][0],current=()=>Math.min(R.done,5)
const furs=['#fff4e4','#ffa94e','#e4daff','#484764','#ffcd91','#676094'],cloaks=['#ed3453','#4b8ada','#bd6bee','#27c9ae','#f78c31','#b91752']
function palette(i){let k=unit(i).skin;return {white:furs[i],ivory:furs[i],navy:['#282148','#18555e','#61245b'][k],blue:['#415982','#1d9f9d','#ab4780'][k],red:[cloaks[i],'#70fff3','#ffca44'][k],gold:['#ffc343','#aedfff','#fff490'][k],aqua:['#63ffff','#c7ff74','#ff86fd'][k]}}
function modal(t,body){box.innerHTML='<div class=row><h2>'+t+'</h2>'+btn('✕','box.close()','glass')+'</div><div class=stack>'+body+'</div>';if(!box.open)box.showModal();box.scrollTop=0}
box.onclose=()=>{preview=-1}
function commit(){save();render()}
function row(i,combat=false){
let a=unit(i),t=combat?F.life[i]:a.xp,m=combat?battleMax(i):needed(i)
return btn(pic(i)+'<div class=space><b>'+nameOf(i)+'</b> <span>Lv. '+a.lv+'</span><small>'+cats[i][1]+'</small>'+bar(t,m)+'<small>'+(combat?'HP ':'XP ')+t+' / '+m+(combat&&F.guard[i]?' ◆'+F.guard[i]:'')+'</small></div>',combat?'info('+i+')':'profile('+i+')','unit '+(combat?(t<=0?'ko':actor()===i?'turn':''):''))
}
function home(){
box.close();preview=-1;F=null;lock=false;inRPG=true;boss=0;dead=0;hold=false;keys={};slash=0;py=0;run=0;hit=0;quake=0;cam=0;side=false;px=pz=0;ex=3;ez=-1;warning=false;particles=[];sparks=[];rings=[]
$('game').className='jrpg';let i=current(),a=chapters[i],end=R.done===6
$('world').style.filter='hue-rotate('+[0,320,245,15,280,345][i]+'deg)'
$('scene').innerHTML='<div class="row top"><div><label>'+(end?'EPILOG':'BAB '+pad(i+1)+' / 06')+'</label><h1>'+a[0]+'</h1></div>'+btn(R.eco?'◈ Hemat':'◈ Halus','eco()','glass')+'</div><div class=story><label>'+(end?'HUJAN PERTAMA':a[1].toUpperCase())+'</label><p>'+(end?ending():a[3])+'</p>'+btn(end?'Tantang Menara • Lantai '+(R.record+1):'Lanjutkan cerita  →',end?'start(2,R.record)':'dialogue(0)','gold')+'</div>'
$('team').innerHTML='<div class=row><h2>Regu pengelana</h2><small class=mint>'+owned()+' / 6 direkrut</small></div><div class=squad>'+R.team.map(i=>row(i)).join('')+'</div><div class=row><b>Markas Lv. '+(R.fort+1)+'</b><small>✦ '+R.stars+' lencana</small></div><div class=tools>'+btn('♜ Formasi','roster()')+btn('◇ Peta & kisah','atlas()')+btn('✦ Markas','camp()')+btn('⚔ Patroli bebas','patrol()')+'</div>'
commit()
}
function eco(){R.eco=!R.eco;home()}
function patrol(){box.close();inRPG=false;$('game').className='';mode(!!s.side);resetHunt();auto=true;render()}
function ending(){let n=R.choices.reduce((a,b)=>a+b,0)
return R.choices[5]===0?(n<=2?'Enam desa berbagi kendali air. Nara menjadi kurir lagi. Surat pertamanya berisi penolakan dari desa terkecil, dan untuk pertama kalinya mereka boleh menolak.':'Menara desa menyala, tetapi tak ada yang percaya pada peta kerajaan. Bram menjaga sumur seorang diri sampai Lumi datang membawa enam kursi.'):(n>=3?'Nama para tahanan kembali ke arsip. Suara ayah Nara lenyap setelah menyebut namanya sekali lagi. Setiap tahun anak-anak membacakan nama para korban di tepi laut.':'Rakyat menerima ingatan yang hilang, tetapi desa-desa memutus sambungan istana. Di dua tepi laut lahir dua kerajaan dengan cerita berbeda tentang Nara.')}
function dialogue(k){
let a=chapters[current()],i=current(),speaker=k===0?a[4]:a[6],id=cats.findIndex(c=>c[0]===speaker)
let echo=i?['Pintu air yang kau buka menarik pengungsi ke pasar.','Peta terbuka membuat para pemburu pajak tiba lebih dulu.','Para pengungsi membawa mesin yang sudah senyap.','Rakyat menuntut rekaman pengakuan Veyr.','Kunci desa berputar satu per satu.'][i-1]:''
if(i&&R.choices[i-1])echo=['Daftar yang kau rebut masih berbau asap.','Arsip itu menyebut nama ibu Lumi.','Ramalan terakhir telah menghapus nama Lumi dari ingatan ibunya.','Veyr bersaksi dari persembunyian.','Kunci yang kau simpan cocok dengan lubang di takhta.'][i-1]
modal('Bab '+(i+1)+' · '+a[1],(k===0&&echo?'<small>'+echo+'</small>':'')+(k<2?'<div class=row>'+pic(Math.max(0,id))+'<b>'+speaker+'</b></div><p>“'+a[k?7:5]+'”</p>'+btn('Lanjut →','dialogue('+(k+1)+')','gold'):'<p>Keputusanmu akan dicatat setelah menang melawan '+a[2]+'.</p>'+btn(a[8]+'<small>Ikatan desa · +14 HP tiap anggota</small>','start(0,'+i+',0)','choice')+btn(a[9]+'<small>Rahasia istana · Mulai dengan 5 daya</small>','start(0,'+i+',1)','choice')))
}
function atlas(){modal('Jalur hujan',chapters.map((a,i)=>btn(pad(i+1)+' · '+a[0]+'<small>'+(i<R.done?'✓ '+a[8+R.choices[i]]:i===R.done?a[1]:'Terkunci')+'</small>',i===R.done?'dialogue(0)':'journal('+i+')','choice '+(i===R.done?'mark':''),i>R.done)).join('')+(R.done===6?btn('Epilog · '+ending(),'atlas()','choice'):'')+btn('Latihan regu • Lv. '+(1+current()),'start(3,current())'))}
function journal(i){let a=chapters[i];modal(a[1],'<p>'+a[3]+'</p><p>'+a[4]+' — '+a[5]+'</p><p>'+a[6]+' — '+a[7]+'</p><b>'+a[8+R.choices[i]]+'</b><p>'+a[10]+'</p>'+btn('Kembali ke peta','atlas()'))}
function roster(slot=-1){
modal('Formasi 3 anggota','<small>'+(slot<0?'Pilih anggota aktif yang ingin diganti.':'Pilih pengganti untuk '+nameOf(R.team[slot])+'.')+'</small>'+cats.map((a,i)=>btn(pic(i)+'<div><b>'+a[0]+' · '+a[1]+'</b><small>'+(i>=owned()?'Rekrut setelah bab '+(i-2):'Lv. '+unit(i).lv+(R.team.includes(i)?' • Aktif':' • Cadangan'))+'</small></div>',slot<0?(R.team.includes(i)?'roster('+R.team.indexOf(i)+')':'profile('+i+')'):'swap('+slot+','+i+')','unit '+(R.team[slot]===i?'mark':''),i>=owned())).join('')+btn('Selesai','home()','gold'))}
function swap(slot,i){let j=R.team.indexOf(i);if(j>=0)R.team[j]=R.team[slot];R.team[slot]=i;home();roster()}
function info(i){modal(nameOf(i),pic(i)+'<b>'+cats[i][2]+'</b>'+cats[i][5]+'<small>ATK '+powerOf(i)+' · HP '+maxLife(i)+'</small>')}
function xp(i,n){let a=unit(i);a.xp+=n;while(a.xp>=needed(i)){a.xp-=needed(i);a.lv++}}
function train(i){let cost=60*unit(i).lv;if(s.cash<cost)return;s.cash-=cost;xp(i,35);tone(710);profile(i)}
function profile(i){
preview=i;let a=unit(i),q=cats[i],price=60*a.lv
modal(q[0]+' · '+q[1],'<div class=row>'+pic(i,true)+'<div class=space><b>Lv. '+a.lv+' · '+powerOf(i)+' ATK · '+maxLife(i)+' HP</b>'+bar(a.xp,needed(i))+'<small>'+a.xp+' / '+needed(i)+' XP</small></div></div><small>'+q[7]+'</small><div class=line><b>'+q[2]+'</b> · '+q[5]+'</div>'+btn('+35 XP  ·  '+price+' koin','train('+i+')','',s.cash<price)+(a.lv>=3?'<small>Spesialisasi Lv. 3 · Bebas diganti</small><div class=row>'+[1,2].map(j=>btn(j===1?'+5 ATK':'+32 HP','unit('+i+').path='+j+';profile('+i+')',a.path===j?'mark':'')).join('')+'</div>':'<small>Lv. 3 membuka spesialisasi serangan atau ketahanan.</small>')+'<b>Skin 3D</b><div class=row>'+['Asli','Oasis','Surya'].map((t,j)=>btn(t,'dress('+i+','+j+')',a.skin===j?'mark':'',j===1&&a.lv<2||j===2&&!a.master)).join('')+'</div><small>Oasis terbuka di Lv. 2. Taklukkan ujian pribadi untuk Surya dan +3 ATK.</small><div class=line>'+q[6]+'</div>'+btn(a.master?'✓ Ujian selesai':'Ujian solo · Lv. 2','start(1,'+i+')','gold',a.master||a.lv<2)+btn('Kembali','home()'))
commit();refreshUnits()}
function dress(i,j){unit(i).skin=j;tone(610);profile(i)}
function refreshUnits(){if(!F&&inRPG)document.querySelector('.squad').innerHTML=R.team.map(i=>row(i)).join('')}
function camp(){let price=R.fort+1
modal('Markas · Lv. '+price,'<p>Setiap peningkatan menambah 5 HP untuk tiap kucing dan 2 koin per detik sebelum pengali. Koin tetap terkumpul hingga 8 jam saat pergi.</p><small>✦ '+R.stars+' lencana · Menangkan bab atau ujian untuk mendapatkannya.</small>'+btn(R.fort===4?'Markas maksimal':'Bangun · '+price+' lencana','upgradeCamp()','gold',R.stars<price||R.fort>=4)+btn('Latihan regu · XP & koin','start(3,current())')+btn('Arsenal & tambang → Patroli','patrol()'))}
function upgradeCamp(){R.stars-=++R.fort;home();camp()}
function start(kind,id,choice=0){
box.close();preview=-1;let solo=kind===1,team=solo?[id]:[...R.team],stage=kind===2?id+6:id
let cap=solo?Math.max([96,82,80,98,124,101][id],powerOf(id)*3):kind===3?86+stage*26:105+stage*51
F={kind,id,choice,team,stage,cap,hp:cap,life:{},guard:{},turn:0,round:1,energy:kind===0&&choice?5:2,armor:solo?(id===0?1:2):Math.min(4,1+stage),task:0,undo:false,log:solo?cats[id][6]:'Pecahkan perisai dengan serangan biasa. Daya dipakai bersama.',title:solo?'Bayang '+nameOf(id):kind===2?'Penjaga lantai '+(id+1):kind===3?'Drone latihan':chapters[id][2]}
team.forEach(i=>{F.life[i]=maxLife(i)+(kind===0&&!choice?14:0);F.guard[i]=0})
lock=false;flash=pose=0;fightUI()
}
const battleMax=i=>maxLife(i)+(F.kind===0&&!F.choice?14:0),actor=()=>F.team[F.turn],heavy=()=>F.kind===0&&F.id===4?F.round%2===0:F.round%3===2,damage=()=>F.kind===1?10:(F.kind===3?10:17+F.stage*4),
enemyTarget=()=>{if(F.kind===0&&F.id===3)return F.team.filter(k=>F.life[k]>0).sort((a,b)=>F.life[a]-F.life[b])[0]??F.team[0];let j=F.team[(F.round-1)%F.team.length];return F.life[j]>0?j:F.team.find(k=>F.life[k]>0)??j},
skillCost=i=>i===4?0:2
function rule(f){return f.kind!==0?'':['','Badai menyedot 1 daya setelah ronde genap.','Jika masih berperisai, rahib pulih 14 HP per ronde.','Sergapan mengincar anggota dengan HP terendah.','Gelombang datang setiap ronde genap.','Mahkota pulih 20 HP saat berperisai dan mencuri 1 daya per ronde.'][f.id]}
function fightUI(){
let f=F,i=actor(),a=cats[i],strong=heavy(),cost=skillCost(i)
let intent=strong?'Gelombang · '+Math.round(1.35*damage())+' ke semua':'Sergap · '+damage()+' ke '+nameOf(enemyTarget())
$('scene').innerHTML='<div class=banner><div class=row><b>'+f.title+'</b><small>'+f.hp+' / '+f.cap+' HP</small></div>'+bar(f.hp,f.cap)+'<small>◆ '+f.armor+' perisai · '+(f.undo?'Serangan dibatalkan':intent)+'</small>'+(rule(f)?'<small>'+rule(f)+'</small>':'')+'</div><div class="story battle"><div class=row><b>'+a[0]+' · '+f.life[i]+' HP</b><span>✦ '+f.energy+'/6 daya</span></div><p>'+a[5]+'</p><div class=moves>'+btn('Serang<small>+1 daya</small>','act(0)','gold',lock)+btn(a[2]+'<small>'+(i===4?'+3 daya':'−2 daya')+'</small>','act(1)','',lock||f.energy<cost)+btn('Bertahan<small>+2 daya</small>','act(2)','',lock)+'</div></div>'
$('team').innerHTML='<div class=row><h2>Ronde '+f.round+'</h2>'+btn('Mundur','home()','glass',lock)+'</div><div class=squad>'+f.team.map(j=>row(j,true)).join('')+'</div><small class=mint>'+f.log+'</small><small>'+(f.kind===1?cats[i][6]+' · '+(f.task>=(i===4?2:1)?'✓ Terpenuhi':'Belum terpenuhi'):'Perisai mengurangi 40% kerusakan. Bertahan mengurangi 80% serangan berikutnya untuk diri sendiri.')+'</small>'
}
function act(move){
if(lock||!F)return
let f=F,i=actor(),a=cats[i],n=powerOf(i),before=f.armor,def=move===2,special=move===1
if(special&&f.energy<skillCost(i))return
lock=true;pose=.46;fxid=i;flash=.28
let text=a[0]+' · '+(special?a[2]:def?'Bertahan':'Serang')
if(def){f.energy+=2;f.guard[i]+=Math.ceil((heavy()?1.35:1)*damage()*.8);n=0}
else if(!special){f.energy++;f.armor=Math.max(0,f.armor-1)}
else{
f.energy-=skillCost(i)
if(i===0){n*=before?2:3;if(!before)f.task++}
if(i===1){for(let j of f.team)f.guard[j]+=22;if(heavy())f.task++}
if(i===2){if(f.life[i]<maxLife(i))f.task++;for(let j of f.team)if(f.life[j]>0)f.life[j]=Math.max(f.life[j],Math.min(battleMax(j),f.life[j]+26));n=0}
if(i===3){if(before)f.task++;before=0;f.armor=0;n*=1.5}
if(i===4){f.energy+=3;f.task++}
if(i===5){n*=2;f.undo=true;if(heavy())f.task++}
}
f.energy=Math.min(6,f.energy);n=Math.round(n*(before?.6:1));f.hp=Math.max(0,f.hp-n)
f.log=text+(n?' · −'+n+' HP':'');tone(def?340:special?810:530,.28)
if(n){burst(w*.71,h*.42,'−'+n,13);spray(2,1,0,special?gold:aqua,14)}
else burst(w*.3,h*.41,def?'◆':' +26',8)
fightUI()
setTimeout(()=>{
if(F!==f)return
if(!f.hp){finish(true);return}
do{f.turn++}while(f.turn<f.team.length&&f.life[actor()]<=0)
if(f.turn<f.team.length){lock=false;fightUI();return}
let d=Math.round(damage()*(heavy()?1.35:1)),targeted=f.life[enemyTarget()]>0?enemyTarget():f.team.find(j=>f.life[j]>0)
if(!f.undo){for(let j of f.team)if((heavy()||j===targeted)&&f.life[j]>0){
let loss=Math.max(0,d-f.guard[j]);f.life[j]=Math.max(0,f.life[j]-loss);f.guard[j]=0
}
quake=.18;burst(w*.28,h*.41,heavy()?'Gelombang!':'Sergap!',12);tone(130,.28)}
if(!f.undo&&f.kind===0){
if(f.id===5||f.id===1&&f.round%2===0)f.energy=Math.max(0,f.energy-1)
if((f.id===2||f.id===5)&&f.armor)f.hp=Math.min(f.cap,f.hp+(f.id===2?14:20))
}
f.undo=false;f.round++;if(f.round%3===0&&f.kind!==1)f.armor=Math.min(3,1+Math.floor(f.stage/2))
f.turn=f.team.findIndex(j=>f.life[j]>0)
if(f.turn<0){finish(false);return}
lock=false;fightUI()
},460)
}
function finish(ok){
let f=F,trial=f.kind===1,id=f.id,story=f.kind===0,fail=trial&&f.task<(id===4?2:1)
if(!ok||fail){home();modal(ok?'Syarat belum terpenuhi':'Regu mundur','<p>'+(trial?cats[id][6]:'Coba Bertahan saat Gelombang, lalu pulihkan regu dengan Embun. Kamu juga bisa melatih tiap anggota di markas.')+'</p>'+btn('Coba lagi','start('+f.kind+','+id+','+f.choice+')','gold')+btn('Atur regu','home()'));return}
let reward=story?75+id*8:trial?55:f.kind===2?115:42,coins=story?160+id*50:65,old=f.team.map(i=>unit(i).lv),recruit=''
for(let i of f.team)xp(i,reward)
if(story){
R.done++;R.choices.push(f.choice);R.stars++;s.gem+=2
if(id<3){let j=id+3;unit(j).lv=R.done+1;recruit='<div class="row line">'+pic(j)+'<div><b>'+nameOf(j)+' bergabung!</b><br>'+cats[j][1]+' · Lv. '+unit(j).lv+'</div></div>'}
}
if(trial){unit(id).master=true;R.stars++}
if(f.kind===2){R.record++;s.gem+=2}
earn(coins);tone(980,.5);home()
modal(story?'Bab '+(id+1)+' selesai':trial?'Ujian ditaklukkan':'Menang!',(story?'<p>'+chapters[id][10]+'</p>':'')+recruit+'<b class=mint>+'+reward+' XP per anggota · +'+coins+' koin</b><small>'+f.team.map((j,k)=>nameOf(j)+' Lv. '+old[k]+' → '+unit(j).lv).join(' · ')+'</small>'+(trial?'<b>Skin Surya, +3 ATK dan 1 lencana terbuka.</b>':story?'<b>+1 lencana · +2 kristal</b>':'')+btn(story&&id===5?'Baca epilog':'Ke markas','home()','gold')+(recruit?btn('Ganti formasi','roster()'):''))
}
function showStage(dt){
stageClock+=dt;pose=Math.max(0,pose-dt);flash=Math.max(0,flash-dt);quake=Math.max(0,quake-dt)
px=pz=0;cam=0;ca=1;sa=0;side=false;zoom=8;viewY=h*(F?.584:w<480?.549:.598);sw=w*.5+quake*(Math.random()-.5)*42;scale=Math.min(w/(F?8.9:7.5),h/(F?8.1:7.5))
let g=ctx.createLinearGradient(0,h*.39,0,h*.8);g.addColorStop(0,'#ffb95b00');g.addColorStop(.48,'#ffad65');g.addColorStop(1,'#6c2742');ctx.fillStyle=g;ctx.fillRect(0,h*.37,w,h*.63)
for(let j of [-1,1]){
for(let a=0;a<3;a++){let {b}=model(j*(4.5+a*.67),0,-3-a,j*.3),H=2.4+a*.72;b(0,H/2,0,1,H,1,'#632954',4,.65);b(0,H+.42,0,.65,.84,.65,gold,4,0);b(0,H*.81,0,.82,.09,.82,aqua)}
for(let a=0;a<3;a++)model(j*(3+a*.36),0,-.8,clock*.3).b(0,.39,0,.46,.95+a*.27,.52,a%2?'#9141ba':'#ef72ff',5,.1)}
if(!F){
ring(0,0,2.75,'#ffe6a4')
for(let k of [1,2,0]){let j=k===0?0:k===1?-1:1,i=R.team[k];hero(j*1.96,j?-.73:.4,i,-j*.36+sin(clock*.83+k)*.18,j?.94:1.11,0)}
}else{
ex=2.12;ez=-.57;hit=flash;warning=heavy();dead=0;monster()
let i=actor(),v=pose>0?sin(pose/.46*pi):0
for(let j of F.team){if(j===i||F.life[j]<=0)continue;let k=F.team.filter(z=>z!==i).indexOf(j);hero(-3.12+k*1.56,-2.45,j,.94,.64,0)}
ring(-1.45,0,1.04,aqua);hero(-1.45+v*2.13,.09,i,1.43,1,pose*.67)
}
}
