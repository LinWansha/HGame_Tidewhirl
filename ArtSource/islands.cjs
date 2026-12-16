// The map vignettes share a waterline. Each miniature is drawn back to front.
const {r,e,path:p,g,grad,u,star,sprite}=require('./draw.cjs')
const cream='#fffce7',foam='#f2ffff',pine='#026572'
function halo(id,color,solid){
 return '<radialGradient id="'+id+'"><stop offset="0" stop-color="'+solid+'"/><stop offset=".65" stop-color="'+color+'"/><stop offset="1" stop-opacity="0" stop-color="'+color+'"/></radialGradient>'
}
const paints='<defs>'+halo('spray','#13cee7','#008bc9')+halo('gleam','#ffed84','#fffde7')+
 grad('water','#a3fff5','#43efe2','#10cbe5','#1184d3')+
 grad('drop','#86f4ff','#2195d5','#205bb3')+
 grad('sand','#fffbd4','#ffdf83','#ffa240')+
 grad('earth','#ffc137','#ed843a','#b7554a')+
 grad('moss','#d4ff59','#80df30','#00a85c')+
 grad('palm','#bcf93b','#47d52f','#0faa47','#047772')+
 grad('shade','#51f6bc','#00bda1','#146bab')+
 grad('stone','#b4c8e5','#6587b5','#385484')+
 grad('sun','#fff894','#ffc534','#ff6a3b','#ff4380')+
 grad('hills','#bc7dff','#5c47cb','#3264b2')+
 grad('blush','#ffae81','#ff5674','#e71a66')+
 grad('petal','#ffc2fa','#f754d6','#b313c1')+
 grad('shell','#ffe4fc','#e091ff','#a545e2','#6034ba')+
 grad('pearl','#fff','#fff4ff','#e3aeff','#82e8ff')+
 grad('gold','#ffffa9','#ffda2a','#ff8d0d')+'</defs>'
