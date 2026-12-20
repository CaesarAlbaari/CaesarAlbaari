const fabrics=[
['Kurir Gurun','#203252','#d23448','#ffcf72',0],
['Pasang Giok','#124956','#17c9b2','#ffd980',95],
['Bara Istana','#641536','#fb4848','#ffbf53',160],
['Patroli Malam','#191834','#7256f9','#48ebff',225],
['Raja Fajar','#ecddbc','#4473ae','#cd8235',300]]
function clothes(i){return fabrics[unit(i).wear||0]}
function menuOpen(){return !$('hub').hidden}
function openMenu(){
if(F)return
box.close();resetMotion();$('hub').hidden=false
$('tagline').textContent='ZAMAN '+(age()+1)+'  /  '+ages[age()][0].toUpperCase()+'  •  BAB '+pad(chapter()+1)
$('playTitle').textContent=R.read==null||R.read<0?'Mulai cerita':'Lanjutkan'
$('musicBtn').textContent=s.audio?'♫ MUSIK ON':'♫ MUSIK OFF'
}
function backWorld(){box.close();$('hub').hidden=true;startScore();if(R.read!==R.done&&R.done<10)prologue()}
function choose(f){$('hub').hidden=true;startScore();f()}
function settings(){
modal('Panduan kontrol','<p>Gerakkan joystick atau WASD. Di luar pertarungan, ketuk tanah untuk berjalan dan geser kamera. Tekan Aksi atau E di dekat objek.</p><div class=line>Tahan Panah (J) untuk menyerang. Jurus (K) berbeda untuk tiap kucing. Tekan Nova (L) saat energi penuh. Elak dengan Spasi dan tukar anggota dengan 1–3.</div>'+btn('Grafis · '+(R.eco?'Hemat':'Halus')+' · '+fps+' FPS','R.eco=!R.eco;save();settings()')+btn('Layar penuh','fullscreen()')+btn('Kembali','openMenu()'))}
function shop(i=R.team[0],k=unit(i).wear||0){
let item=fabrics[k],has=R.wardrobe.includes(k)
modal('Atelier','<div class=row>'+pic(i)+'<div class=space><b>'+nameOf(i)+'</b><small style="display:block">'+Math.floor(s.cash)+' koin</small></div>'+btn('Ganti kucing','shop('+R.have[(R.have.indexOf(i)+1)%R.have.length]+')')+'</div><small>Satu pembelian berlaku untuk semua kucing.</small><div class=outfits>'+fabrics.map((a,j)=>btn('<i style="--cloth:'+a[1]+';--sash:'+a[2]+';--trim:'+a[3]+'"></i><b>'+a[0]+'</b><small>'+(R.wardrobe.includes(j)?((unit(i).wear||0)===j?'Dipakai':'Dimiliki'):a[4]+' koin')+'</small>','shop('+i+','+j+')',j===k?'mark':'')).join('')+'</div>'+btn(has?'Pakai · '+item[0]:'Beli dan pakai · '+item[4],'equip('+i+','+k+')','gold',!has&&s.cash<item[4])+btn('Lihat pakaian terpasang','catView('+i+')')+btn('Kembali ke menu','openMenu()'))
}
function equip(i,k){
if(!R.wardrobe.includes(k)){if(s.cash<fabrics[k][4])return;s.cash-=fabrics[k][4];R.wardrobe.push(k)}
unit(i).wear=k;save();tone(730);shop(i,k)}
function summon(result=''){
let left=5-R.pity
modal('Panggilan bintang','<div class=row><b>✦ '+R.tickets+' tiket</b><small>Regu '+R.have.length+'/6</small></div>'+(result||'<div class=gallery>'+cats.map((a,i)=>pic(i)).join('')+'</div>')+'<div class=line>Setiap tiket memberi satu kucing acak dengan peluang sama (1/6). '+(owned()<6?'Kucing baru dijamin dalam '+left+' panggilan.':'Semua kucing sudah terkumpul.')+' Duplikat memberi +7,5% serangan permanen untuk kucing tersebut.</div><small>Menangkan pertempuran untuk tiket. Semua anggota juga bisa direkrut lewat cerita.</small>'+btn('Panggil · 1 tiket','pull()','gold',R.tickets<1)+btn('Atur formasi','roster()')+btn('Ke menu','openMenu()'))
}
function pull(){
if(R.tickets<1)return
let a=cats.map((_,i)=>i),remaining=a.filter(i=>!R.have.includes(i))
if(R.pity>=4&&remaining.length)a=remaining
let n=a[Math.floor(Math.random()*a.length)],fresh=!R.have.includes(n)
R.tickets--
if(fresh){R.have.push(n);R.pity=0;unit(n).lv=Math.max(1,1+R.done)}
else{unit(n).rank=(unit(n).rank||0)+1;R.pity=Math.min(4,R.pity+1)}
save();[390,523,659,784].forEach((v,i)=>setTimeout(()=>tone(v,.33),i*100))
summon('<div class=reveal>'+pic(n,true)+'<h2>'+nameOf(n)+'</h2><b>'+cats[n][1]+' · '+(fresh?'Baru!':'Resonansi '+unit(n).rank)+'</b></div>')}
function timeline(){modal('Lima zaman',ages.map((a,i)=>'<div class=line><label>'+a[1]+'</label><h2>'+a[0]+'</h2>'+(i<=age()?a[2]:'Terbuka setelah bab '+i*2)+'</div>').join('')+btn('Jurnal bab','atlas()')+btn('Ke menu','openMenu()'))}
bind($('fire'),()=>{shooting=true;fire()},()=>{},()=>shooting=false)
