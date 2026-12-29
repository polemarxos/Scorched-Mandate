import cairosvg
O='/home/claude/scorched-mandate/Assets/Scorched/Resources/Icons/'
w='fill="#fff"';l='fill="none" stroke="#fff" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"'
S={'s_hp':f'<path d="M32 5L55 13V30C55 45 45 55 32 60C19 55 9 45 9 30V13Z" {l}/><path d="M32 20V42M21 31H43" {l}/>',
's_dmg':f'<path d="M32 3L38 20L54 10L46 27L62 32L46 38L55 55L38 45L32 62L26 45L9 55L18 38L2 32L18 27L10 10L26 20Z" {w}/>',
's_rg':f'<circle cx="32" cy="32" r="20" {l}/><path d="M32 2V20M32 44V62M2 32H20M44 32H62" {l}/>',
's_spd':f'<path d="M7 49A27 27 0 1 1 57 49" {l}/><path d="M32 43L46 24" {l}/><circle cx="32" cy="43" r="6" {w}/>',
's_eye':f'<path d="M4 32C14 16 24 12 32 12S50 16 60 32C50 48 40 52 32 52S14 48 4 32Z" {l}/><circle cx="32" cy="32" r="9" {w}/>',
's_time':f'<circle cx="32" cy="34" r="24" {l}/><path d="M32 20V35L42 41M25 4H39" {l}/>',
's_pow':f'<path d="M37 3L12 36H28L23 61L52 25H34L43 3Z" {w}/>',
's_air':f'<path d="M32 3C35 3 37 8 37 13V24L61 39V45L37 38V51L45 57V61L32 58L19 61V57L27 51V38L3 45V39L27 24V13C27 8 29 3 32 3Z" {w}/>',
's_stealth':f'<path d="M4 32C14 16 24 12 32 12S50 16 60 32C50 48 40 52 32 52S14 48 4 32Z" {l}/><path d="M10 56L54 8" {l}/>',
's_detect':f'<path d="M32 32L52 12" {l}/><circle cx="32" cy="32" r="27" {l}/><path d="M32 18A14 14 0 1 0 46 32" {l}/><circle cx="32" cy="32" r="5" {w}/>',
's_carry':f'<circle cx="20" cy="15" r="8" {w}/><path d="M6 56V38C6 30 11 26 20 26S34 30 34 38V56Z" {w}/><circle cx="45" cy="19" r="7" {w}/><path d="M39 56V36C39 31 37 29 40 29C52 27 58 32 58 40V56Z" {w}/>',
's_laser':f'<path d="M6 50A26 26 0 0 1 58 50Z" {l}/><path d="M32 24V6M12 28L4 16M52 28L60 16" {l}/>',
's_flag':f'<path d="M14 4V60" {l}/><path d="M14 8C26 2 36 16 56 9V36C38 43 28 29 14 35Z" {w}/>',
's_heal':f'<path d="M24 6H40V24H58V40H40V58H24V40H6V24H24Z" {w}/>',
's_crush':f'<rect x="3" y="24" width="58" height="26" rx="13" {l}/><circle cx="17" cy="37" r="5" {w}/><circle cx="32" cy="37" r="5" {w}/><circle cx="47" cy="37" r="5" {w}/>',
's_ammo':f'<path d="M12 60V26C12 14 18 6 18 6S24 14 24 26V60ZM28 60V26C28 14 34 6 34 6S40 14 40 26V60ZM44 60V26C44 14 50 6 50 6S56 14 56 26V60Z" {w}/>',
's_cash':f'<circle cx="32" cy="32" r="27" {l}/><path d="M41 21C38 17 24 16 24 24C24 34 41 29 41 39C41 48 26 47 22 42M32 12V52" {l.replace("6","5",1)}/>',
's_emit':f'<circle cx="32" cy="36" r="6" {w}/><path d="M20 48A17 17 0 0 1 20 24M44 24A17 17 0 0 1 44 48M10 57A30 30 0 0 1 10 15M54 15A30 30 0 0 1 54 57" {l}/>',
's_jams':f'<circle cx="32" cy="32" r="6" {w}/><path d="M20 44A17 17 0 0 1 20 20M44 20A17 17 0 0 1 44 44M10 53A30 30 0 0 1 10 11M54 11A30 30 0 0 1 54 53M8 60L56 4" {l}/>',
's_arm':f'<path d="M4 60L30 34" {l}/><path d="M60 4L50 28L36 14Z" {w}/><path d="M43 21L22 42" {l}/><path d="M34 50A14 14 0 0 0 50 36M38 60A24 24 0 0 0 60 40" {l}/>',
's_dr':f'<circle cx="14" cy="14" r="9" {l}/><circle cx="50" cy="14" r="9" {l}/><circle cx="14" cy="50" r="9" {l}/><circle cx="50" cy="50" r="9" {l}/><path d="M20 20L44 44M44 20L20 44" {l}/><circle cx="32" cy="32" r="8" {w}/>',
's_rank':f'<path d="M32 3L40 23L61 24L45 38L50 59L32 47L14 59L19 38L3 24L24 23Z" {w}/>'}
for k,v in S.items():cairosvg.svg2png(bytestring=f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">{v}</svg>'.encode(),write_to=O+k+'.png',output_width=96,output_height=96)
from PIL import Image
o=Image.new('RGB',(9*100,200),(40,42,36))
for i,k in enumerate(S):
  a=Image.open(O+k+'.png');o.paste(a,(i%9*100,i//9*100),a)
o.save('/tmp/ic2.png')
