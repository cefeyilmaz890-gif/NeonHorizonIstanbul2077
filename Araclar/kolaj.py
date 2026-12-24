import sys; sys.path.insert(0,'H:/NeonHorizonDosyaları/py')
from PIL import Image
o=sys.argv[1]; f=sys.argv[2:]; W=2; w,h=800,450
s=Image.new('RGB',(W*w,((len(f)+1)//2)*h))
for i,p in enumerate(f): s.paste(Image.open(p).convert('RGB').resize((w,h)),(i%W*w,i//W*h))
s.save(o,quality=88)
