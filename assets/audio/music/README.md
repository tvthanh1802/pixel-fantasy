# Music overrides
Place properly licensed seamless OGG files here using the track keys listed in docs/V3_1_AUDIO.md. Missing files use the original procedural soundtrack.

V5.8 adds combat, festival, restore. Each key may be overridden with a licensed OGG of the same name; absent assets use the deterministic original score.

## V7.4
18 original synthesized arrangements now ship as Ogg files (including caravan).
They take priority over the CozyScore fallback. They are **original soundtrack
candidates**, not a certified final soundtrack. See
`docs/art/V74_AUDIO_ASSET_MANIFEST.json` and the reproducible generator.


Initial AI03 V7.4 update preferred licensed MP3 for village, caravan, forest; the continuation below supersedes that mapping. See THIRD_PARTY_AUDIO_LICENSES.md. No claim of seamless MP3 loops prior to listening QA.

Continuation: all 18 context keys now prefer six shared CC0 MP3 candidates (see manifest). Adjacent contexts sharing the same loaded MP3 preserve playback position. Original procedural/OGG tracks remain explicitly placeholder fallbacks. No track has final listening or loop approval yet.

### Independent-review revision
Supersedes the MP3 runtime mapping above: all 18 context keys now prefer CC0 derivative OGG loops in `licensed/loops/`. The six MP3s are retained as provenance/source archives only. The two persistent music decks preserve same-source playheads and queue only the most recent distinct request while fading. See the manifest and loop evidence; none of the six has owner listening approval yet.
