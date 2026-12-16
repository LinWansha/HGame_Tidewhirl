// High-resolution master art composed from the original gameplay jewels.
const fs=require('fs')
const {join}=require('node:path')
const artwork=join(__dirname,'..','Store','Artwork')
const {assets,g,png,r,e,grad,svg,star,path:p,u}=require('./draw.cjs')
const {logo}=require('./ui.cjs')
function jewel(i,x,y,sz,rot) {
 const src=fs.readFileSync(join(__dirname,'gem'+i+'.svg'),'utf8').replace(/<svg.*?>/,'').replace('</svg>','')
  .replace(/id="(.*?)"/g,'id="g'+i+'$1"').replace(/url\(#(.*?)\)/g,'url(#g'+i+'$1)')
 return g(x,y,g(-50,-50,src),sz/100,rot)
}
function vortex(x,y,scale=1) {
 let a=''
 for(let i=0;i<5;i++) a+=g(0,0,p('M-215 0Q-186-187-22-181Q69-177 104-81Q-18-176-215 0',u('spray'))+e(-132,-106,18,9,'#fffeff99')+e(-111,-132,10,6,'#ffffffaa'),1,i*72,.7)
 return g(x,y,a,scale,-11)
}
function icon(){
 let a=grad('azure','#205aff','#09dfff','#1d43c4')+grad('spray','#f1ffff','#00eeff','#00bfff')+r(0,0,512,512,0,u('azure'))+vortex(256,256,1.24)
 a+=jewel(2,363,182,230,12)+jewel(0,152,186,237,-17)+jewel(1,263,299,324,7)+star(95,320,34)+star(417,130,21)+star(293,77,25)+star(150,116,22)+star(345,388,26)
 return svg(512,512,a)
}
function banner(){
 let a=grad('azure','#174cc5','#01b7ec','#003389')+grad('spray','#edfffe','#14c5fe','#0954d1')+r(0,0,1024,500,0,u('azure'))
 for(let i=0;i<21;i++) a+=g(512,265,p('M-13 0L-140-700L-30-700Z','#c9fcff'),1,i*17,.09)
 a+=vortex(505,257,1.6)
 a+=jewel(3,122,132,169,-4)+jewel(4,182,373,163,15)+jewel(2,816,109,178,-8)+jewel(0,896,332,194,13)+jewel(1,675,396,137,11)+jewel(5,387,90,126,-16)
 a+=g(179,140,logo(),2.95,-2)
 for(let i=0;i<16;i++)a+=star((i*169+222)%1000, i%2===0?75+(i*181)%82:364+(i*219)%90,9+i*.75)
 return svg(1024,500,a)
}
module.exports=function(){
 png(icon(),join(assets,'Brand','AppIcon.png'),1024,false)
 png(icon(),join(artwork,'play-icon.png'),512)
 png(banner(),join(artwork,'feature.png'),1024,false)
}
