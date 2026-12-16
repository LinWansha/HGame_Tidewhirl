// Small vector drawing library shared by the in-game UI and store artwork.
const ot=require('opentype.js'), fs=require('fs'), {Resvg}=require('@resvg/resvg-js');
const {PNG}=require('pngjs');
const {join,dirname}=require('node:path');
const assets=join(__dirname,'..','Client','Tidewhirl','Assets');
const out=join(assets,'Resources','Art'), record={};
const ink='#66382c', bean='#532f32', white='#fffceb', coral='#ff6151', sea='#049a9a';
const fonts={};
for (const w of [550,650,700]) fonts[w]=ot.loadSync(join(__dirname,'Fonts','static'+w+'.ttf'));
function paint(fill,s,n=1){return 'fill="'+fill+'"'+(s?' stroke="'+s+'" stroke-width="'+n+'"':'')}
function path(d,...a){return '<path d="'+d+'" '+paint(...a)+'/>'}
function r(x,y,w,h,b,...a){return '<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+b+'" '+paint(...a)+'/>'}
function e(x,y,w,h,...a){return '<ellipse cx="'+x+'" cy="'+y+'" rx="'+w+'" ry="'+h+'" '+paint(...a)+'/>'}
function g(x,y,art,s=1,deg=0,o=1){return '<g transform="translate('+x+' '+y+') rotate('+deg+') scale('+s+')" opacity="'+o+'">'+art+'</g>'}
function grad(name,...stops){return '<linearGradient id="'+name+'" x1="0" y1="0" x2="0" y2="1">'+stops.map((c,i)=>'<stop offset="'+(i/(stops.length-1))+'" stop-color="'+c+'"/>').join('')+'</linearGradient>'}
const u=n=>'url(#'+n+')'
function lettering(t,sz,w=650){let p=fonts[w].getPath(t,0,0,sz),b=p.getBoundingBox();return {w:b.x2-b.x1,h:b.y2-b.y1,x:-.5*(b.x2+b.x1),y:-.5*(b.y2+b.y1),d:p.toPathData(2)}}
function txt(t,x,y,sz,color=ink,w=650,s,k){let z=lettering(t,sz,w); return g(x+z.x,y+z.y,path(z.d,color,s,k))}
function star(x,y,z,c=white,s,n){return g(x,y,path('M0-10Q.8-10 2-4L3-3Q4-2 9-1Q11 0 9 1L4 2Q2 3 1 9Q0 11-1 9L-2 4Q-3 2-9 1Q-11 0-9-1L-4-2Q-2-3-1-9Z',c,s,n),z/10)}
function svg(w,h,art){return '<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" viewBox="0 0 '+w+' '+h+'" stroke-linecap="round" stroke-linejoin="round">'+art+'</svg>'}
function png(src,filename,width,alpha=true){
 const render=new Resvg(src,{fitTo:{mode:'width',value:Math.round(width)}}).render().asPng();
 fs.mkdirSync(dirname(filename),{recursive:true});
 fs.writeFileSync(filename,alpha?render:PNG.sync.write(PNG.sync.read(render),{colorType:2}));
}
function sprite(id,w,h,a,scale=3){record[id]=[w,h];png(svg(w,h,a),join(out,id+'.png'),w*scale)}
module.exports={r,e,path,g,grad,u,txt,lettering,star,ink,bean,white,coral,sea,svg,png,sprite,assets,out,record}
