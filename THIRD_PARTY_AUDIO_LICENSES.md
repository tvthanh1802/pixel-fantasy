# Audio provenance

V3.1 introduces no downloaded audio or paid assets. The new placeholder score is generated from original note patterns in scripts/systems/CozyScore.cs. Existing assets/audio files are inherited unchanged from the base branch; review their original provenance separately before public release. See docs/art/generate_week11_audio.py for the existing generated world sounds. For any future third-party replacement, record exact filename, author, source URL, license/version, download date and redistribution conditions here before shipping.

V6.4–6.8: NatureScore.cs generates original bird-like and insect-like synthetic tones; CozyScore adds forest_night and island_night motifs. No external samples or downloads. These are placeholder sound designs, not field recordings.

V6.8 completion: FootstepScore generates distinct original grass, dirt, stone and wood Foley via seeded noise and damped tones. No external recordings.

## V7.4 CC0 licensed music
- `assets/audio/music/licensed/bards_tale.mp3` — Medieval: The Bard's Tale, RandomMind, https://opengameart.org/content/medieval-the-bards-tale ; CC0 1.0 Universal.
- `assets/audio/music/licensed/town_theme.mp3` — Town Theme RPG, cynicmusic (https://cynicmusic.com, https://pixelsphere.org), https://opengameart.org/content/town-theme-rpg ; CC0 1.0 Universal.
- `assets/audio/music/licensed/medieval_exploration.mp3` — Medieval: Exploration, RandomMind, https://opengameart.org/content/medieval-exploration ; CC0 1.0 Universal.
License text: https://creativecommons.org/publicdomain/zero/1.0/ . Exact mirror, source metadata, byte identity and trim info in docs/art/V74_AUDIO_ASSET_MANIFEST.json. No paid assets. These are licensed runtime candidates, not yet approved for listening/loop seam. Original generated OGGs remain placeholders (including fallback). Inherited assets are documented against their originating provenance/review and commit in the manifest; owner release sign-off remains pending.

### V7.4 continuation — additional CC0 music candidates
- `assets/audio/music/licensed/at_home.mp3` — At Home – Orchestral, Wolfgang_, https://opengameart.org/content/at-home-orchestral ; CC0 1.0. Mirror excerpt (0–62s, +7.5 dB).
- `assets/audio/music/licensed/cave_theme.mp3` — Cave Theme, Brandon75689 (submitted by HaelDB), https://opengameart.org/content/cave-theme ; publisher offers CC0 and OGA-BY 3.0, this project uses CC0. Mirror excerpt (6–74s, −1.5 dB); mirror author metadata differs from publisher; publisher credit used.
- `assets/audio/music/licensed/medieval_battle.mp3` — Medieval: Battle, RandomMind, https://opengameart.org/content/medieval-battle ; CC0 1.0 confirmed by composer https://www.youtube.com/watch?v=VlTyakIApkE .
- Exact pinned mirror paths and SHA-256 in V74_AUDIO_ASSET_MANIFEST.json. Six shared themes now cover all 18 contexts; no synth fallback is approved final, no listening/seam certification.

### Independent-review revision (2026-12-06)
The six publisher/composer pages above were rechecked for CC0 1.0. The battle composer explicitly confirms CC0 on the linked video; Cave Theme offers both CC0 and OGA-BY, and we elect CC0. The mirror files remain unchanged as source archives, with SHA-256, excerpts/gain and mirror URLs in the manifest. Upstream byte-for-byte identity was not independently established for these mirrors.
Runtime now uses six CC0 derivative Vorbis OGG files under `assets/audio/music/licensed/loops/`, with edge trimming and 1.5 s raised-cosine overlap, no external samples, loop offset zero. Each derivative retains its source license and attribution. The processing script and decoded PCM measurements are recorded in `docs/art/prepare_v74_music_loops.py` and `docs/art/V74_MUSIC_LOOP_EVIDENCE.json`. Technical seam measurements do not certify musical continuity or Godot playback; owner listening is pending for every track.
