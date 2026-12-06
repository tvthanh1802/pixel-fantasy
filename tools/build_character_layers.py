"""Build original visible-pixel ownership maps with the exact same drawing operations."""
from draw_wanderer_v33 import frame, DIRS, STYLES, OUT, Image
for female in (False, True):
    for style in STYLES:
        atlas=Image.new('RGBA',(128,512))
        for block in range(4):
            for row in range(4):
                for phase in range(4):
                    atlas.paste(frame(style,DIRS[(block//2)*4+row],phase,block%2==1,female,ownership=True),(phase*32,(block*4+row)*32))
        suffix=('_female' if female else '')+('' if style=='classic' else '_'+style)
        atlas.save(OUT/f'wanderer{suffix}_layer_map.png')
