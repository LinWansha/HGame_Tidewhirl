const {r,e,path:p,g,grad,u,txt,lettering,star,ink,bean,white,coral,sea,svg,png,sprite,out,record}=require('./draw.cjs')
const blue='#112d73', navy='#1b3577',sky='#17ccfb',cream='#fffbe5',ice='#d5ffff';
const shades=grad('aqua','#69faff','#10d7fd','#008ce9','#135cc6')+
 grad('glow','#f3ffff','#b8fbff','#46eaff','#0ebde4')+
 grad('sun','#fffbc0','#ffeb3f','#ffb312','#ff8700')+
 grad('orange','#ffdb41','#f79812','#e54b00')+
 grad('leaf','#e6ff5d','#8deb34','#4ac513','#25a919')+
 grad('violet','#edb8ff','#c257ff','#812df0','#4416c7')+
 grad('pink','#ffac8e','#ff6481','#f02865','#bf125d')+
 grad('dark','#155fb6','#163f91','#152e6a')+
 grad('milk','#fffde4','#fff8cd','#ffe494')+
 grad('snow','#ffffff','#d7faff','#aceafb')
function logo(){
 const word=(t,x,y,c,rot)=>{
 let z=lettering(t,44,700);
 const layers=g(0,3.3,p(z.d,'#092b6c','#092b6c',10))+p(z.d,'#005996','#005996',9)+p(z.d,'#fff','#fff',6)+g(0,1.9,p(z.d,'#147dc1','#0757a6',2.5))+p(z.d,c,'#1558a0',1.5);
 return g(x,y,g(z.x,z.y,layers),1,rot)
 }
 return shades+g(1,-1,word('Tide',54,36,u('sun'),-6)+word('whirl',153,34,u('glow'),3))+
 g(206,14,p('M-2 2Q5-15 14-6Q18 2-2 2M4 8Q18 3 16 10Q16 16 4 8',sky,'#134a92',2.2)+e(10,-5,2.5,1.5,ice))+
 star(12,16,6,'#ffed27',navy,2)+star(211,44,6,'#fffb84',navy,2);
}
function panel(w,h,b,fill='snow',rim='aqua'){
 return shades+r(2,7,w-4,h-8,b,'#06265c65')+r(2,3,w-4,h-9,b,u(rim),'#11377a',3)
 +r(4,3,w-8,h-12,b-1,'none','#fffde5',1.8)+r(8,8,w-16,h-21,b-6,u(fill),'#0b63a4',2)
}
function pill(w,h,c='aqua'){
 return shades+r(2,6,w-4,h-7,h*.42,'#14275977')+r(2,4,w-4,h-8,h*.43,navy,navy,2)
 +r(2,2,w-4,h-9,h*.42,u(c),navy,2)+r(4,3,w-8,h-13,h*.4,'none','#fffff699',2)
 +p('M13 9Q16 6 22 6','none','#ffffffbf',2.8)
}
const icons={
 pause:r(16,14,7,20,3,white,navy,1.6)+r(27,14,7,20,3,white,navy,1.6),
 map:p('M11 15L20 11L30 15L39 11V33L30 37L20 33L11 37Z','#fff7bd',navy,2.2)+p('M20 12L29 16V36L20 32Z','#90df65')+p('M21 13V32M30 15V35','none','#deb45c',1.8)+p('M17 27Q14 18 24 25T33 21','none','#2874a8',2)+e(33,20,4,4,'#ff5667',navy,1.5),
 close:p('M16 15L34 33M16 33L34 15','none',navy,9)+p('M16 15L34 33M16 33L34 15','none',white,5.2),
 right:p('M20 13L31 24L20 35','none',navy,10)+p('M20 13L31 24L20 35','none',white,6),
 left:p('M30 13L19 24L30 35','none',navy,10)+p('M30 13L19 24L30 35','none',white,6),
 hint:p('M19 31C19 25 12 26 12 17C12 1 38 1 38 17C38 25 31 26 31 31L30 35H20Z',u('sun'),'#894209',2.2)+p('M18 16Q19 11 24 11','none',white,3.5)+p('M21 21L25 25L29 21M25 25V32','none','#fffde8',2.5)+r(18,31,14,7,3,'#f7fcff',navy,2)+r(21,38,8,3,1,navy)+star(39,8,6,cream,'#cf6223',1.3),
 restart:p('M20 12C40 5 44 37 25 37Q14 37 12 26','none',navy,10)+p('M20 12C40 5 44 37 25 37Q14 37 12 26','none',white,5.5)+p('M23 5L10 15L25 21Z',white,navy,2),
 mix:p('M38 13C16 9 9 30 23 33C33 35 36 22 27 23C20 24 26 30 26 30C17 29 22 16 32 18C52 21 39 46 20 40C-3 33 10 1 30 7L29 2L43 12L37 19Z',u('glow'),navy,2)+star(12,9,6,'#fffc70',navy,1.7)+star(40,34,5,white,navy,1.5),
 lock:r(13,18,24,20,5,'#4778ad',navy,2.5)+p('M17 18V14A8 8 0 0 1 33 14V18','none',navy,5)+e(25,27,3,4,white)
}
const make=(id,text,size=20,color=navy,w=650,stroke=null,k=0)=>{
 const l=lettering(text,size,w),width=Math.ceil(l.w+6+k),h=Math.ceil(l.h+6+k)
 sprite(id,width,h,(stroke?txt(text,width/2,h/2+.8,size,color,w,stroke,k):'')+txt(text,width/2,h/2,size,color,w))
}
function staticArt(){
 sprite('logo',226,66,logo(),4)
 for(const [id,art] of Object.entries(icons))sprite(id,50,50,shades+art);
 for(const c of ['aqua','leaf','violet','sun','pink','dark']){
 sprite('button'+c,238,58,pill(238,58,c))
 sprite('round'+c,60,62,pill(60,62,c))
 }
 sprite('tag',140,36,pill(140,36,'dark'))
 sprite('bubble',316,39,pill(316,39,'dark'))
 sprite('hud',376,100,panel(376,100,24,'snow','sun')+
 r(14,14,79,67,13,u('dark'),'#fff',1.6)+r(283,14,79,67,13,u('dark'),'#fff',1.6)+
 r(142,4,92,23,11,u('aqua'),navy,1.7))
 sprite('card',350,476,panel(350,476,32))
 sprite('tiny',52,54,panel(52,54,13,'milk','sun'))
 sprite('shade',52,54,panel(52,54,13,'snow','aqua'))
 sprite('streak',62,15,shades+r(1,2,60,11,6,'#072e70')+r(2,2,58,9,4,u('sun')))
 sprite('beam',352,29,r(0,0,352,29,14,'#9dfaff69')+r(0,6,352,17,9,'#9dfaff99')+r(0,11,352,7,3,'#ffffed'))
 sprite('trophy',42,42,shades+p('M11 6H3Q3 20 15 21M31 6H39Q39 20 27 21','none','#e6930c',4)+p('M11 3H31Q31 23 23 24L23 31L31 33L32 38H10L11 33L19 31V24Q11 23 11 3Z',u('sun'),'#bf6006',2)+star(20,12,7,white))
 sprite('charge',12,12,shades+e(6,6,5,5,u('sun'),navy,1.2)+e(5,4,2,1,white))
 sprite('slot',12,12,e(6,6,4.8,4.8,blue,'#d5efff',1))
 // One board texture, including the recessed cells and bright enamel rim.
 let board=panel(372,372,22,'dark','aqua')+r(9,9,354,354,12,'#102d6a')
 for(let row=0;row<8;row++)for(let col=0;col<8;col++)
  board+=r(10+44*col,10+44*row,44,44,5,(row+col)%2?'#205797':'#194884')+r(11+44*col,11+44*row,42,41,5,'#ffffff07')
 sprite('board',372,372,board,3)
 for(let i=1;i<=2;i++)sprite('sand'+i,44,44,shades+r(1,1,42,42,7,u(i===1?'milk':'orange'),'#a66547',2)+r(3,3,38,38,6,'none',white,1)+
   (i===2?r(6,6,32,32,6,'none','#ffefa9',1.6):'')+
   p('M6 9L10 8M31 36L38 34M6 32L9 33','none','#c99056',2)+e(34,7,2,1.3,cream))
 sprite('selected',50,50,r(3,3,44,44,9,'#ffdd3636','#ef8a12',4)+r(3,3,44,44,9,'none','#ffff8b',2.8))
 sprite('spark',26,26,star(13,13,13,'#fffddd'))
 sprite('dot',18,18,e(9,9,8,8,'#fffabd'))
 sprite('shadow',50,22,e(25,11,24,10,'#02144066'))
 sprite('ring',60,60,e(30,30,27,27,'none','#fffdbf',4))
 sprite('stripe',50,50,p('M1 25L12 16V21H38V16L49 25L38 34V29H12V34Z','#fffdd7','#2d4786',1.7)+p('M10 25H40','none','#57eeff',2))
 sprite('bomb',50,50,shades+e(25,25,19,19,'none','#8e3c15',5)+e(25,25,19,19,'none','#ffed74',3)+star(25,25,14,'#fffcda','#c6690d',2)+star(39,10,7,white))
 sprite('tick',34,34,p('M6 16L14 24L29 8','none',navy,9)+p('M6 16L14 24L29 8','none','#74ed4c',5.5))
 sprite('stub',46,46,p('M23 2L30 14L45 18L35 29L36 43L23 37L10 43L11 29L1 18L16 14Z','#80acda','#4a75ba',2))
 sprite('arrow',38,26,p('M3 8H19V2L35 13L19 24V18H3Z',white,navy,3))
 for(let i=0;i<=9;i++) {
   make('n'+i,''+i,24,navy,700)
   make('w'+i,''+i,24,'#ffffff',700)
 }
 for(const [id,label] of Object.entries({moves:'Moves',score:'Score',goal:'Goals',start:'Level',dailyTitle:'Daily run',zenTitle:'Zen mode',best:'Best',hi:'Score',finish:'Complete',hintText:'Hint',mixText:'Whirl',retryText:'Restart',unlock:'Islands',dailySmall:'Daily',zenSmall:'Zen',total:'Stars',gold:'New best!',infinite:'∞'}))
    make(id,label,18,white,650,blue,3.6)
 for(const [id,label] of Object.entries({convert:'Tap Whirl to make a rainbow pearl!',pickTip:'Or select a gem to turn into a pearl',needNormal:'Select a regular gem for a pearl',intro:'Swipe to match 3 of a kind',swap:'Swap with a neighboring gem',more:'Match the gems shown above',sandTip:'Match on sand to clear it',prismTip:'Swap the pearl with any color',stuck:'No matches left! Shuffling...',lockedTip:'Match 4+ or cascade to charge',ready:'Whirl ready! Tap to shuffle',boosted:'Fresh board. Make it count!',rejected:'Make a line of 3 or more',dailyTip:'25 moves to set a new record',zenTip:'Unlimited moves. Enjoy the waves.',guide:'Try this swap!',four:'Make a line of 4 for a sweeper',last:'Last move!',scoreTip:'Reach the target score',earned:'A new island is open!',swapSpecial:'Swap two powers for a bigger burst'}))make(id,label,17,white,550)
 for(const [id,label] of Object.entries({paused:'Paused',victory:'Island clear!',winner:'Level clear!',done:'All 120 cleared!',lost:'Out of moves',endDay:'Daily result',levels:'Island map',how:'How to play',really:'Restart level?',info:'Game info',dailyAsk:'Daily run',zenAsk:'Zen mode',resetWarn:'Leave this game?',power:'Special gems'}))make(id,label,31,navy,700)
 for(const [id,label] of Object.entries({resume:'Resume',daily:'Daily run',zen:'Zen mode',isles:'Island map',on:'Sound on',off:'Sound off',yes:'Restart',stay:'Keep playing',again:'Play again',rules:'How to play',switcher:'Switch mode',go:'Play',next:'Next level',try:'Try again',privacy:'Privacy',support:'Support',information:'Info',okay:'Got it',leave:'Leave game',classic:'Play levels',powerButton:'Special gems'}))
    make(id,label,23,'#ffffff',650,navy,4.6)
 const paragraphs={
   lineA:'Swap neighbors to line up 3 or more.',lineB:'Collect the colors shown in Goals.',lineC:'Match over sand to uncover the sea.',
   lineD:'Make a cascade or a power to charge',lineE:'Whirl. Tap it to shuffle, or select a',lineF:'regular gem first to make a pearl.',
   rule1:'4 in a line clears a row or column.',rule2:'A T or L creates a burst.',rule3:'5 in a line makes a rainbow pearl.',rule4:'Swap it to clear a whole color.',
   rule5:'Combine powers for a bigger splash!',rule6:'Select a gem, then Whirl for a pearl.',
   dailyA:'One board for everyone, every day.',dailyB:'Score as much as you can in 25 moves.',dailyC:'The board changes at midnight UTC.',
   zenA:'No move limit or goals.',zenB:'Set your own pace and chase combos.',
   resetA:'Your current run will end.',resetB:'Your stars and records are safe.',
   offlineA:'Play offline. Your stars, sound setting', offlineB:'and records stay on this device.',offlineC:'No ads, purchases or accounts.',
   scoreSmall:'Score',record:'Best',played:'Moves',chain:'Best cascade',choose:'Choose a level',isle0:'Palm Cove',isle1:'Sunset Key',isle2:'Coral Atoll',isle3:'Pearl Lagoon',isle4:'Orchid Isle',isle5:'Star Harbor',dayBest:'Daily best',demo:'Offline edition',version:'Version 1.0',credit:'Type by the Fredoka Project Authors'
 }
 for(const [id,text] of Object.entries(paragraphs))make(id,text,id.startsWith('isle')?22:17,navy,id.startsWith('isle')?650:550)
 for(const [id,label] of Object.entries({great:'Great!',cool:'Splash!',huge:'Tidal wave!',amazing:'Amazing!',wonder:'Brilliant!'}))make(id,label,34,'#fff779',700,navy,7)
}
module.exports={staticArt,logo,shades,pill,panel}
