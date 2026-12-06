# Weeks 101–120 • Homestead, Mistwood & Field Guide

Technical candidate v1.20.0-dev, 2026-12-06.

## Implemented
- Two original scenes: cottage interior 40×22 and Mistwood 48×28, with physical walls/pond/trees, peaceful interactions, shared inventory and independent ambience.
- Five unique decorations, four display slots, atomic craft, moving/swapping/storage and lantern lighting.
- Optional trail repair using 2 wood and 1 stone after flow and mapping. Three unique echo stones, two daily herb patches, tea and one-time 15-coin delivery with a visible village display and vase unlock.
- 12 permanent milestone rewards, two pages, keyboard H and pointer/touch UI, separate one-time claim mask backed by permanent gameplay evidence.
- Return to entrance anchors, optional route map pins, bilingual strings, daytime village accents and reduced-motion guard.
- Optional schema-3 fields for backward compatibility. Invalid slots, impossible survey state and claim bits rejected before restoring.

## Evidence
- Debug: 0 warnings, 0 errors.
- 54 new focused assertions (TC-1764–1817) including real scene transitions, room decoration, map tracking, brew, delivery, save round-trip, legacy optional-field defaults and malformed flag rejection.
- Full regression: 1,822 PASS, 57 test scenes and two cold-save runs, 59/59 process exit 0. No ERROR/WARNING/FAIL diagnostics in final suite logs.
- Windows export-release successful; ZIP verified with unzip -t and contains EXE, PCK and .NET game assembly.
- Earlier First Flow requirements unchanged. Rewards and recipes are balance hypotheses until playtest.

## Manual acceptance still open
The 13 inherited hands-on acceptance items remain outstanding, including actual Windows startup, visual readability at display scales, audio, keyboard/mouse/controller/touch hardware, full playthrough, accessibility and performance/frame pacing. New room placement and Mistwood trail should be checked visually. Headless tests cannot certify these. Not a public demo or full-game completion.
