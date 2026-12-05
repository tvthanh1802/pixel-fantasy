# Week 11 original audio and wind chime

## Sound
All clips synthesized specifically for PixelFantasy using deterministic Python sine envelopes and seeded noise; synthesis source: [generate_week11_audio.py](generate_week11_audio.py). Mono PCM 22050 Hz. No sampled recordings, music, or third-party assets. 11 short Foley/cue WAVs: step, pickup, plant, water, harvest, chest, talk, rest, swing, hit, restore. Three periodic loops: village 8 s, forest 8 s, flowing water 4 s; compressed Ogg Vorbis with FFmpeg `-c:a libvorbis -q:a 4` after generation. Loop assets are duplicated and enabled per scene, 2D flow sound anchored to actual trough/channel positions.

## Wind chime
`assets/sprites/environment/greenhaven/wind_chime.png`, 24×32 transparent RGBA, generated original and cropped/resampled to fit a small cottage prop. No collision, no gameplay state.

Prompt: "A single original 16-bit cozy fantasy pixel art GAME SPRITE of a small hanging wind chime for PixelFantasy Greenhaven, aged golden brass three thin vertical hanging tubes with tiny moss-green leaf clapper, a dark walnut wooden top, simple cord loop, frontal top-down RPG prop view with a little depth. Clearly readable compact silhouette at 24x32 pixels, crisp hard pixel clusters and limited warm bronze / muted teal palette. Isolated centered object on genuinely transparent background, no shadow plate, no text, no other objects."