function sea(){
 let a=g(140,51,e(0,0,139,23,u('spray')),1,0,.42)
 a+=e(140,51,110,15,u('water'))+e(140,53,96,13,'#117dc855')
 a+=p('M22 49Q61 42 88 44M173 43Q235 40 257 50M53 59Q104 72 176 66M221 62Q250 60 262 54','none','#ffffff',1.5)
 a+=p('M71 49C47 52 57 58 77 59Q125 69 185 61T213 47L184 48Z','#076bba75')
 for(let i=0;i<30;i++){
  const x=(33*i+7*i*i)%238+19, y=48+(i*67)%20-(Math.abs(x-140)*.05)
  a+=r(x,y,4+i%11,1.1+(i%2)*.32,1,i%4?'#f1ffffc4':'#058ad4aa')
 }
 return a+star(38,48,4.5,foam)+star(233,58,3,foam)+star(211,64,2,foam)
}
function shore(d,x=0,y=0,k=1){
 return g(x,y,g(0,4.2,p(d,'#098ecd','#dbfffe',4))+g(0,2.4,p(d,u('earth'),'#c8623a',1.3))+
   p(d,u('sand'),'#ffdc67',1.2)+g(0,-.8,p(d,'none','#fff7d2',1.3)),k)
}
function island(x=140,y=50,k=1){
 const beach=shore('M-79 1Q-78-4-61-5Q-50-12-34-10Q-14-16 1-12Q19-14 26-10Q53-12 60-7Q81-5 79 1C70 8 46 5 35 7Q18 12 4 8C-24 17-29 6-52 7Q-75 7-79 1Z',x,y,k)
 let flecks=''
 for(const [sx,sy] of [[-59,1],[-55,2],[-13,3],[-16,5],[4,1],[42,-1],[47,-3],[62,1]]){
  flecks+=e(sx,sy,1.5,.78,'#de751e9a')+e(sx+.6,sy-.6,1.65,.58,'#fff4c8')
 }
 return beach+g(x,y,flecks,k)
}
function glints(){
 return star(60,34,4,'#fff98a','#ec9004',.8)+star(218,26,5,'#ffef6e','#e99e07',.8)+star(225,20,2.4,'#ffb533')
}
function birds(x,y){
 const vee=p('M-6-1Q-1-1 0 2Q1-2 6-3','none','#2764a7',1.65)
 return g(x,y,vee,1,7)+g(x+14,y-5,vee,.66,0)
}
function rock(x,y,k,rot=0){
 return g(x,y,p('M-9 0L-6-7L0-10L6-8L10-1Q9 4-9 0',u('stone'),'#3d5285',1.2)+
  p('M-7-4L-5-7L-1-9L5-8L1-6Z','#e8f3ff')+p('M1-6L5-7L9-1L4 1Z','#4c5a90'),k,rot)
}
function leaves(x,y,k,rot=0,col='moss'){
 let a=''
 for(const [angle,s] of [[-68,.92],[71,.81],[37,.96],[-29,1],[4,.75]]){
  a+=g(0,0,p('M0 1Q-9-8-2-22Q8-17 0 1Z',u(col),pine,1.2)+p('M0 0L-2-15L-1-1Z','#137958'),s,angle)
 }
 return g(x,y,a,k,rot)
}
function shrub(x,y,k){
 return g(x,y,p('M-19 0C-23-6-17-10-11-9C-13-19 3-21 5-12Q16-16 16-6Q23-5 20 0Q1 4-19 0Z',u('moss'),pine,1.4)+
  p('M-9-12Q-7-17-2-15M7-10Q11-12 13-8','none','#edff97',2.4)+e(0,-8,1.6,1.2,'#edff97'),k)
}
function palm(x,y,k,angle=0){
 const trunk=p('M-4 1Q-2-17-11-34L-8-36Q4-19 4 0Z','#b86130','#793833',1.8)+
   p('M-3-2Q0-16-8-32Q2-18 1 0Z','#ffd870')+
   p('M-3-6L3-7M-3-13L2-14M-5-21L-1-22M-7-27L-5-28','none','#834133',1.6)
 const frond=p('M-1 2Q-1-10 9-14Q19-16 24-8Q16-9 15-6L14-10L12-5L8-3L9-7L4-1Z',u('palm'),'#056c5c',1.25)+
  p('M3-6Q10-18 20-11Q11-13 3-6','#deff71')
 let crown=''
 for(const [face,angle,scale] of [[-1,-28,.75],[1,-21,.77],[-1,12,.98],[1,21,1],[-1,64,.82],[1,66,.75]])
  crown+='<g transform="scale('+face+' 1)">'+g(0,0,frond,scale,angle)+'</g>'
 crown+=e(-4,2,3.5,3.5,'#c07022','#78412b',1.4)+e(2,3,3.4,3.9,'#e99a39','#78412b',1.4)+e(1,1,1.6,1.2,'#ffdd72')
 return g(x,y,e(4,1,10,2,'#ad552548')+g(0,0,trunk+g(-9,-34,crown),k,angle))
}
function shellStar(x,y,k,col='blush',rot=0){
 return g(x,y,p('M-2-4Q0-15 2-5L3-3L9-3Q13-3 5 3L6 8Q6 11 0 6Q-9 12-5 3Q-14-4-7-3L-3-3Z',u(col),'#b23d48',1.7)+
  p('M-6-1L-1-1L0-6L1-1L6 0L0 1Z','#fff6bd'),k,rot)
}
function palmCove(){
 const umbrella=g(158,51,p('M0 0L0-24','none','#914e3e',3.1)+p('M-.4-1L-.4-22','none','#fbe6b0',1.2)+
  p('M-17-15Q-14-26 0-26Q13-26 17-15Q14-12 10-15Q5-12 0-15Q-6-12-10-15Q-15-12-17-15Z',u('blush'),'#b03953',1.1)+
  p('M-11-15Q-8-24 0-26Q-4-22-4-14Q-7-13-11-15M4-14Q4-24 0-26Q9-23 10-15Q8-13 4-14',cream)+e(0,-26,1.9,1.9,'#ffe14d','#b03953',1),1,13)
 const ball=e(176,54,6,1.3,'#b554355c')+e(176,49,5.4,5.4,'#ff5575','#a74358',1)+
  p('M171 48Q173 46 175 46Q179 45 181 49Q178 49 176 53L174 54Q175 49 171 48',foam)+p('M173 47Q177 48 176 54Q180 48 181 49Q178 45 173 47','#12c2ff')
 return e(149,26,46,27,u('gleam'))+e(149,25,15,15,u('sun'),'#ffb22e',1.2)+birds(196,18)+sea()+island()+
   rock(129,43,1.37)+shrub(140,44,.61)+shrub(87,46,.61)+palm(122,43,.72,38)+palm(106,49,.91,-9)+
   leaves(109,51,.75,-5)+leaves(123,48,.57,8,'shade')+rock(84,53,.72)+shrub(195,46,.52)+
   shellStar(96,55,.48,'blush',24)+umbrella+ball+glints()
}
function sunsetKey(){
 const hill=p('M77 43L105 22Q111 19 115 25L128 39L142 33Q148 28 151 33L175 41L194 31L207 44Z',u('hills'),'#70349d',1.6)+
  p('M107 22Q111 19 115 25L128 38L113 33L113 30L106 32L114 27Z','#ff9264')+
  p('M86 41Q99 34 115 39T150 40L172 44H84Z','#6341a4')
 let sun=e(150,31,58,31,u('gleam'))+e(150,29,25,25,u('sun'),'#ffb846',1.3)
 for(const [x,y,w] of [[126,19,14],[154,25,23],[116,30,31],[136,35,43],[129,38,46]])
   sun+=r(x,y,w,1.6,.8,'#ffefd3')
 return sun+birds(91,16)+hill+sea()+p('M113 41Q150 38 183 42L160 46L144 46L129 45Z','#ff9a61')+
   r(128,43,40,1.6,.8,'#ffed9d')+r(137,47,25,1.7,.8,'#ff8b61')+
   r(132,50,25,2,1,'#ffc557')+r(145,54,17,1.6,1,'#ffdd79')+r(137,60,11,1.5,.7,'#fff5bf')+
   island(99,50,.54)+island(190,50,.44)+shrub(102,46,.65)+shrub(117,47,.56)+
   rock(70,49,.67)+leaves(91,51,.61,29,'shade')+palm(193,49,.77,-15)+rock(175,53,.62)+leaves(192,53,.63)+
   palm(208,50,.49,43)+shellStar(109,52,.46,'gold')+glints()
}
function coral(x,y,k,rot=0,col='#ff6161',edge='#af285d'){
 const d='M1 1Q-2-8 1-17L0-27M-1-8Q-13-11-13-23M-9-13L-18-15M1-19L9-25L9-32M0-13Q14-9 14-17M-3-9L-7-24'
 return g(x,y,p(d,'none',edge,6)+p(d,'none',col,3.7)+p('M-14-20Q-12-11-3-10M0-15L0-24M-1-18L8-25','none','#ffe4bfac',.95)+p('M-14-23L-13-19M8-32V-28M13-17L12-15M-7-24V-22','none','#ffefd0',1.8),k,rot)
}
function coralAtoll(){
 return birds(118,15)+sea()+
   shore('M120 60C70 61 46 40 94 33C110 23 219 28 216 43C230 52 207 60 176 58Q158 57 167 51C221 38 109 32 105 43Q101 47 122 51Q145 55 120 60Z')+
   shrub(136,34,.53)+shrub(155,34,.46)+palm(157,34,.5,27)+
   coral(97,43,.93,11)+leaves(93,47,.62,-5,'shade')+coral(80,51,.58,-18,'#ffa930','#d76516')+
   rock(100,54,.76)+rock(87,54,.53)+shellStar(116,54,.6,'blush',18)+
   coral(187,41,.66,-15,'#e568ff','#7235a9')+coral(199,50,1.06,7)+
   leaves(184,50,.73,20,'shade')+rock(203,54,.68)+shellStar(178,54,.58,'gold',-19)+glints()
}
function pearl(x,y,k){
 return g(x,y,e(0,0,13,13,u('pearl'),'#6843be',1.6)+e(0,-1,11.7,11.7,'none','#ffffffba',1)+
  e(-4,-5,4,3,'#fff')+e(-7,0,1.2,1.3,foam)+p('M-1 8Q6 9 9 2Q8 9-1 8','#fff'),k)
}
function pearlLagoon(){
 const fan=p('M122 49C93 36 108 24 114 24C111 11 126 11 129 15Q139-1 151 15C161 8 171 16 167 24C185 28 166 46 155 49Z',u('shell'),'#6238b3',2)+
   p('M111 25Q116 40 136 43L119 25Q111 24 117 18Q126 12 131 21L140 40L134 17Q139 8 146 17L143 41L154 19Q161 15 165 22L152 41L167 26Q175 29 166 38L157 48H126Z','#7941ce')+
   p('M114 25Q119 21 127 32M128 16Q140 8 150 16M152 15Q167 11 165 23','none','#fff6ff',2.2)
 const lip=p('M109 45Q131 37 170 45Q155 61 139 56Q117 60 109 45Z',u('shell'),'#573ab1',2)+
   e(140,45,30,5,'#ffcafe','#803dd6',1.4)+e(140,45,22,3,'#6930b1')+
   p('M116 50Q139 58 163 50','none','#f4b7ff',1.8)
 return sea()+island()+palm(95,45,.55,-12)+palm(184,45,.62,43)+
  coral(184,48,.54,16,'#24dfce','#08669d')+leaves(97,51,.87,0,'shade')+rock(80,52,.64)+
  e(140,32,40,30,u('gleam'))+fan+lip+pearl(140,32,1.09)+star(131,24,8.5,foam)+
  star(159,8,4,'#fff484','#ec9004',.8)+pearl(171,51,.35)+pearl(181,53,.22)+pearl(110,52,.28)+
  shellStar(94,54,.5,'blush',-13)+glints()
}
function orchid(x,y,k,rot=0,c='petal'){
 let s=''
 for(const a of [0,72,144,216,288])
  s+=g(0,0,p('M0 1C-10-4-10-14-2-14Q6-16 6-9Q6-4 0 1Z',u(c),'#9c277d',1.2)+
    p('M-5-10Q-3-14 1-12','none','#ffe3ff',2)+p('M0-1L-1-8L2 0Z','#fff4bd'),1,a)
 return g(x,y,s+e(0,0,4,4,u('gold'),'#cc4069',1.2)+e(-1,-1,1.3,1.3,foam),k,rot)
}
function orchidIsle(){
 const bluff=p('M93 45L104 26L113 21L115 12L147 15L152 26L171 27L177 45Z',u('hills'),'#393a98',1.7)+
  p('M107 42L115 13L126 16L112 38ZM153 44L160 26L164 29L163 39Z','#b9a9ee')+
  p('M126 19C132 26 121 43 116 48L153 48Q145 39 144 17Z',u('water'),'#157acc',1.4)+
  p('M129 18Q131 32 124 43M136 18L135 32M142 18L145 44','none','#ebffff',2.4)+
  shrub(126,17,.81)+shrub(145,19,.64)+shrub(162,28,.63)
 const pool=e(135,49,43,7,u('water'),'#fff',1.5)+e(132,49,21,3,'#a7fff6')+
  p('M117 49Q111 44 120 44Q125 36 129 44Q138 40 140 45Q151 38 154 49Z','#eefffa')
 return birds(178,11)+sea()+island()+bluff+pool+leaves(170,48,1.26,-8,'shade')+
  leaves(100,48,1.16)+leaves(189,51,.95)+rock(109,48,.79)+
  orchid(95,36,.98,-21)+orchid(83,48,.56,10,'blush')+orchid(112,22,.51,2)+
  orchid(176,31,1.06,12)+orchid(191,44,.73,-4,'blush')+orchid(162,46,.62,2)+
  r(126,52,18,1.5,.7,foam)+glints()
}
function starHarbor(){
 let pier=p('M109 52L157 54M113 52V58M126 52V60M138 53V61M152 54V59','none','#844533',3.3)
 for(let x=108;x<158;x+=6)pier+=r(x,49+.053*(x-108),6.3,5,1,'#ffca69','#a55b25',1)
 const tower=g(114,46,p('M-10 0L-6-29H6L10 0Z',u('pearl'),'#302f88',1.7)+
   p('M-9-5L-8-13L7-18L8-10ZM-7-21L-5-28L5-31L6-25Z',u('blush'))+
   r(-6,-35,12,8,1,u('gold'),'#3d3380',1.6)+r(-9,-29,18,3,1,'#ec3e5d','#4c3e99',1.5)+
   p('M-10-35L-1-43L10-35Z',u('blush'),'#522d80',1.5)+r(-3,-8,6,9,3,'#30316e'))
 const boat=g(178,54,p('M-18-7H17L11 0H-12Z',u('blush'),'#802768',1.4)+
  p('M-3-7V-34','none','#203670',2)+p('M-5-29Q-15-23-18-10H-5Z',u('gold'),'#ba6911',1.1)+
  p('M-1-32Q13-22 14-11L-1-9Z',foam,'#3265ac',1.2)+p('M-1-23L7-22L12-17L-1-16Z','#0593df')+
  p('M-3-34L8-32L-3-28Z','#ef4576'))
 return e(151,29,62,28,u('gleam'))+birds(195,11)+sea()+island(98,49,.55)+
  island(211,46,.29)+shrub(212,45,.48)+rock(99,45,.9)+shrub(91,44,.74)+palm(89,44,.48,-13)+
  tower+leaves(103,50,.62)+rock(82,50,.6)+pier+boat+
  g(143,22,p('M-4-5L-1-12Q0-14 2-11L5-5L12-4Q14-4 12-1L7 4L8 10Q8 13 6 12L0 9L-7 12Q-9 12-8 10L-7 4L-12-1Q-14-4-12-4Z',u('gold'),'#d36614',1.5)+
    p('M-10-2L-3-3L0-10L2-2L5-2L-1 0Z',cream)+p('M-6 9L0 4L6 9L0 7Z','#f58217'),1,-9)+star(157,11,4.8,cream,'#e89c1a',1)+
  shellStar(207,47,.49,'gold',-13)+glints()
}
module.exports=function(){
 const islands=[palmCove,sunsetKey,coralAtoll,pearlLagoon,orchidIsle,starHarbor]
 islands.forEach((paint,i)=>{
  sprite('island'+i,280,74,paints+paint())
 })
}
