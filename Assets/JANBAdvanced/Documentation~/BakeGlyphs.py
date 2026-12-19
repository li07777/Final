# Run from Unity project root with Pillow and Noto Sans CJK Bold (TC index 3).
import sys
from PIL import ImageFont,Image,ImageDraw
from pathlib import Path
import struct,re,uuid
p=Path('Assets/JANBAdvanced')
chars=set(range(32,127))
for file in [*(p/'Scenes').glob('*.unity'),*(p/'Scripts').glob('*.cs')]:
 t=file.read_text()
 chars.update(ord(c) for c in t if ord(c)>127)
 chars.update(int(s,16) for s in re.findall(r'\\u([0-9a-fA-F]{4})',t))
font=ImageFont.truetype(sys.argv[1] if len(sys.argv)>1 else '/usr/share/fonts/opentype/noto/NotoSansCJK-Bold.ttc',40,index=3)
b=p/'Resources/StarlightGlyphs.bytes'
a=Image.new('RGBA',(24*56,((len(chars)+23)//24)*56),(255,255,255,0))
d=ImageDraw.Draw(a)
with b.open('wb') as out:
 out.write(struct.pack('<H',len(chars)))
 for j,c in enumerate(sorted(chars)):
  step=font.getlength(chr(c))
  out.write(struct.pack('<Hf',c,step))
  d.text((j%24*56+28,j//24*56+43),chr(c),fill='white',anchor='ms',font=font)
 a.save(out,format='PNG')
