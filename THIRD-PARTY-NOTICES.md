# Third-party notices

The engine's own notices are in the engine's `THIRD-PARTY-NOTICES.md` (the clone `FLICKERVOID_ENGINE` names).

## Glitch Goblin and Rajdhani (fonts)

Glitch Goblin by GGBotNet and Rajdhani by the Indian Type Foundry, both under the SIL Open Font License 1.1; the licence texts are beside the fonts.

Used in: `Source/Interface/Fonts`

## Lucide (line icons)

https://lucide.dev (`lucide-static` 1.85.0)

Used in: `Source/Interface/Themes/Icons.xaml`, the `Line.*` geometries (their path data copied by `make_icons.py`, kept in the project's shared files under `game-ui-noesis/menus/mock`). Lucide is licensed under the ISC License; the icons it took from Feather (among those used here: check, the chevrons, lock, log-out, minus, plus, power, x, target, navigation, calendar, clock, compass, info, search, monitor, trash, zoom-in and zoom-out) are under the MIT License.

```
ISC License

Copyright (c) 2026 Lucide Icons and Contributors

Permission to use, copy, modify, and/or distribute this software for any
purpose with or without fee is hereby granted, provided that the above
copyright notice and this permission notice appear in all copies.

THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES
WITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF
MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES
WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN
ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF
OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.
```

```
The MIT License (MIT) (for the icons derived from Feather)

Copyright (c) 2013-present Cole Bemis

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## game-icons.net (picture icons)

https://game-icons.net, under the [Creative Commons Attribution 3.0 Unported licence](https://creativecommons.org/licenses/by/3.0/) (CC BY 3.0).

Used in: `Source/Interface/Themes/Icons.xaml`, the `Picture.*` geometries. Their path data was rewritten for XAML by `make_icons.py` (every command spelled out, numbers rounded to three places); the shapes are otherwise unchanged. The icons, by author (the game-icons.net names):

- Lorc: awareness, footprint, radar-sweep, barefoot, hood, snatch, domino-mask, backstab, lips, beer-stein, poker-hand, crown, conversation, owl, rose, terror, fox-head, magnifying-glass, drama-masks, brain, raven, lantern-flame.
- Delapouite: lockpicks, extra-vision, lock-picking, liar, cyber-eye, invisible, night-vision, coins, shaking-hands, megaphone, night-sleep, cigar, finger-print, spy, think, rat, billed-cap, wallet, wine-bottle.
- Sbed: key, clover.
- Skoll: talk, pocket-watch.
- DarkZaitzev: robber-hand, smoke-bomb.

A shipped game credits them where it credits the rest, as the licence asks: the authors' names, game-icons.net and the licence.
