// Run with Node and sharp. The complete PNG set is checked in for Unity.
const sharp = require("sharp");
const path = require("node:path");
const out = path.resolve(__dirname, "../../Assets/SideScroll/Porch/Art");
const jobs = [];
let seed = 36963;
const rand = () => ((seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0) / 4294967296);
const repeat = (n, fn) => Array.from({length:n}, (_,i)=>fn(i)).join("");
function grad(name, colors, rotation=90) {
  return `<linearGradient id="${name}" gradientTransform="rotate(${rotation} 0.5 0.5)">${
    colors.split(" ").map((c,i,cs)=>`<stop offset="${i/(cs.length-1)}" stop-color="#${c}"/>`).join("")}</linearGradient>`;
}
const defs = grad("brass","ffeb9d d09950 764425 ffb751 fff2c6",33)
  +grad("metal","986436 f5c56e 8a512d 62301c",90)
  +grad("coal","81847e 404959 172933 0e1e2b",34)
  +grad("silk","263c49 536070 222f3d 121b25",64)
  +grad("sand","efc9a4 af966d 505b58 313c41")
  +grad("cap","fff9af b4bd56 6c803d 4d5732")
  +`<radialGradient id="light"><stop stop-color="#fffce2"/><stop offset=".17" stop-color="#ffde7a" stop-opacity=".93"/><stop offset=".5" stop-color="#f9ab29" stop-opacity=".42"/><stop offset="1" stop-color="#ffb321" stop-opacity="0"/></radialGradient>
  <radialGradient id="dark"><stop stop-color="#18202c" stop-opacity=".62"/><stop offset=".68" stop-color="#152428" stop-opacity=".36"/><stop offset="1" stop-color="#1e2828" stop-opacity="0"/></radialGradient>`;
