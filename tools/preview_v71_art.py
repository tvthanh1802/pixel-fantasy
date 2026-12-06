"""Make five review-only sheets from the exact runtime PNGs; no asset is modified."""
from pathlib import Path
from PIL import Image, ImageDraw
import argparse, json

def sheet(root, out):
    manifest=json.loads((root/'docs/art/V71_PRODUCTION_ASSET_MANIFEST.json').read_text())
    bg='#f6e9ce'; ink='#492c1f'; line='#d9b47c'
    def board(title, size):
        im=Image.new('RGB',size,bg)
        d=ImageDraw.Draw(im)
        d.rectangle((5,5,size[0]-6,size[1]-6),outline=line,width=2)
        d.text((20,17),title,fill=ink)
        return im,d
    def open_art(path):
        return Image.open(root/path).convert('RGBA')
    def place(im, sprite, x, y, scale):
        sprite=sprite.resize((sprite.width*scale,sprite.height*scale),Image.Resampling.NEAREST)
        im.paste(sprite,(x,y),sprite)
    def cell(g,w,a,d,p):
        atlas=open_art(f'assets/sprites/player/production/action_{g}_{w}.png')
        return atlas.crop((32*p,32*(a*4+d),32*(p+1),32*(a*4+d+1)))
    actions=[(1,'AXE'),(2,'PICKAXE'),(3,'WATER'),(0,'SWORD'),(13,'BOW'),(14,'MAGIC')]
    im,draw=board('V7.1 | ACTION FRAME CONTACT SHEET | male / female, 4 directions, 4 phases',(1180,1000))
    for r,(a,label) in enumerate(actions):
        y=50+r*154
        draw.text((20,y),label,fill=ink)
        for g in range(2):
            for direction in range(4):
                for phase in range(4):
                    x=95+g*532+direction*132+phase*32
                    # Native 32px tiles at 1x, all four phases visible, repeated enlarged below.
                    place(im,cell(g,0,a,direction,phase),x,y+20,1)
                draw.text((95+g*532+direction*132,y+7),['DOWN','LEFT','RIGHT','UP'][direction],fill=ink)
                place(im,cell(g,0,a,direction,2),95+g*532+direction*132,y+56,3)
        draw.line((20,y+150,1160,y+150),fill=line)
    im.save(out/'01_actions.png')
    im,draw=board('V7.1 | SEASONAL WARDROBE | front/back, exact runtime art',(800,440))
    for g in range(2):
        for i,w in enumerate(range(4,8)):
            x=20+i*192;y=48+g*186
            draw.text((x,y),['SPRING','SUMMER','AUTUMN','WINTER'][i],fill=ink)
            place(im,cell(g,w,10,0,0),x,y+18,3)
            place(im,cell(g,w,10,3,0),x+96,y+18,3)
    im.save(out/'02_wardrobe.png')
    im,draw=board('V7.1 | NPC DIALOGUE | neutral / happy, exact source PNGs',(1050,540))
    for i,npc in enumerate(('elara','garrick','lyra','alden')):
        x=20+i*258
        draw.text((x,46),npc.upper(),fill=ink)
        for j,mood in enumerate(('neutral','happy')):
            sprite=open_art(f'assets/sprites/npc/{npc}/production_{mood}.png')
            scale=max(1,min(2,232//max(sprite.size)))
            if max(sprite.size)*scale>232:
                sprite.thumbnail((232,210),Image.Resampling.NEAREST);scale=1
            y=66+j*225
            draw.text((x,y),mood,fill=ink)
            place(im,sprite,x,y+16,scale)
    im.save(out/'03_npc.png')
    icons=[x['path'] for x in manifest['assets'] if '/ui/inventory/' in x['path']]
    im,draw=board('V7.1 | INVENTORY | all 58 icons, nearest-neighbor enlarged',(1040,760))
    for i,path in enumerate(icons):
        x=20+(i%10)*102;y=45+(i//10)*116
        sprite=open_art(path);scale=max(1,72//max(sprite.size))
        place(im,sprite,x+(72-sprite.width*scale)//2,y,scale)
        label=Path(path).stem.replace('_',' ')
        for k in range(0,len(label),15):draw.text((x,y+78+k//15*11),label[k:k+15],fill=ink)
    im.save(out/'04_icons.png')
    props=[x['path'] for x in manifest['assets'] if '/environment/' in x['path'] or '/world_overhaul/' in x['path']]
    im,draw=board('V7.1 | SEVEN RECONCILED ENVIRONMENT SPRITES | exact PNGs',(840,480))
    for i,path in enumerate(props):
        x=20+i%4*202;y=48+i//4*208
        sprite=open_art(path);scale=max(1,min(6,150//max(sprite.size)))
        place(im,sprite,x+(160-sprite.width*scale)//2,y+15,scale)
        draw.text((x,y+170),Path(path).stem,fill=ink)
        draw.text((x,y+185),f'{sprite.width} x {sprite.height} px',fill=ink)
    im.save(out/'05_environment.png')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--root',type=Path,default=Path(__file__).resolve().parents[1])
    parser.add_argument('--output',type=Path,default=Path('builds/v71_art_review'))
    args=parser.parse_args();args.output.mkdir(parents=True,exist_ok=True)
    sheet(args.root,args.output)
