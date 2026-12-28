import cairosvg
O='/home/claude/scorched-mandate/Assets/Scorched/Resources/Icons/'
S={'m_oil':'''<circle cx="32" cy="32" r="30" fill="#14100a"/><circle cx="32" cy="32" r="27" fill="#f2b632"/><path d="M32 9C39 21 48 29 48 39.5A16 16 0 0 1 16 39.5C16 29 25 21 32 9Z" fill="#17120c"/><path d="M23 38a9.5 9.5 0 0 0 7 10" fill="none" stroke="#f6e3b4" stroke-width="4" stroke-linecap="round"/>''',
'm_supply':'''<rect x="3" y="7" width="58" height="50" rx="6" fill="#14100a"/><rect x="7" y="11" width="50" height="42" rx="2" fill="#c98f45"/><path d="M7 24H57M7 40H57" stroke="#7a4f1f" stroke-width="3"/><path d="M11 49L53 15" stroke="#f0c37a" stroke-width="7"/><rect x="9.5" y="13.500" width="45" height="37" fill="none" stroke="#f0c37a" stroke-width="5"/>''',
'm_ring':'''<circle cx="32" cy="32" r="28" fill="none" stroke="#14100a" stroke-width="8"/><circle cx="32" cy="32" r="28" fill="none" stroke="#fff" stroke-width="5"/>'''}
for k,v in S.items():cairosvg.svg2png(bytestring=f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">{v}</svg>'.encode(),write_to=O+k+'.png',output_width=128,output_height=128)
v='<path d="M36 3L12 36H28L22 61L52 25H34L43 3Z" fill="#ffd23c" stroke="#14100a" stroke-width="5" stroke-linejoin="round"/>'
cairosvg.svg2png(bytestring=f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">{v}</svg>'.encode(),write_to=O+'m_bolt.png',output_width=128,output_height=128)