function make(name,w,h,body,scale=2){
  if (process.argv.length > 2 && !process.argv.slice(2).includes(name)) return;
  const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="${w*scale}" height="${h*scale}" viewBox="0 0 ${w} ${h}"><defs>${defs}</defs><g stroke-linecap="round" stroke-linejoin="round">${body}</g></svg>`;
  jobs.push(sharp(Buffer.from(svg)).png().toFile(path.join(out,name+".png")));
}
make("Hood",100,100,`
<path d="M59 2 C59 19 4 35 8 66 Q14 84 62 98 C68 87 96 91 92 61 C91 43 74 33 59 2Z" fill="url(#coal)" stroke="#16232b" stroke-width="2.8"/>
<path d="M61 6 C60 31 24 43 26 70 L13 62 Q13 45 43 27Z" fill="#a69c90" opacity=".32"/>
<path d="M59 16 Q72 36 60 42 C30 60 44 82 62 96 Q71 88 84 83 C98 68 87 48 76 37Z" fill="#11141c" stroke="#cab17d" stroke-width="1.6"/>
<path d="M57 5 Q35 31 22 39 M11 58 L9 68 Q11 75 17 79" stroke="#ffdfa2" fill="none" stroke-width="2.6"/>
<path d="M27 82 L57 93 L44 94 L19 85Z" fill="#293540"/>
<ellipse cx="59" cy="68" rx="11" ry="15" fill="url(#light)" opacity=".5"/>
<ellipse cx="81" cy="66" rx="9" ry="14" fill="url(#light)" opacity=".48"/>
<g fill="#fff9cf"><ellipse cx="59" cy="68" rx="4.1" ry="7.6"/><ellipse cx="81" cy="66" rx="3.1" ry="6.6"/></g>`,3);
make("Cloak",140,112,`
<path d="M65 13 L104 9 Q124 36 132 90 L116 82 L111 99 L98 94 L75 109 L77 98 L50 105 L56 94 L26 101 L39 77 L12 82 Q47 60 65 13Z" fill="url(#silk)" stroke="#132230" stroke-width="3"/>
<path d="M95 20 Q89 70 49 90 L63 74 L12 79 Q34 57 46 47 Q60 26 68 17Z" fill="url(#coal)" stroke="#253040" stroke-width="1.8"/>
<path d="M98 21 Q83 65 46 69 Q20 73 8 84 Q14 67 36 58 Q67 44 68 19Z" fill="url(#silk)"/>
<path d="M82 20 C65 61 23 52 9 80 M94 29 Q73 85 44 88 L26 101 M108 22 Q108 53 132 89" fill="none" stroke="#ecc27e" stroke-width="2.4"/>
<path d="M116 70 L102 49 L109 93 L97 90 L98 65 L78 94 L83 69 L95 38 L100 27Z" fill="#15232e"/>
<path d="M51 10 Q69 21 99 12 L118 14 L105 22 Q70 27 45 39 L63 22 L48 25Z" fill="#172733" stroke="#15242c" stroke-width="1.9"/>
<path d="M58 15 L93 18 L69 20 L48 28Z" fill="#71808a"/>
<g stroke="#f2b463" stroke-width="1.6"><path d="M53 80 L56 85 M62 74 L65 78 M70 65 L76 68 M78 57 L81 59"/></g>
<g transform="translate(101 36)"><path d="M0 -28 L6 -15 L0 26 L-5 -15Z" fill="url(#brass)"/>
<ellipse rx="10" ry="13" fill="#3b271e" stroke="#f1c573" stroke-width="2.4"/>
<path d="M-6 -7 Q-4 -1 0 0 Q-5 3 -6 7 H6 Q5 3 0 0 Q6 -3 6 -7Z" fill="#fff7b5"/></g>`,3);
make("Bootlet",32,64,`<path d="M3 0 H26 Q18 36 18 51 Q19 56 25 58 Q30 59 29 63 Q19 65 7 63 L8 54 Q9 43 3 0Z" fill="url(#coal)"/><path d="M4 3 L9 52 L8 63 H24 Q12 60 12 52 L15 4Z" fill="#151b20"/>`,3);
make("Ring",140,140,`
<g fill="none"><path d="M30 121 A65 65 0 1 1 115 23" stroke="#865027" stroke-width="5"/>
<path d="M30 121 A65 65 0 1 1 115 23" stroke="url(#brass)" stroke-width="3.5"/>
${repeat(9,i=>`<path transform="rotate(${i*22.5-135} 70 70)" d="M70 5 v${i%2===0?12:7}" stroke="#a5682a" stroke-width="3"/>`)}</g>
<path d="M17 101 L11 124 L24 111 M5 74 L0 85 L4 63 M107 20 L129 26 L112 14" fill="#e3ac51"/>
<path d="M26 43 L77 73" stroke="#b27029" stroke-width="3.8"/><circle cx="70" cy="70" r="5" fill="#f3c35d" stroke="#804e2c" stroke-width="2"/>`);
make("Glow",120,120,'<circle cx="60" cy="60" r="60" fill="url(#light)"/>');
make("Shade",120,32,'<ellipse cx="60" cy="16" rx="60" ry="16" fill="url(#dark)"/>');
make("Spark",40,60,'<path d="M20 0 Q21 27 40 30 Q21 32 20 60 Q18 33 0 30 Q17 26 20 0Z" fill="#ffedab"/>');

make("Chain",28,160,repeat(4,i=>`
<rect x="7" y="${i*40+3}" width="14" height="34" rx="7" fill="none" stroke="#563e2d" stroke-width="5"/>
<path d="M8 ${i*40+25} v-14 q0-7 7-7" stroke="#edc178" fill="none" stroke-width="1.9"/>
<path d="M14 ${i*40-9} v18 M14 ${i*40+31} v18" stroke="#70502d" stroke-width="6"/>
<path d="M13 ${i*40-9} v18 M13 ${i*40+31} v18" stroke="#ce9147" stroke-width="2"/>`));
make("Dish",540,150,`
<path d="M250 101 L270 149 L290 101" fill="url(#metal)" stroke="#6d4c2f" stroke-width="3"/>
<path d="M7 13 Q56 110 270 111 Q475 111 532 13Z" fill="url(#metal)" stroke="#593a23" stroke-width="5"/>
<path d="M18 27 Q90 108 270 106 Q443 106 524 27Z" fill="#533928" opacity=".5"/>
<path d="M53 27 Q120 90 270 92 Q424 90 489 27 M65 60 Q100 18 146 81 Q190 18 228 99 Q270 21 312 99 Q350 18 394 81 Q440 18 475 60" stroke="#e7b868" stroke-width="6" fill="none"/>
<path d="M0 3 H540 L535 27 L525 35 H15 L4 27Z" fill="#695037"/>
<rect x="1" y="2" width="538" height="24" rx="5" fill="url(#brass)"/>
<rect x="2" y="0" width="536" height="12" rx="4" fill="url(#cap)"/>
<path d="M4 3 H536" stroke="#fff6b4" stroke-width="6"/>
<path d="M270 48 L295 76 L270 107 L245 76Z" fill="#41312c" stroke="#e7b367" stroke-width="5"/>
<path d="M270 58 L283 76 L270 92 L257 76Z" fill="#fff0ab"/>`);
make("Beacon",182,390,`
<path d="M17 389 L24 365 H35 V301 H148 V366 H157 L171 389Z" fill="url(#sand)" stroke="#685641" stroke-width="5"/>
<path d="M37 323 H145 M26 366 H154" stroke="#524a39" stroke-width="5"/>
<path d="M42 362 L44 319 L85 323 L77 349 L51 357Z" fill="#ead9b0"/>
<rect x="14" y="290" width="154" height="24" rx="4" fill="url(#brass)" stroke="#6b4931" stroke-width="5"/>
<g stroke="#593623" stroke-width="5" fill="url(#metal)">
<path d="M27 289 Q31 268 76 264 L82 232 H102 L110 264 Q147 266 153 289Z"/>
<path fill-rule="evenodd" d="M91 2 L118 37 L91 74 L64 37Z M91 17 L79 37 L91 55 L103 37Z"/>
<rect x="80" y="53" width="22" height="31" rx="5"/>
<ellipse cx="91" cy="154" rx="76" ry="91"/>
</g>
<ellipse cx="91" cy="154" rx="62" ry="78" fill="#423425" stroke="#ffdb8b" stroke-width="4"/>
<path d="M47 94 H135 C135 127 98 138 98 153 C98 167 135 181 135 214 H47 C47 181 83 167 83 153 C83 139 47 127 47 94Z" fill="#f0b450" stroke="#fff2ab" stroke-width="5"/>
<path d="M56 109 H127 Q123 129 91 151 Q62 125 56 109 M56 210 L91 185 L127 210Z" fill="#fffdd5"/>
<path d="M91 150 L91 191" stroke="#fffdd5" stroke-width="5"/>
<path d="M39 93 H144 M40 215 H144 M68 253 H115 M60 264 H122" stroke="#5d3c26" stroke-width="10"/>
<path d="M39 91 H144 M40 213 H144 M70 251 H115 M61 262 H122" stroke="#f1cb78" stroke-width="4"/>`);
function viaduct(){
  let masonry = '<rect x="0" y="0" width="1360" height="940" fill="url(#sand)"/>';
  masonry+= repeat(14,j=>repeat(10,i=>`<rect x="${i*148-72*(j%2)}" y="${j*68+27}" width="144" height="65" rx="3" opacity="${.06+rand()*.2}" fill="${rand()>.4?'#fff5d6':'#233642'}"/>`));
  const arch = `<path d="M29 945 V341 A141 141 0 0 1 311 341 V945" fill="#243d44" stroke="#847256" stroke-width="23"/>
    <path d="M39 945 V341 A131 131 0 0 1 301 341 V945" fill="#29484e"/>
    <path d="M28 342 A142 142 0 0 1 312 342" stroke="#d7bc89" stroke-width="37" fill="none"/>
    ${repeat(13,i=>`<path d="M12 340 h33" stroke="#544731" stroke-opacity=".68" stroke-width="3.5" transform="rotate(${i*15} 170 342)"/>`)}
    <path d="M138 176 H202 L191 234 H149Z" fill="#eed5a1" stroke="#72644e" stroke-width="3"/>`;
  masonry+=repeat(4,i=>`<g transform="translate(${340*i} -72)">${arch}</g>`);
  masonry+=repeat(5,i=>`<g transform="translate(${340*i} 0)"><rect x="-24" y="262" width="48" height="680" fill="url(#sand)"/><path d="M-43 260 H43 L29 290 H-29Z" fill="#e1cda3" stroke="#917955" stroke-width="5"/></g>`);
  masonry+='<path d="M0 25 H1359" stroke="#454130" stroke-width="18"/><path d="M0 23 H1359" stroke="#d49f50" stroke-width="5"/>';
  masonry+=repeat(65,()=>{const x=rand()*1360,h=22+rand()**2*139;
    return `<g transform="translate(${x} 11)"><path d="M0 4 Q11 ${h*.5} -6 ${h}" stroke="#6c7537" stroke-width="3.4" fill="none"/>
    ${repeat(Math.round(h/10),i=>`<path d="M0 2 Q3 -8 18 -10 Q14 4 0 2" fill="${['#808740','#9c9f41','#555e36','#b7ad46'][i%4]}" transform="translate(${Math.sin(i)*5} ${i*10}) scale(${i%2?1:-1} 1) rotate(69)"/>`)}</g>`});
  masonry+='<rect width="1360" height="22" fill="url(#cap)"/><path d="M0 3 H1360" stroke="#fff2ac" stroke-width="6"/>';
  return masonry;
}
make("Bank",1360,940,viaduct(),1);
// Soft dry-brush wash behind the short control hint. One tintable alpha mask.
function wash() {
  let lines = "";
  for (let i=0; i<280; i++) {
    const h=rand()*2-1;
    const y=46+h*32;
    const pad=10+70*rand()+50*h*h;
    const end=860-70*rand()-50*h*h;
    lines+=`<path stroke="white" stroke-width="${.5+rand()*4}" opacity="${.07+.35*(1-Math.abs(h))}" d="M${pad} ${y+rand()*6} Q421 ${y-6+rand()*10} ${end} ${y+rand()*6}"/>`;
  }
  return lines;
}
make("Wash",870,96,wash(),2);
Promise.all(jobs).then(()=>console.log("Wrote", jobs.length, "porch sprites"));
