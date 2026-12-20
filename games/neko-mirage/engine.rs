// Rust 1.85 or newer. Build using build.sh. No crates or host imports.
#![no_std]
#[panic_handler]
fn panic(_: &core::panic::PanicInfo) -> ! {loop {}}
const N:usize=96;
static mut PIXELS:[u32;N*N]=[0;N*N];
fn channel(x:f32)->u32{x.clamp(0.,255.) as u32}
#[no_mangle]
pub extern "C" fn material(rgb:u32,fur:u32)->*const u32{
    let mut seed=17u32;
    let ptr=core::ptr::addr_of_mut!(PIXELS).cast::<u32>();
    for i in 0..N*N{
        let x=(i%N) as f32/47.5-1.;
        let y=(i/N) as f32/47.5-1.;
        seed=seed.wrapping_mul(1664525).wrapping_add(1013904223);
        let noise=(seed>>23) as f32/512.-0.5;
        let d=1.-x*x-y*y+if fur==1{noise*0.055}else{0.};
        let col=if d<0.{0}else{
            let mut z=0.7;
            for _ in 0..4{z=(z+d/z)*0.5}
            let l=(0.72+0.27*z-0.14*x-0.26*y)+noise*if fur==1{0.13}else{0.027};
            let rim=(1.-z)*(1.-z)*(0.7+0.3*x)*92.;
            let r=channel(((rgb>>16)&255) as f32*l+rim*0.63);
            let g=channel(((rgb>>8)&255) as f32*l+rim*0.85);
            let b=channel((rgb&255) as f32*l+rim+11.*(1.-z));
            r|(g<<8)|(b<<16)|(channel(255.*(d*22.).min(1.))<<24)
        };
        unsafe{ptr.add(i).write(col);}
    }
    ptr
}
#[no_mangle]
pub extern "C" fn contact(x:f32,z:f32,dx:f32,dz:f32,cx:f32,cz:f32,r:f32)->i32{
    let t=(((cx-x)*dx+(cz-z)*dz)/(dx*dx+dz*dz+0.000001)).clamp(0.,1.);
    let u=x+dx*t-cx;let v=z+dz*t-cz;
    (u*u+v*v<=r*r) as i32
}
#[no_mangle]
pub extern "C" fn advance(ptr:*mut f32,count:usize,dt:f32){
    // A packed array of player and enemy projectiles. JS supplies a reserved buffer.
    if count>128 || ptr!=core::ptr::addr_of_mut!(SHOTS).cast::<f32>(){return}
    let shots=unsafe{core::slice::from_raw_parts_mut(ptr,count*6)};
    for a in shots.chunks_exact_mut(6){
        a[0]+=a[2]*dt;a[1]+=a[3]*dt;
        a[4]-=dt;a[5]+=dt;
    }
}
static mut SHOTS:[f32;128*6]=[0.;128*6];
#[no_mangle]
pub extern "C" fn shots()->*mut f32{core::ptr::addr_of_mut!(SHOTS).cast::<f32>()}
