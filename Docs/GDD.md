**Temple Delve**

*A 3D archaeological translation adventure set on an Avalon colony world.*

## Project snapshot

**Genre** is single-player 3D exploration, archaeological mystery, and language-driven deduction. **Player character** is Tera, a graduate student and field researcher. **Technology** is Godot 4.6 .NET, desktop-first with Windows as the primary target. **Visual target** is high-quality AA-style presentation: strong materials, atmospheric lighting, authored ruins, and disciplined scope. **Core promise** is to learn how to read a ruined civilization whose memory survives in transformed religious and cultural forms among the living—through translation, interpretation, and material reading—while the danger of Tera’s work is existential, devotional, communal, and interpretive as much as it is territorial.

Design intent: build a visually impressive but scope-conscious game around authored ruins, contextual translation, and interpretive stakes that complicate both official scholarship and living sacred narrative—not a colonizer’s lecture, but a game about continuity, compression, and ethical disclosure. The production target is not AAA scale: a premium-feeling indie project that wins through craft, atmosphere, and systemic coherence rather than sheer volume.

This draft follows a classic long-form GDD outline (section order and depth inspired by traditional PC game design documents) narrowed to a modern single-player exploration game.

# Table of contents

- [Table of contents](#table-of-contents)
- [Design history](#design-history)
- [Game overview](#game-overview)
  - [Philosophy](#philosophy)
  - [High concept](#high-concept)
  - [Player fantasy](#player-fantasy)
  - [Common questions](#common-questions)
- [Feature set](#feature-set)
  - [General features](#general-features)
  - [Multiplayer features](#multiplayer-features)
  - [Editor](#editor)
  - [Gameplay](#gameplay)
- [The game world](#the-game-world)
  - [Overview](#overview)
  - [World Feature 1: A colony built on selective memory](#world-feature-1-a-colony-built-on-selective-memory)
  - [War and social instability](#war-and-social-instability)
  - [World Feature 3: One coherent region, several major sites](#world-feature-3-one-coherent-region-several-major-sites)
  - [Historical background](#historical-background)
  - [Religious and cultural stakes](#religious-and-cultural-stakes)
- [The physical world](#the-physical-world)
  - [Overview](#overview-1)
  - [Key locations](#key-locations)
  - [Travel](#travel)
  - [Scale](#scale)
  - [Objects](#objects)
  - [Weather](#weather)
  - [Day and Night](#day-and-night)
  - [Time](#time)
- [Rendering system](#rendering-system)
  - [Overview](#overview-2)
  - [2D and 3D rendering](#2d-and-3d-rendering)
    - [Practical rendering strategy](#practical-rendering-strategy)
- [Camera](#camera)
  - [Overview](#overview-3)
  - [Exploration camera](#exploration-camera)
  - [Inspection and translation camera](#inspection-and-translation-camera)
- [Game engine](#game-engine)
  - [Overview](#overview-4)
  - [Engine systems](#engine-systems)
  - [Water](#water)
  - [Collision detection](#collision-detection)
- [Lighting models](#lighting-models)
  - [Overview](#overview-5)
  - [Static and baked lighting](#static-and-baked-lighting)
  - [Dynamic lighting](#dynamic-lighting)
- [The world layout](#the-world-layout)
  - [Overview](#overview-6)
  - [Progression rhythm](#progression-rhythm)
  - [Site ladder](#site-ladder)
- [Game characters](#game-characters)
  - [Overview](#overview-7)
  - [Creating a character](#creating-a-character)
  - [Enemies and monsters](#enemies-and-monsters)
- [User interface](#user-interface)
  - [Overview](#overview-8)
  - [Exploration HUD](#exploration-hud)
  - [Journal, lexicon, and evidence screens](#journal-lexicon-and-evidence-screens)
  - [Workstation and research modules](#workstation-and-research-modules)
- [Tools and defensive options](#tools-and-defensive-options)
  - [Overview](#overview-9)
- [Musical scores and sound effects](#musical-scores-and-sound-effects)
  - [Overview](#overview-10)
  - [Audio delivery](#audio-delivery)
  - [Spatial (3D) audio](#spatial-3d-audio)
  - [Sound design](#sound-design)
- [Single-player game](#single-player-game)
  - [Overview](#overview-11)
  - [Core loop](#core-loop)
  - [Progression model](#progression-model)
- [Story](#story)
  - [Premise and narrative frame](#premise-and-narrative-frame)
  - [Narrative arc](#narrative-arc)
  - [Core myth / sacred narrative placeholder](#core-myth--sacred-narrative-placeholder)
- [Hours of gameplay](#hours-of-gameplay)
- [Victory conditions](#victory-conditions)
- [Multiplayer](#multiplayer)
- [Persistence](#persistence)
- [Saving and loading](#saving-and-loading)
- [Character rendering](#character-rendering)
  - [Overview](#overview-12)
  - [Model and cast scope](#model-and-cast-scope)
  - [Animation priorities](#animation-priorities)
- [World editing](#world-editing)
  - [Overview](#overview-13)
  - [Inscription authoring](#inscription-authoring)
  - [Debug and validation](#debug-and-validation)
- [Production and risk](#production-and-risk)
  - [Overview](#overview-14)
  - [Non-goals](#non-goals)
  - [Open design threads](#open-design-threads)
- [Appendix A: Site progression](#appendix-a-site-progression)
- [Appendix B: Objects](#appendix-b-objects)
- [Appendix C: User interface](#appendix-c-user-interface)
- [Appendix D: Networking](#appendix-d-networking)
- [Appendix E: Character rendering and animation](#appendix-e-character-rendering-and-animation)
- [Appendix F: Story and timeline](#appendix-f-story-and-timeline)
  - [Avalon colony historical timeline](#avalon-colony-historical-timeline)
  - [Narrative throughline](#narrative-throughline)

# Design history

This document translates the project from a strong thematic pitch into a production-facing design. The current version consolidates the project pillars, Avalon colonial history, the assimilation-and-rewriting premise, **interpretive and religious-cultural stakes**, the archaeological site ladder (ancient function versus living meaning), and technical assumptions needed to keep the game visually strong without a death-march scope.

**Document versions:** **1.00** was the first complete GDD: pillars, story frame, site progression, translation systems, and a realistic Godot 4.6 .NET production plan. **1.01** (current draft) revises the narrative frame toward interpretive, devotional, and communal stakes; reframes the war as pressure amplifier; updates site philosophy, institute role, artifact inspection, workstation scope, non-goals, and victory logic accordingly. **1.10** (planned) follows vertical-slice review—tighten traversal verbs, formalize translation UI, decide final site count, and cut anything not proven in the slice. **2.00** (planned) is the content-complete production draft: final narrative beats, authored lexicon spec, asset list, full UI flows, and milestone budgets.

# Game overview

## Philosophy

Internal design rule: **Tera is not uncovering that the living tradition is fake. She is uncovering how a real tradition survived by changing.**

**Pillars**

- **Translation is gameplay.** What the player believes the language means changes what can be read, inferred, and acted upon.
- **Context over flashcards.** Meaning emerges from architecture, imagery, ritual use, object placement, repetition, and comparison across sites.
- **Exploration pays off.** Returning to earlier spaces with new knowledge reveals new meanings, not just new collectibles.
- **The past survives in altered form.** Living beliefs, rituals, and identities preserve continuity with the ancient world, but in compressed, transformed, and sometimes mistranslated ways.
- **Truth can wound.** Historical accuracy is not automatically liberating. Tera’s discoveries may threaten fragile identities, sacred narratives, and the people who rely on them.

**High fidelity through disciplined scope** means good graphics, strong atmosphere, and authored spaces within a controlled footprint: one hub, a small number of major sites, and no combat-heavy feature sprawl.

## High concept

This is a game about learning how to read a ruined civilization whose memory survives in transformed religious and cultural forms among the living. Tera begins as a graduate student investigating an ancient site tradition believed to belong to a dead or culturally severed human civilization. As her work deepens, she discovers that the descendants’ present understanding of themselves, their sacred places, and their inherited traditions preserves real continuity with the ancient world, but in altered, compressed, and historically distorted form. Translation becomes not only a scholarly tool, but a dangerous act of reinterpretation.

## Player fantasy

- **Archaeologist-detective.** Curiosity, interpretation, and material reasoning matter more than combat skill.
- **Growing literacy.** The world becomes more intelligible as Tera learns how language, objects, and spaces relate.
- **Interpreter of dangerous continuity.** Tera is not simply uncovering a dead past, but the hidden relationship between ancient history and living tradition.
- **Scholar under ethical pressure.** The player must decide how to handle truths that may destabilize the communities most closely connected to them.

## Common questions

**What is the game?** The player is Tera, a graduate student working out of a neglected Avalon institute during a time of regional instability and war. She explores monumental ruins tied to an ancient human civilization and gradually constructs a working translation of its language through environmental context, artifact inspection, and archival reconstruction. What begins as archaeological research becomes culturally dangerous when Tera discovers that the living descendants’ religious and communal narratives preserve real continuity with the ruins, but not in the form they believe. The game is a 3D archaeological exploration game where translation, interpretation, and close material reading drive progression.

**Why create it?** The design targets a fantasy rarely served well: being an archaeologist-detective whose interpretation of the past materially changes what can be understood and done in the present—especially when “truth” cuts across devotional, communal, and interpretive life rather than only maps and borders.

**Where does it take place?** On an Avalon colony world where official scholarship long treated the monumental past as culturally severed from living populations, even as ritual language, sacred geography, taboo, and domestic custom preserved partial continuity beneath misclassification and colonial reinterpretation.

**What do I control?** Tera, a grad student with field mobility, research tools, a neglected institute archive, and just enough institutional standing to get into trouble.

**How many characters?** One fixed protagonist; expression comes from investigation style, translation choices, optional evidence gathering, and how ethically and communally sensitive discoveries are framed and disclosed.

**What is the main focus?** Exploration, close inspection, hypothesis building, journal work, contextual translation, site-to-site historical reconstruction, ritual and oral comparison at the workstation, and deciding what can responsibly be said, to whom, and when.

**What is different?** Many archaeological games flatten language into collectibles or history into loot; here, mistranslation, archival bias, artifact transformation over time, and the interpretive danger of continuity—not simple faction “gotchas”—are the core of play.

# Feature set

## General features

- Authored 3D temple and ruin spaces with strong architectural identity and readable environmental storytelling.
- A contextual translation system built around speculation, confidence, revision, and cross-site comparison.
- Institute hub loop for archive review, lexicon work, artifact comparison, and new lead generation.
- A historical and interpretive mystery tied to living religious and communal narrative, with wartime politics as a pressure amplifier rather than the sole axis of stakes.
- A visually ambitious but tightly scoped art plan using modular kits, decals, trim sheets, hero props, and authored lighting.
- Desktop-first Godot 4.6 .NET production with room for later controller and accessibility expansion.

## Multiplayer features

None for initial release. Multiplayer would fight authored pacing, deep journal and translation UI, and controlled story consequence; it is out of scope unless the project direction changes in a future version.

## Editor

No player-facing world editor is planned. Internal production tools matter, though: inscription markup, site-state authoring, clue linkage, translation test harnesses, archival note entry, and narrative flag debugging. These should be lightweight in-engine or external-content tools, not a second product.

## Gameplay

- Explore site spaces on foot using climbing, balancing, squeezing, jumping, and close-inspection positioning.
- Record text, objects, iconography, and spatial relationships in a research journal.
- Form and revise translation hypotheses with confidence states: unknown, speculative, likely, confirmed, contested.
- Return to earlier spaces with new knowledge and uncover functions, instructions, warnings, and interpretive or communal meaning missed before.
- Manage light logistical pressure from travel, access, and wartime conditions without turning the game into a survival spreadsheet.
- Decide what evidence to publish, whom to trust, and when recovering truth may clarify the past while destabilizing fragile present-day meaning.

# The game world

## Overview

The game takes place on an Avalon colony world whose official civic identity is Terran and modern, but whose landscapes, place names, ruins, ritual speech, and sacred geography preserve layered memory of a long-standing human population that scholarship misclassified as severed from the monumental past. The world should feel lived in, politically strained, devotionally charged, and historically layered. The player is not wandering a fantasy vacuum. Every site exists in relation to roads, settlements, checkpoint logic, archive policy, oral fragments, and living communal memory.

## World Feature 1: A colony built on selective memory

Avalon settlement arrived during a late period of strain for the native population. Through treaties, schooling, custodial governance, and selective preservation, colonists gradually reclassified a living people as disconnected from the monumental past. Scholarship and administration framed ritual and oral material as folklore or spiritual decoration rather than historical continuity. This lets every ruin serve multiple roles at once: ancient space, evidence scene, **living sacred geography**, and contested interpretive object.

## War and social instability

The broader war serves as an amplifier of identity pressure rather than the game’s primary axis of conflict. It disrupts travel, weakens institutions, and heightens the stakes of belonging, sacred heritage, and communal narrative. In a time of instability, people cling harder to stories about who they are and where they came from. Tera’s discoveries become more dangerous in this atmosphere not because they directly decide the war, but because they threaten the religious and cultural frameworks through which people endure it.

## World Feature 3: One coherent region, several major sites

Rather than a giant open world, the game uses one coherent region with an institute hub, connective travel corridors, nearby settlements, and a limited set of major archaeological destinations. This keeps the world dense, readable, and art-feasible.

## Historical background

The archaeological sites Tera studies belong to a long-standing human population native to the planet, one later treated by Avalon scholarship as culturally severed from the living populations encountered during colonization. By the time Avalon arrived roughly two centuries before the present, this population was reduced, regionally fragmented, and no longer maintained the full monumental tradition publicly. Their everyday speech had diverged from the older inscriptional register, and much continuity survived only through ritual language, place-memory, oral fragments, taboo, and domestic custom.

Avalon scholars interpreted the surviving communities as a diminished remnant with little meaningful claim to the monumental past. Over time, colonial schooling, administrative renaming, and institutional scholarship hardened that interpretation. Living continuity was not wholly erased, but it was misclassified, compressed, and filtered through both survival and colonial control.

## Religious and cultural stakes

The central pressure in Temple Delve is not merely political disclosure, but interpretive disruption. Tera’s findings challenge the stories that descendant communities tell about their own origins, sacred obligations, ritual language, and relationship to the ruins. Present beliefs preserve genuine continuity with the ancient civilization, but not always in historically transparent form. Some sacred distinctions may be later reinterpretations. Some ritual language may have shifted in meaning under assimilation. Some sites understood as purely spiritual may once have held civic, funerary, or legal roles later compressed into religious memory.

The game should treat this carefully. The living tradition is not to be framed as empty superstition awaiting correction. Rather, it is a meaningful survival structure that contains truth, loss, compression, and adaptation. Tera’s discoveries are dangerous because they may clarify the past while destabilizing the present.

# The physical world

## Overview

The physical world is designed for on-foot interpretation. Verticality matters because inscriptions sit above eye level, under collapsed beams, along ceremonial ascent paths, and behind infrastructural barriers. Spaces should create moments of stillness for reading, punctuated by traversal tension and environmental risk.

## Key locations

**Site design rule.** Every major site should answer: What did this place mean in the ancient world? What does it mean now to the living descendants? How and why did those meanings diverge?

**The Institute** is the hub for archive review, lexicon work, object comparison, ritual and oral comparison, and mission planning. Visually it should feel dusty but beautiful: stacks, micro-archives, half-functioning terminals, improvised research benches, and older colony architecture. The institute is not only a neglected academic base, but a material remnant of the scholarly regime that helped separate living communities from their own past. Its archives preserve invaluable records, but also the assumptions of Avalon scholarship: the tendency to classify ritual as superstition, sacred geography as decorative heritage, and descendant testimony as folklore rather than historical continuity. Tera’s work depends on the institute’s resources while steadily exposing its distortions. The institute archived oral material as folklore rather than historical evidence; it preserved sacred objects as heritage while stripping them of living interpretive context; earlier scholarship may have mistranslated ritual terms into weaker spiritualized language, obscuring civic or kinship meanings; cumulatively, it helped formalize a version of tradition that was easier for Avalon to tolerate.

**Site 1 — Sacred approach / memorial route (working title: Contact Shrine / Memorial Court).** Introduces the ruins as **living sacred geography**. Tera learns a present ritual understanding of the site; early evidence suggests the current story is incomplete, not wholly false. Visually: stonework and alloy additions, later colonial interventions visible on older geometry, readable as both monument and active devotion.

**Site 2 — Administrative-civic site later ritualized (working title: Administrative Terrace).** Ancient function plus **living misremembered or transformed meaning**: a place once administrative and civic now read primarily through sacred idiom. Reveals that a “sacred” site may once have had legal or communal assembly functions; challenges a major cultural assumption. Layered public architecture, plaques, reliefs, archive niches, processional routes.

**Site 3 — Educational or contact-era site (working title: School / Mission Ruins).** Shows how **language suppression and reinterpretation** happened; connects living ritual language to broken educational continuity. Hybrid colonial and native forms, classrooms, storage, rewritten wall texts, domestic remnants at the margins.

**Site 4 — Domestic / mixed continuity site (working title: Domestic Quarter Ruins).** Survival through **household custom**, not formal public institutions; strengthens oral and material continuity. Spaces where daily practice, repair, reuse, and informal memory preserve links the archive dismissed.

**Site 5 — Sealed archive / late ritual chamber (working title: Late Archive Refuge).** Brings the full weight of reinterpretation, adaptation, and colonial filtering into focus; forces Tera to confront whether disclosure is ethical. Sealed chambers, layered inscriptions, preservation measures, intimate traces of withdrawal and concealment.

## Travel

Travel has two scales. Strategic movement between the institute and field sites is handled through a region map and authored transit beats, allowing war conditions, permits, escorts, and blocked routes to alter access without demanding full vehicle simulation. Local traversal at each site is entirely embodied and on foot.

## Scale

Each major site should feel large enough to support layered reading and return visits, but small enough to be arted and lit to a high standard. A practical target is 20 to 45 minutes for first-pass exploration per major site, with later revisits adding another 10 to 20 minutes of new understanding.

## Objects

Objects are clues, not junk. Field-useful objects include tablets, domestic vessels, tagging markers, ritual implements, wall fragments, maps, school slates, seals, storage labels, memorial offerings, and colonial documentation overlays. Every class of object should earn inspection through either linguistic value, contextual value, or historical contradiction.

### Artifact inspection

Artifact inspection is a parallel interpretation system to translation. Through close reading of wear, repair, residue, craftsmanship, context, and comparison, Tera can reconstruct not only ancient function and chronology, but also the transformation of objects into carriers of later ritual meaning. An object’s significance may shift from civic to sacred, domestic to memorial, or administrative to taboo across time. This allows artifact interpretation to challenge both official scholarship and living assumptions about tradition.

Artifacts can:

- Reveal how ritual meanings changed over time.
- Show when civic or domestic objects were later sacralized.
- Expose continuity hidden in hybrid forms.
- Connect present customs to misunderstood ancient functions.
- Complicate what descendant communities believe about specific sacred practices.

## Weather

Weather supports mood and legibility. Dust, wind, light rain, and storm remnants can influence audio, route safety, and atmosphere, but should not constantly bully the player. Interior spaces are the main play spaces, so exterior weather must frame rather than dominate.

## Day and Night

The game does not need a fully systemic day-night cycle. It benefits more from authored time-of-day states tied to missions and narrative beats. This avoids heavy relighting burdens while preserving mood and visual clarity.

## Time

Time advances between expeditions and major research beats rather than in a minute-to-minute survival sense. The player should feel wartime pressure and scheduling limits, but not a punishment clock that makes reading inscriptions feel like dereliction of duty.

# Rendering system

## Overview

The target is a premium-looking indie game with strong materials, moody architecture, believable wear, and cinematic framing. The visual plan should assume Godot 4.6 .NET on desktop, using a disciplined content budget and renderer-aware scene construction rather than a heroic attempt to brute-force AAA density.

## 2D and 3D rendering

Exploration and object inspection are fully 3D; journal, lexicon, and evidence review use layered 2D UI. On desktop, target **Forward+** for modern lighting and post features where needed. Treat **occlusion culling** and **mesh LOD** as first-class tools for semi-enclosed ruin spaces rather than afterthoughts.

### Practical rendering strategy

- Modular architecture kits and trim-sheet workflows for walls, stairs, and repeated stone–metal hybrid forms.
- High-detail hero treatment reserved for inscriptions, ritual props, archive objects, doors, and view-composition anchors.
- Authored lighting over sheer prop count: composition, shadow, and material variation carry mood.
- Occluders and LOD used intentionally in dense interior and ruin geometry.
- Initial ship target: **desktop-first**; other platforms only after the core experience is stable.

# Camera

## Overview

The game uses a close third-person camera behind Tera for movement, with smooth contextual transitions for inspection, climbing, narrow traversal, and reading. The camera must support both spatial understanding and textual clarity. This is not a shoulder-cam action game, but it also cannot feel like a museum tour locked to rails.

## Exploration camera

Default camera behavior keeps Tera readable against architecture, with strong collision handling, moderate look damping, and enough orbit freedom to inspect walls, ceilings, and route options. FOV should feel grounded and not overly wide; a default in the high 60s to low 70s range is a reasonable starting point for third-person exploration.

## Inspection and translation camera

When Tera commits to examining an inscription or artifact, the camera slides into a framed inspection state rather than hard-cutting to a detached menu. The object remains spatially situated in-world while the UI layers on top. This preserves archaeological embodiment: the player remembers where things were found, not merely that they clicked a hotspot.

# Game engine

## Overview

The project is planned for Godot 4.6 .NET using C#. This fits the team profile and the systems emphasis: authored 3D spaces, bespoke state logic, dialogue and journal systems, data-driven site scripting, and comfortable integration with existing C# workflows. The design should resist adding engine-level heroics that do not serve the shipped experience.

## Engine systems

**Scene structure:** hub, site, and UI scenes built from reusable sub-scenes; keep interaction logic local and data-driven. **Game state:** a serializable profile holding journal entries, translation hypotheses, evidence flags, site states, route availability, and story decisions. **Interaction:** raycast or area-based inspection targets with consistent metadata for object type, text group, and clue linkage. **Narrative logic:** flag- and state-driven progression; avoid elaborate behavior trees for mostly authored sequencing. **Data:** resources or JSON-backed definitions for inscriptions, terms, cross-links, and archive records so writers and designers can iterate without constant code changes.

## Water

Water is not a core visual pillar and should be used sparingly: cisterns, runoff channels, condensation chambers, courtyard basins, or seasonal flooding traces. Any water features should be chosen because they matter to historical interpretation or composition—not as generic set dressing.

## Collision detection

Collision must prioritize clean traversal in authored architecture. Level collision should be hand-checked, ledge interactions tightly bounded, and climbing hotspots explicit enough to feel reliable. Archaeological spaces can be irregular, but player movement logic cannot be equally confused.

# Lighting models

## Overview

Lighting is one of the main places where this project can look expensive without actually being too big. Ruins should feel carved by time, not uniformly lit. The strategy should mix baked solutions, carefully chosen dynamic lights, emissive accents, fog volumes, and restrained post-processing.

## Static and baked lighting

Use baked or semi-baked lighting where possible for static architecture, especially in the institute and in interior ruin spaces with controlled light sources. This reduces runtime cost and helps preserve an authored mood.

## Dynamic lighting

Reserve dynamic lighting for player equipment, moving shutters, field lamps, key reveal moments, or wartime overflight interruptions. Avoid building a design that depends on dozens of constantly moving lights in every chamber.

# The world layout

## Overview

World layout uses a hub-and-expedition structure. The institute anchors the player materially and emotionally. Each major site solves one historical problem while opening one or two more. Travel unlocks are based on archive leads, translation progress, permits, route safety, and political developments.

## Progression rhythm

- Research at the institute to identify contradictions or new targets.
- Travel to a site and physically explore it.
- Document, compare, and translate inscriptions or objects.
- Return with evidence, revise the lexicon, and reinterpret prior assumptions.
- Trigger new access, new archival reveals, or new pressure from people and institutions with stakes in how the past is told.

## Site ladder

The site order should progress from **present sacred reading** of the ruins toward **ancient function**, then **suppression and reinterpretation**, then **domestic survival**, then **archival and ethical confrontation**. Early spaces teach contextual reading and introduce living geography as genuinely continuous but partially opaque. Midgame spaces separate ancient civic or educational roles from later ritualized memory. Late spaces confront colonial filtering and force choices about disclosure, framing, and communal consequence—not a single proof that “borders are fake,” but a layered account of how meaning moves under pressure.

# Game characters

## Overview

Temple Delve is character-driven without being party-driven. Tera is the playable center; other characters matter through correspondence, field meetings, gatekeeping, archival legacy, and competing pressures on how evidence is read, framed, and disclosed.

Likely NPC pressure roles (not an exhaustive cast list): **descendant ritual custodians**; **community elders or household memory-keepers**; **institute mentor tied to old scholarship**; **younger reformist descendant intellectual**; **Avalon heritage bureaucrat**; **local believer who sees Tera’s work as desecration**; **scholar who thinks Tera is overreading continuity**; **person who wants the findings public regardless of cost**.

## Creating a character

There is no character creator for the player avatar. Tera is a fixed protagonist with authored animation, silhouette, and narrative role. Customization should instead focus on accessibility, control schemes, UI density, subtitle behavior, and optional journal organization modes.

## Enemies and monsters

There are no fantasy monsters required for the core experience. Opposition comes from unstable architecture, environmental hazards, scavengers, soldiers, bureaucratic obstruction, looters, and people who would prefer some histories remain unread. Rare wildlife or automated relic hazards are possible, but they should support setting texture, not hijack the genre.

**Tera** is the playable protagonist: a graduate student whose persistence, observational skill, and willingness to question bad scholarship drive the whole game. An **institute predecessor scholar** is dead, missing, or institutionally buried; their notes form a ghostly dialogue across time and a key path to uncovering archival dishonesty. The **institute administrator / caretaker** keeps the place barely alive, acts as logistical gatekeeper, and embodies the institution’s exhausted conscience. A **wartime official / permit authority** may still control access and permits, but primarily illustrates how instability makes all narrative work more volatile—not the sole source of Tera’s peril. Casting should draw from the pressure roles listed in this section’s overview so interpretive conflict has faces and voices, not only documents.

# User interface

## Overview

The UI should feel like a researcher’s toolkit, not a looter’s HUD. The interface must support three competing demands: staying out of the way during exploration, making inscriptions legible during inspection, and surfacing uncertainty in a way that invites thought rather than confusion.

## Exploration HUD

Default exploration UI is minimal: interaction prompts, optional objective reminders, equipment state, and an unobtrusive journal access cue. Strong environmental framing is more valuable than a screen full of meters.

## Journal, lexicon, and evidence screens

The journal is the main deep interface. It contains inscription captures, object records, term hypotheses, confidence tags, unresolved questions, map notes, and cross-links to earlier finds. It must let the player navigate by site, term, object type, and narrative thread. The journal should preserve the difference between what Tera observed and what she currently believes.

## Workstation and research modules

The workstation (institute desk and terminals) should support ritual, oral, and cultural comparison—not only hard archive work. Capabilities should include:

- Comparing ritual phrases to inscriptional phrases.
- Mapping sacred routes to older civic or funerary geographies.
- Reviewing archived oral fragments and folk recordings.
- Tracing shifts in meaning between monumental register, later vernacular, and present ritual speech.
- Comparing institute translations with descendant usage.

### Oral and Ritual Analysis Module (suggested)

Allows Tera to compare recorded phrases, prayers, mourning chants, place-name variants, taboo speech, and ritual formulae. The module must **not** produce automatic conclusions; it should help the player see patterns between living practice and ancient language and leave interpretive responsibility in the player’s hands.

# Tools and defensive options

## Overview

Combat is not the spine of this game. Tera carries field tools and limited defensive options suitable for dangerous ruins and a war-adjacent region, but there is no weapon progression fantasy.

**Field lamp / scanner** supports inspection, route finding, and reading worn surfaces; it may allow different light angles or spectral modes for inscription legibility. The **journal / capture device** records text, objects, and evidence and is the core progression device. A **sample kit** adds optional depth for material context, dating clues, and residue study without simulating full archaeology. **Climbing gear** supports traversal and should be used sparingly to unlock routes in authored places. An **emergency deterrent** is last-ditch defense against wildlife or harassment: non-central, low fantasy, not a combat upgrade ladder.

# Musical scores and sound effects

## Overview

The score should be restrained, textural, and patient. Audio must support reading, memory, and apprehension. Silence and environmental sound are part of the composition, not an absence of design.

## Audio delivery

Ship as standard **digital game audio** (streaming or compressed assets), with location-aware layering and narrative cues—not legacy optical “Red Book” constraints.

## Spatial (3D) audio

Use spatial audio for wind through chambers, distant machinery, overflights, falling debris, voiced lines in space, and ritual acoustics. Sound should help the player read chamber size and route direction without becoming a crude sonar game.

## Sound design

Key sound pillars: dry stone contact, fabric and gear movement, UI paper-and-device tactility, subtle colonial machinery hum, archival room tone, and acoustically distinct site interiors. Wartime sound should usually be distant and invasive rather than constant.

# Single-player game

## Overview

The single-player experience is a steadily tightening loop of exploration, archival reconstruction, translation, and interpretive realization. The player begins with uncertainty and marginality. By the end, Tera holds evidence and readings that could reshape how living communities understand their own continuity—not as a simple “correction” of religion, but as a dangerous clarification of layered history.

## Core loop

- Explore a site and find text, objects, routes, and contradictions.
- Capture evidence and assign initial meanings.
- Return to the institute and compare findings against old notes.
- Revise hypotheses, unlock new lines of travel, and deepen the historical picture.
- Deal with growing scrutiny from institutions, devotees, scholars, and neighbors—and the consequences of knowing too much in a time when identity narratives are already under strain.

## Current vertical slice target

The **current vertical slice** is narrower than the full game loop above. Its purpose is to prove the **field fantasy** and the **translation gameplay** before the institute and comparison layers are added.

### Slice scope

- One playable sacred field site: **Contact Shrine / Memorial Court**.
- Tera **stumbles across** the site rather than arriving through a formal institute mission.
- The primary showcase is a **Heaven's Vault-like translation loop** built around contextual guessing, repeated symbols, and provisional meaning.
- The slice should touch the major **field systems**: traversal, inspection, inscription reading, hypothesis entry, and notebook capture.

### Explicitly deferred to the next slice

- The institute hub.
- Workstation comparison.
- Revisits with stronger readings.
- Archive cross-reference and oral comparison.
- Major revelations about living continuity.
- Ethical disclosure and ending branches.

### Narrative target

The slice should end with only a modest conclusion: **this place is clearly linked to an ancient past, and its writing can be meaningfully approached through context**. It should not yet reveal that living tradition preserves that past in transformed form.

### Translation target

The slice should support a small curated vocabulary and let the player:

- inspect inscriptions and symbolic objects in-world,
- assign provisional meanings,
- revise those meanings as more spatial and material context appears,
- see the difference between **observed text** and **current hypothesis**,
- and leave the level wanting to continue the language puzzle.

The system must not auto-solve the site's inscriptions or present a single “correct answer” screen in this slice.

## Progression model

Progression is knowledge-first. The player does not mainly gain power through damage output, inventory rarity, or crafting level. They gain power by being less wrong about the world—and by seeing more clearly how ancient function, living belief, and colonial mediation have diverged.

# Story

## Premise and narrative frame

The game takes place during a period of regional war and social instability, but the immediate pressure on Tera’s work is not primarily military or legal. It is interpretive. Tera begins by studying what official scholarship treats as the remains of an ancient human civilization with little meaningful continuity to the present. As she investigates multiple sites, she finds evidence that living descendant communities preserve real links to the ruins through ritual language, sacred geography, inherited taboo, oral fragments, and transformed cultural practice.

The danger of her discoveries lies in the fact that the descendants’ current understanding of who they are is neither simply false nor simply unchanged. It is a survival structure, shaped by collapse, oral compression, assimilation, educational suppression, and colonial reinterpretation. Tera’s research threatens not only old scholarship, but living frameworks of religious meaning and communal identity.

The background war sharpens these pressures by making identity, belonging, and symbolic heritage more volatile, but it is not the sole or even primary source of tension.

## Narrative arc

**Beginning.** Tera starts with accepted scholarship and some excitement about uncovering an ancient human civilization whose relationship to living communities appears distant or broken. In the current vertical slice, this is framed much more simply: she has field curiosity, minimal prior context, and a chance encounter with a site that feels older and stranger than expected.

**Middle.** She begins to connect inscriptions, artifacts, oral fragments, and sacred geography. Evidence suggests that living traditions preserve continuity, but in altered form. What seemed like “pure religion” or “mere folklore” starts to look like compressed history, transformed law, or ritualized memory.

**Late.** Tera realizes the danger is not merely academic. Her work may unsettle core communal beliefs, sacred authority, and inherited identity structures. She must decide how to interpret, frame, and disclose what she finds.

**Ending.** Endings should turn on what Tera concludes, how confidently she speaks, what she reveals, to whom, and when, and whether she treats truth as public correction, private preservation, collaborative reinterpretation, or dangerous silence.

## Core myth / sacred narrative placeholder

The current descendant tradition should include at least one central narrative, taboo, or sacred term that Tera’s work gradually complicates. This should not be a simple matter of proving the belief false. Instead, the game should reveal that the present form of the narrative is historically layered: preserving genuine continuity while also reflecting collapse, adaptation, and colonial reinterpretation.

Examples might include: a sacred separation story that began as social fracture; a purity term that originally meant kin-bond or obligation; a pilgrimage route that once served civic or funerary functions; a silence taboo that emerged from periods of persecution or forced schooling. This gives the whole game a focal nerve.

For the **current sacred-site slice**, this remains mostly background material. The player may notice that the site is still or was recently treated as sacred, but the slice should stop short of confirming what present-day people believe about it or how that belief relates to the ancient past.

# Hours of gameplay

A realistic target for a premium first release is 8 to 12 hours for the main path, with additional optional journal completion, cross-site inference work, and alternate evidence handling adding replay or completionist depth. A shorter, denser experience is preferable to a bloated one full of repeated corridors and diluted discoveries.

# Victory conditions

The player “wins” by completing Tera’s core interpretive arc: a working reconstruction of how ancient institutions, language registers, and material life relate to **living** ritual and communal narrative—not a tribunal on “rightful claim,” faction legitimacy, or war resolution through historical proof.

Endings should emphasize **ethical disclosure**, **interpretive responsibility**, **communal consequences**, and **preservation versus exposure**. Branching or tonal outcomes can ask whether Tera becomes a corrective scholar, a careful custodian, a scandalous destabilizer, or a collaborator in a new synthesis—without treating historical accuracy as automatically liberating or reducing descendant identity to a simple ownership claim over the past.

# Multiplayer

**Not planned** for initial release: one player, no servers, no online requirement for the shipped game.

**Accessibility and controls** (remapping, subtitles, UI scaling, optional guidance) matter far more than multiplayer-style customization.

Storefront listing, marketing, and platform services are **out of scope for this document**; treat them as a separate production track once the core game exists.

# Persistence

The world is not massively persistent in the online sense, but the single-player world is strongly stateful. Site states, route access, archive discovery, term confidence, publication flags, and object handling should all persist reliably.

# Saving and loading

Use frequent autosaves at safe transitions and manual save slots from the institute and site rest points. Saving must preserve lexicon state, journal structure, site interaction states, story flags, and accessibility settings. Under no circumstances should the game wipe translation knowledge as punishment; that would undermine the whole fantasy.

# Character rendering

## Overview

Tera should read clearly at gameplay distance and hold up in close inspection moments. Character rendering goals are believable materials, strong silhouette, expressive idles, and fieldwear that communicates her role without turning her into a tactical-action cliché.

## Model and cast scope

Target one high-quality player model with a modest outfit variation system at most. Additional major characters should appear in limited numbers but with enough visual distinction to feel like real people rather than menu abstractions.

## Animation priorities

Animation emphasis should go to locomotion, inspection, note-taking, handling artifacts, climbing, cautious balance, and situational body language. If a performance budget forces choices, cut flourish before cutting readability.

# World editing

## Overview

World editing for development should prioritize iteration speed on clues, texts, and route states. The design is too content-sensitive to tolerate hard-coded everything. At minimum, the project needs editable content definitions for inscriptions, object metadata, translation groups, site dependencies, and archive records.

## Inscription authoring

A custom inscription authoring workflow should let designers define glyph groups, known tags, source site, physical context, linked iconography, and intended teaching function without touching scene scripts directly.

## Debug and validation

A debug journal and translation viewer should allow rapid testing of when terms unlock, how contradictory evidence is surfaced, and whether a site can be solved too early through accidental clue order.

# Production and risk

## Overview

Scope discipline, major risks, and mitigations that do not fit neatly elsewhere.

**Over-scope:** high-fidelity art and multi-site authorship can balloon quickly. Mitigate by shipping a vertical slice with one institute space and one major site before committing to the full site ladder. **UI complexity:** the journal and translation surface can overwhelm players. Prototype the journal early and prove navigation, comparison, and readability before scaling content. **Traversal drift:** movement systems can sprawl into a separate action game. Restrict verbs to those that support site readability and authored route design. **Story didacticism:** politically and devotionally charged archaeology can turn preachy or colonially smug. Let evidence, contradiction, and character stakes lead; avoid one-note faction morality and avoid framing living belief as only obstacle to “smart” truth. **Engine churn:** mid-production upgrades destabilize tools. Pick a stable Godot 4.6 branch target and upgrade only behind explicit review gates.

## Non-goals

- The game does not frame living tradition as mere superstition waiting to be corrected by scholarship.
- The game does not present historical truth as automatically emancipatory.
- The game does not reduce descendant identity to a simple ownership claim over the past.
- The game does not rely on a single “gotcha” reveal that disproves religion outright.

## Open design threads

- How descendant continuity is represented: one key community, several fragmented groups, or mostly linguistic survivals plus archival absence.
- How much of the war reaches the player physically: checkpoints and travel restrictions may suffice; direct combat sequences should stay rare unless deliberately expanded.
- Whether the late archive site includes living custodians, automated protective systems, or only the remains of a last concealment effort.
- How much ending branching the narrative allows without multiplying content beyond reason.

# Appendix A: Site progression

Sites are ordered so language lessons, historical lessons, and **ancient versus living meaning** compound. Each answers: ancient function, present meaning, divergence.

**1 — Sacred approach / memorial route (Contact Shrine / Memorial Court).** Language: formulaic ritual phrasing, titles, repeated names, sacred spatial markers. Ancient world: monumental approach, memorial, or processional infrastructure. Living descendants: active sacred geography and ritual reading of the route. Divergence: early hints that devotion preserves real continuity while compressing or shifting older roles—not that the living story is simply false.

**2 — Administrative-civic site later ritualized (Administrative Terrace).** Language: civic terms, office titles, formal records, assembly language. Ancient world: public administration, law, communal decision. Living descendants: site experienced primarily as holy ground or ritualized assembly memory. Divergence: civic functions ritualized or spiritually reframed; challenges a major cultural assumption without reducing it to cynicism.

**3 — Educational or contact-era site (School / Mission Ruins).** Language: hybrid texts, classroom materials, rewritten glosses, imposed vocabulary. Ancient world: training, record, or contact-era institutional language. Living descendants: broken educational continuity; ritual speech that survived outside formal schools. Divergence: shows suppression and reinterpretation as lived process, linking inscriptional register to present oral fragments.

**4 — Domestic / mixed continuity site (Domestic Quarter Ruins).** Language: domestic labels, repair marks, informal tags, vernacular alongside inscriptional echoes. Ancient world: household economies, maintenance, informal reuse. Living descendants: survival through custom, taboo, and home practice the archive misfiled. Divergence: strengthens oral and material continuity outside monumental spectacle.

**5 — Sealed archive / late ritual chamber (Late Archive Refuge).** Language: continuity records, private language use, concealed terms, preservation tags, late ritual overlays. Ancient world: archive, refuge, or controlled ritual closure. Living descendants: competing claims on secrecy, sanctity, and what may be spoken. Divergence: colonial filtering and adaptation in one place; forces Tera to confront whether disclosure is ethical and how to weigh communal harm against scholarly and public imperatives.

# Appendix B: Objects

**Inscribed wall surfaces** are core translation content and environmental context; treat art priority as very high. **Portable tablets and slates** carry concentrated text and comparative language evidence (high). **Ritual implements** ground sacred and legal overlap and, through wear and repair, can show **later sacralization** of older civic or domestic objects (medium-high). **Archive storage items** support cross-linking evidence and chronology (medium-high). **Domestic tools and vessels** teach daily-life vocabulary, hybrid forms, and continuity clues the institute underestimated (medium). **Colonial signage and textbooks** show rewriting and imposed meaning (high).

Artifact inspection complements translation: see **Artifact inspection** under Objects in *The physical world* for the full intent—objects as timelines of meaning, not only as static “lore pickups.”

# Appendix C: User interface

- Exploration HUD must remain minimal and screen-safe on both keyboard/mouse and controller.
- Inspection mode should preserve the object in context and allow rotating light, zoom, and note pinning.
- Journal navigation should support filters by site, term, evidence type, confidence level, and unresolved question.
- Accessibility options should include subtitles, background opacity, text scaling, controller remapping, reduced camera shake, and optional guidance cues.
- The player must always understand the difference between observed text, old institute translation, and Tera’s current hypothesis.

# Appendix D: Networking

Not applicable for initial release. Storefront and platform integrations can be planned separately when a ship candidate exists.

# Appendix E: Character rendering and animation

- Primary animation sets: idle, walk, jog, climb, balance, crouch inspection, object handling, notebook use, squeeze-through, cautious retreat, fatigue beats.
- Key body-language goal: Tera should look like a trained but not militarized field researcher.
- Outfit and gear should communicate utility, institutional neglect, and personal adaptation rather than glossy tactical fantasy.
- Facial performance matters mainly in close conversational and archival scenes; avoid overbuilding cinematic systems at the expense of exploration.

# Appendix F: Story and timeline

## Avalon colony historical timeline

**-260 to -235:** late strain for the native population. Numbers fall, major institutions weaken, inscriptional register diverges further from everyday speech, and some sacred or civic sites pass from active public use into memorial, custodial, or compressed ritual memory. **-230 to -205:** Avalon arrival and protectorate phase; colonists map sites and mistranslate institutions through Terran categories. **-205 to -160:** assimilation phase—schooling, administrative reclassification, language suppression, and selective elite co-option accelerate; the institute is founded. **-160 to -110:** managed memory era; the official narrative of a **culturally severed or “vanished” monumental past** hardens; sites are sealed, heritage-stripped of living context, or depoliticized and dissenting scholarship is buried. **-110 to -40:** colonial order fractures; uneven development, reform, backlash, and heritage politics return; the institute declines. **-40 to present:** road to war—resource and jurisdiction crises amplify identity and heritage conflict; Tera begins her work in the present.

## Narrative throughline

Tera starts by trying to finish an overlooked research problem framed as ancient and disconnected. She ends by understanding that the scholarship itself was part of the mechanism that **misclassified living continuity**—and that her translations and readings have devotional and communal weight, not only academic weight. Her arc moves from diligent researcher to someone who must own **interpretive responsibility**: still a scholar, but one who can no longer pretend that translation is neutral or that truth is always a gift to the communities it touches.
