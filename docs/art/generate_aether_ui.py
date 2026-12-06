"""Deterministic, original pixel-art UI textures and click sound for PixelFantasy."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import math, wave, struct

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "assets/sprites/ui/aether"
OUT.mkdir(parents=True, exist_ok=True)
W,H=32,24
# Each row has five interactive states. Each column uses a distinct action material.
roles = {
    "default": ("#25453b","#35584a","#18372f","#c28a4b","#e5c185"),
    "primary": ("#4b5a29","#65723a","#354821","#d3a05b","#ffe0a0"),
    "secondary": ("#574530","#72573a","#402e20","#c38c50","#e9c08b"),
    "danger": ("#613d36","#7b4a3c","#492c2b","#bd8051","#f6b98c"),
    "selected": ("#255456","#3b7370","#194344","#d0a35c","#c6f8d7")
}
states = ["normal","hover","pressed","disabled","focus"]
def plate(role,state):
    base,light,dark,brass,shine=roles[role]
    im=Image.new("RGBA",(W,H))
    d=ImageDraw.Draw(im)
    if state=="disabled":
        base,light,dark,brass,shine=("#303a35","#3c4841","#222d28","#5b6253","#909382")
    if state=="hover":
        base,light=light,shine
    if state=="pressed":
        base,light=dark,base
    if state=="focus":
        d.line([(3,0),(28,0),(31,3),(31,20),(28,23),(3,23),(0,20),(0,3),(3,0)], fill="#fff0ad",width=1)
        for x,y in [(1,1),(29,1),(1,21),(29,21)]:d.rectangle((x,y,x+1,y+1),fill="#fff0ad")
        return im
    top=1 if state=="pressed" else 0
    d.polygon([(3,top),(28,top),(31,3+top),(31,20),(28,23),(3,23),(0,20),(0,3+top)],fill="#18201b")
    d.polygon([(4,1+top),(27,1+top),(30,4+top),(30,19),(27,22),(4,22),(1,19),(1,4+top)],fill=brass)
    d.line([(4,1+top),(27,1+top),(30,4+top)],fill=shine)
    d.line([(1,4+top),(1,19),(4,22),(27,22),(30,19)],fill="#493f2d" if state!="disabled" else "#414940")
    d.polygon([(5,3+top),(26,3+top),(28,5+top),(28,18),(26,20),(5,20),(3,18),(3,5+top)],fill="#182b26")
    d.polygon([(6,4+top),(25,4+top),(27,6+top),(27,17),(25,19),(6,19),(4,17),(4,6+top)],fill=base)
    d.line([(6,4+top),(25,4+top),(27,6+top)],fill=light)
    d.line([(4,17),(6,19),(25,19),(27,17)],fill=dark)
    # Corner studs and dark inlay, kept within the fixed 8px edges.
    for x,y in [(3,3+top),(28,3+top),(3,20),(28,20)]:
        d.point((x,y),fill=shine);d.point((x,y+1 if y<10 else y-1),fill=brass)
    return im

atlas=Image.new("RGBA",(W*len(roles),H*len(states)))
for i,role in enumerate(roles):
    for j,state in enumerate(states):
        atlas.paste(plate(role,state),(i*W,j*H))
atlas.save(OUT/"button_atlas.png")

# Reusable panel, selected slot and hover slot use separate fixed borders.
panel=Image.new("RGBA",(32,32));d=ImageDraw.Draw(panel)
d.polygon([(4,0),(27,0),(31,4),(31,27),(27,31),(4,31),(0,27),(0,4)],fill="#19231d")
d.rectangle((2,4,29,27),fill="#c48b4d");d.rectangle((4,2,27,29),fill="#c48b4d")
d.rectangle((5,5,26,26),fill="#1d352d");d.rectangle((6,6,25,25),fill="#213a31")
d.line([(5,2),(26,2)],fill="#ffe0a1",width=1);d.line([(5,29),(26,29)],fill="#4c3c2b")
for x,y in [(3,3),(28,3),(3,28),(28,28)]:d.rectangle((x,y,x+1,y+1),fill="#e2b46d")
# Symmetric botanical inlays stay inside the fixed eight-pixel corners.
for ox,oy,sx,sy in [(0,0,1,1),(31,0,-1,1),(0,31,1,-1),(31,31,-1,-1)]:
    for x,y,c in [(3,3,"#567847"),(4,3,"#89ad62"),(5,3,"#c4d88b"),(3,4,"#89ad62"),(3,5,"#567847"),(5,5,"#f5d689"),(6,5,"#fff0b5"),(5,6,"#dfae59")]:
        d.point((ox+x*sx,oy+y*sy),fill=c)
panel.save(OUT/"panel_frame.png")

for state in ["normal","hover","selected","pressed"]:
    slot=Image.new("RGBA",(32,32));d=ImageDraw.Draw(slot)
    border={"normal":"#9f7948","hover":"#f1c987","selected":"#93e6cf","pressed":"#e0a95d"}[state]
    d.polygon([(3,0),(28,0),(31,3),(31,28),(28,31),(3,31),(0,28),(0,3)],fill="#17231d")
    d.rectangle((2,2,29,29),outline=border,width=2)
    d.rectangle((4,4,27,27),fill="#263e32" if state!="selected" else "#275a55")
    d.line([(5,5),(26,5)],fill="#425e49")
    d.line([(5,26),(26,26)],fill="#192820")
    if state=="selected":
        for x,y in [(2,2),(27,2),(2,27),(27,27)]: d.rectangle((x,y,x+2,y+2),fill="#d0fce4")
    slot.save(OUT/f"slot_{state}.png")

# Pixel icons, 12×12, all original. A single atlas is cached by the runtime.
icons={
"play":["............","..##........","..###.......","..####......","..#####.....","..######....","..######....","..#####.....","..####......","..###.......","..##........","............"],
"spark":[".....#......",".....#......","....###.....","....###.....","...#####....","###########.","...#####....","....###.....","....###.....",".....#......",".....#......","............"],
"gear":["....####....","..#.#..#.#..",".##########.","..###..###..","###......###","###..##..###","###..##..###","###......###","..###..###..",".##########.","..#.#..#.#..","....####...."],
"exit":[".######.....",".#....#.....",".#....#.#...",".#....#..#..",".#....#####.",".#....######",".#....#####.",".#....#..#..",".#....#.#...",".#....#.....",".######.....","............"],
"save":[".##########.",".#...####.#.",".#...####.#.",".#........#.",".#..####..#.",".#..#..#..#.",".#..#..#..#.",".#..####..#.",".#........#.",".##########.","............","............"],
"bag":["....####....","...#....#...","...######...","..########..",".##########.",".##......##.",".##.####.##.",".##.#..#.##.",".##.####.##.",".##########.","..########..","............"],
"check":["............",".........#..","........##..",".......##...","......##....","..#..##.....","..####......","...##.......","............","............","............","............"],
"back":["............",".....#......","....##......","...##.......","..##........",".##########.",".##########.","..##........","...##.......","....##......",".....#......","............"],
"map":["............",".###...###..",".#..###..#..",".#..#.#..#..",".#..#.#..#..",".#..#.#..#..",".#..#.#..#..",".#..#.#..#..",".#..###..#..",".###...###..","............","............"],
"book":["............",".####.####..",".#..###..#..",".#...#...#..",".#...#...#..",".#...#...#..",".#...#...#..",".#...#...#..",".#####.###..",".....##.....","............","............"],
"hand":["............","....##......","....##......","....##......","....#####...","..#.######..","..########..","...#######..","....#####...","....#####...","............","............"],
}
icons.update({
"heart":["............",".##....##...","####..####..","###########.","###########.",".#########..","..#######...","...#####....","....###.....",".....#......","............","............"],
"leaf":["............","......####..","....######..","...#######..","..#######...","..######....","..#####.....","...###......","..##........",".##.........","............","............"],
"close":["............",".##......##.","..##....##..","...##..##...","....####....",".....##.....","....####....","...##..##...","..##....##..",".##......##.","............","............"],
"home":[".....##.....","....####....","...######...","..########..",".##########.","..########..","..##....##..","..##....##..","..##....##..","..########..","............","............"],
})
ia=Image.new("RGBA",(len(icons)*12,12));d=ImageDraw.Draw(ia)
for i,rows in enumerate(icons.values()):
    for y,row in enumerate(rows):
        for x,c in enumerate(row):
            if c=="#": d.point((i*12+x,y),fill="#f8e3b6" if y < 6 else "#d8aa65")
ia.save(OUT/"icon_atlas.png")

# Quiet, short wooden/tick chime, original synthesized waveform.
p=ROOT/"assets/audio/ui_click.wav"
rate=24000
with wave.open(str(p),"wb") as f:
    f.setnchannels(1);f.setsampwidth(2);f.setframerate(rate)
    f.writeframes(b"".join(struct.pack("<h",int(32767*.24*math.exp(-t*69)*(math.sin(2*math.pi*540*t)+.32*math.sin(2*math.pi*1160*t))*min(1,t/.002))) for t in (n/rate for n in range(int(.085*rate)))))

# Theme source: Godot nine-slice region for each material and state.
theme='[gd_resource type="Theme" load_steps=28 format=3]\n\n[ext_resource type="Texture2D" path="res://assets/sprites/ui/aether/button_atlas.png" id="1_atlas"]\n[ext_resource type="Texture2D" path="res://assets/sprites/ui/aether/panel_frame.png" id="2_panel"]\n'
# 25 styleboxes with separate fixed content margins.
for i,role in enumerate(roles):
    for j,state in enumerate(states):
        theme+=f'\n[sub_resource type="StyleBoxTexture" id="{role}_{state}"]\ntexture = ExtResource("1_atlas")\nregion_rect = Rect2({i*W}, {j*H}, {W}, {H})\n'
        for side in ("left","top","right","bottom"):
            theme+=f'texture_margin_{side} = 8.0\ncontent_margin_{side} = {4.0 if side in ("left","right") else (3.0 if state!="pressed" else 4.0) if side=="top" else (3.0 if state!="pressed" else 2.0)}\n'
theme+='\n[sub_resource type="StyleBoxTexture" id="panel"]\ntexture = ExtResource("2_panel")\n'
for s in ("left","top","right","bottom"):
    theme+=f'texture_margin_{s} = 8.0\ncontent_margin_{s} = 6.0\n'
# 2 ext + 26 sub + main
theme=theme.replace("load_steps=28","load_steps=30")
theme=theme.replace('[sub_resource type="StyleBoxTexture" id="default_normal"]', '[ext_resource type="FontFile" path="res://assets/fonts/NotoSans-Regular.ttf" id="3_font"]\n\n[sub_resource type="StyleBoxTexture" id="default_normal"]',1)
theme+='\n[resource]\ndefault_font = ExtResource("3_font")\ndefault_font_size = 14\n'
def col(hex):
    return 'Color('+', '.join(f'{int(hex[i:i+2],16)/255:.5f}' for i in (0,2,4))+', 1)'
for kind,role in [("Button","default"),("OptionButton","default"),("AetherPrimary","primary"),("AetherSecondary","secondary"),("AetherDanger","danger"),("AetherSelected","selected")]:
    if kind.startswith("Aether"):theme+=f'{kind}/base_type = &"Button"\n'
    for state in states:theme+=f'{kind}/styles/{state} = SubResource("{role}_{state}")\n'
    theme+=f'{kind}/styles/hover_pressed = SubResource("{role}_pressed")\n'
    for name,c in [("font_color","f8e8c7"),("font_hover_color","ffffff"),("font_pressed_color","ffda8c"),("font_disabled_color","a1aaa1"),("font_focus_color","fff0b3"),("font_outline_color","17231d")]:
        theme+=f'{kind}/colors/{name} = {col(c)}\n'
    theme+=f'{kind}/constants/outline_size = 1\n{kind}/constants/h_separation = 4\n'
theme+='Panel/styles/panel = SubResource("panel")\nPanelContainer/styles/panel = SubResource("panel")\nPopupMenu/styles/panel = SubResource("panel")\nTooltipPanel/styles/panel = SubResource("panel")\nTooltipLabel/colors/font_color = Color(0.98, 0.89, 0.72, 1)\nTooltipLabel/font_sizes/font_size = 12\n'
(ROOT/"resources/ui/aether_theme.tres").write_text(theme)

# Asset preview demonstrates the exact nine-slice output, not a gameplay capture.
def slice_image(src,w,h,m=8):
    result=Image.new("RGBA",(w,h))
    xs=[0,m,src.width-m,src.width]; ys=[0,m,src.height-m,src.height]
    xd=[0,m,w-m,w];yd=[0,m,h-m,h]
    for x in range(3):
        for y in range(3):
            r=src.crop((xs[x],ys[y],xs[x+1],ys[y+1])).resize((xd[x+1]-xd[x],yd[y+1]-yd[y]),Image.Resampling.NEAREST)
            result.paste(r,(xd[x],yd[y]))
    return result

preview=Image.new("RGB",(640,405),"#162720")
d=ImageDraw.Draw(preview)
fontpath="/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
font=ImageFont.truetype(fontpath,15); small=ImageFont.truetype(fontpath,11); big=ImageFont.truetype(fontpath,24)
d.text((24,14),"PIXELFANTASY • AETHER UI",font=big,fill="#f6d99b")
d.text((24,46),"Original pixel-frame button set / 9-slice asset preview",font=small,fill="#b4ccbc")
for i,role in enumerate(roles):
    y=76+i*43
    d.text((24,y+9),role.capitalize(),font=font,fill="#e8d6b4")
    for j,state in enumerate(states[:4]):
        x=141+j*121
        img=slice_image(plate(role,state),112,30);preview.paste(img,(x,y),img)
        d.text((x+56,y+15),state.capitalize(),font=small,fill="#a1aaa1" if state=="disabled" else "#f8e8c7",anchor="mm")
d.text((24,300),"Inventory",font=font,fill="#e8d6b4")
for i,state in enumerate(["normal","hover","selected","pressed"]):
    img=Image.open(OUT/f"slot_{state}.png");preview.paste(img,(142+i*47,292),img)
d.text((24,349),"In-game actions",font=font,fill="#e8d6b4")
for i,(caption,role,index,width) in enumerate([("New adventure","primary",1,150),("Settings","default",2,100),("Save","primary",4,80),("Quit","danger",3,80)]):
    x=[141,298,405,492][i];y=342
    button=slice_image(plate(role,"normal"),width,34);preview.paste(button,(x,y),button)
    icon=ia.crop((index*12,0,index*12+12,12));preview.paste(icon,(x+9,y+11),icon)
    d.text((x+25,y+17),caption,font=small,fill="#f8e8c7",anchor="lm")
preview.resize((1280,810),Image.Resampling.NEAREST).save(ROOT.parent/"PixelFantasy-v0.71-ui-preview.png")
