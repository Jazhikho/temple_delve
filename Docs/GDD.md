**Temple Delve**

*A 3D archaeological translation adventure set on an Avalon colony world.*

## Project snapshot

**Genre** is single-player 3D exploration, archaeological mystery, and language-driven deduction. **Player character** is Tera, a graduate student and field researcher. **Technology** is Godot 4.6 .NET, desktop-first with Windows as the primary target. **Visual target** is high-quality AA-style presentation: strong materials, atmospheric lighting, authored ruins, and disciplined scope. **Core promise** is to translate a suppressed language, reconstruct a buried history, and uncover why the present war is repeating the past.

Design intent: build a visually impressive but scope-conscious game around authored ruins, contextual translation, and a politically charged historical mystery. The production target is not AAA scale: a premium-feeling indie project that wins through craft, atmosphere, and systemic coherence rather than sheer volume.

This draft follows a classic long-form GDD outline (section order and depth inspired by traditional PC game design documents) narrowed to a modern single-player exploration game.

# Table of contents

- [Table of contents](#table-of-contents)
- [Design history](#design-history)
- [Game overview](#game-overview)
  - [Philosophy](#philosophy)
  - [Common questions](#common-questions)
- [Feature set](#feature-set)
  - [General features](#general-features)
  - [Multiplayer features](#multiplayer-features)
  - [Editor](#editor)
  - [Gameplay](#gameplay)
- [The game world](#the-game-world)
  - [Overview](#overview)
  - [World Feature 1: A colony built on selective memory](#world-feature-1-a-colony-built-on-selective-memory)
  - [World Feature 2: War as a present-day pressure system](#world-feature-2-war-as-a-present-day-pressure-system)
  - [World Feature 3: One coherent region, several major sites](#world-feature-3-one-coherent-region-several-major-sites)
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

This document translates the project from a strong thematic pitch into a production-facing design. The current version consolidates the project pillars, Avalon colonial history, the assimilation-and-rewriting premise, the archaeological site ladder, and technical assumptions needed to keep the game visually strong without a death-march scope.

**Document versions:** **1.00** (current draft) is the first complete GDD: pillars, story frame, site progression, translation systems, and a realistic Godot 4.6 .NET production plan. **1.10** (planned) follows vertical-slice review—tighten traversal verbs, formalize translation UI, decide final site count, and cut anything not proven in the slice. **2.00** (planned) is the content-complete production draft: final narrative beats, authored lexicon spec, asset list, full UI flows, and milestone budgets.

# Game overview

## Philosophy

**Translation is gameplay.** The player does not solve puzzles and then read lore as a reward. Reading, mistranslating, revising, and contextualizing are the central verbs of progression. **The past is politically alive.** Ancient sites matter because their records bear directly on the present war, territorial legitimacy, and the colony’s founding myths. **High fidelity through disciplined scope** means good graphics, strong atmosphere, and authored spaces within a controlled footprint: one hub, a small number of major sites, and no combat-heavy feature sprawl.

## Common questions

**What is the game?** Temple Delve is a single-player 3D archaeological exploration game about translating a suppressed language, reconstructing a buried human history, and learning why that history still matters during a present-day war. **Why create it?** The design targets a fantasy rarely served well: being an archaeologist-detective whose interpretation of the past materially changes what can be understood and done in the present. **Where does it take place?** On an Avalon colony world whose official history claims a native human branch dwindled and vanished, when in fact it was assimilated, renamed, and written over across roughly the last two centuries. **What do I control?** Tera, a grad student with field mobility, research tools, a neglected institute archive, and just enough institutional standing to get into trouble. **How many characters?** One fixed protagonist; expression comes from investigation style, translation choices, optional evidence gathering, and how politically sensitive discoveries are handled. **What is the main focus?** Exploration, close inspection, hypothesis building, journal work, contextual translation, site-to-site historical reconstruction, and deciding what truth can safely be made public. **What is different?** Many archaeological games flatten language into collectibles or history into loot; here, mistranslation, archival bias, and living political consequence are the core of play.

# Feature set

## General features

- Authored 3D temple and ruin spaces with strong architectural identity and readable environmental storytelling.
- A contextual translation system built around speculation, confidence, revision, and cross-site comparison.
- Institute hub loop for archive review, lexicon work, artifact comparison, and new lead generation.
- A historical mystery tied directly to present-day wartime politics rather than isolated ancient lore.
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
- Return to earlier spaces with new knowledge and uncover functions, instructions, warnings, and political meaning missed before.
- Manage light logistical pressure from travel, access, and wartime conditions without turning the game into a survival spreadsheet.
- Decide what evidence to publish, whom to trust, and when recovering truth may heal or inflame the colony’s conflict.

# The game world

## Overview

The game takes place on an Avalon colony world whose official civic identity is Terran and modern, but whose landscapes, place names, and ruins preserve the memory of a native human branch that was not fully extinguished so much as absorbed and administratively erased. The world should feel lived in, politically strained, and historically layered. The player is not wandering a fantasy vacuum. Every site exists in relation to roads, settlements, checkpoint logic, archive policy, or local memory.

## World Feature 1: A colony built on selective memory

Avalon settlement arrived during a late period of strain for the native population. Through treaties, schooling, custodial governance, and selective preservation, colonists gradually reclassified a living people as a fading precursor culture. This lets every ruin serve two roles at once: ancient space and evidence scene.

## World Feature 2: War as a present-day pressure system

The war is not decorative ambience. It disrupts travel, scrambles priorities, militarizes certain zones, and makes historical findings politically dangerous. It should begin as background friction and become one of the main reasons Tera’s work matters.

## World Feature 3: One coherent region, several major sites

Rather than a giant open world, the game uses one coherent region with an institute hub, connective travel corridors, nearby settlements, and a limited set of major archaeological destinations. This keeps the world dense, readable, and art-feasible.

# The physical world

## Overview

The physical world is designed for on-foot interpretation. Verticality matters because inscriptions sit above eye level, under collapsed beams, along ceremonial ascent paths, and behind infrastructural barriers. Spaces should create moments of stillness for reading, punctuated by traversal tension and environmental risk.

## Key locations

**The Institute** is the hub for archive review, lexicon work, object comparison, and mission planning. Visually it should feel dusty but beautiful: stacks, micro-archives, half-functioning terminals, improvised research benches, and older colony architecture. **Contact Shrine / Memorial Court** is the first major site: it teaches language patterning, ritual repetition, and the first strong hint that official history is wrong. Read as stonework and alloy additions, with later colonial interventions visible on older sacred geometry. **Administrative Terrace** reveals civic records, offices, maps, and terms that were later mistranslated as primitive titles. Visually, layered public architecture with plaques, reliefs, archive niches, and processional routes. **Frontier Watch Complex** connects ancient conflict management and logistics to present-day military anxieties: defensive lines, supply markings, long sight lines, weathering, damaged transit infrastructure. **School / Mission Ruins** show educational suppression, translation violence, and assimilation through curriculum and reclassification—hybrid colonial and native forms, domestic remnants, classrooms, storage, rewritten wall texts. **Late Archive Refuge** is the endgame site: strongest evidence for continuity, erasure, and the colony’s false extinction narrative, expressed as sealed chambers, layered inscriptions, preservation measures, and intimate traces of withdrawal and concealment.

## Travel

Travel has two scales. Strategic movement between the institute and field sites is handled through a region map and authored transit beats, allowing war conditions, permits, escorts, and blocked routes to alter access without demanding full vehicle simulation. Local traversal at each site is entirely embodied and on foot.

## Scale

Each major site should feel large enough to support layered reading and return visits, but small enough to be arted and lit to a high standard. A practical target is 20 to 45 minutes for first-pass exploration per major site, with later revisits adding another 10 to 20 minutes of new understanding.

## Objects

Objects are clues, not junk. Field-useful objects include tablets, domestic vessels, tagging markers, ritual implements, wall fragments, maps, school slates, seals, storage labels, memorial offerings, and colonial documentation overlays. Every class of object should earn inspection through either linguistic value, contextual value, or historical contradiction.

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
- Trigger new access, new archival reveals, or new pressure from wartime actors.

## Site ladder

The site order should progress from ritual ambiguity to civic clarity to direct political danger. Early spaces teach the player how to read context. Midgame spaces force revisions of official colony history. Late spaces reveal that the extinction narrative was constructed and that descendant continuity still shapes the present war.

# Game characters

## Overview

Temple Delve is character-driven without being party-driven. Tera is the playable center; other characters matter through correspondence, field meetings, gatekeeping, archival legacy, and competing claims on evidence.

## Creating a character

There is no character creator for the player avatar. Tera is a fixed protagonist with authored animation, silhouette, and narrative role. Customization should instead focus on accessibility, control schemes, UI density, subtitle behavior, and optional journal organization modes.

## Enemies and monsters

There are no fantasy monsters required for the core experience. Opposition comes from unstable architecture, environmental hazards, scavengers, soldiers, bureaucratic obstruction, looters, and people who would prefer some histories remain unread. Rare wildlife or automated relic hazards are possible, but they should support setting texture, not hijack the genre.

**Tera** is the playable protagonist: a graduate student whose persistence, observational skill, and willingness to question bad scholarship drive the whole game. An **institute predecessor scholar** is dead, missing, or institutionally buried; their notes form a ghostly dialogue across time and a key path to uncovering archival dishonesty. The **institute administrator / caretaker** keeps the place barely alive, acts as logistical gatekeeper, and embodies the institution’s exhausted conscience. A **wartime official / permit authority** controls access, applies pressure, and shows how quickly scholarship becomes suspicious in wartime. A **descendant community contact** embodies living continuity without collapsing into a single “true heir” figure, offering counter-memory and stakes.

# User interface

## Overview

The UI should feel like a researcher’s toolkit, not a looter’s HUD. The interface must support three competing demands: staying out of the way during exploration, making inscriptions legible during inspection, and surfacing uncertainty in a way that invites thought rather than confusion.

## Exploration HUD

Default exploration UI is minimal: interaction prompts, optional objective reminders, equipment state, and an unobtrusive journal access cue. Strong environmental framing is more valuable than a screen full of meters.

## Journal, lexicon, and evidence screens

The journal is the main deep interface. It contains inscription captures, object records, term hypotheses, confidence tags, unresolved questions, map notes, and cross-links to earlier finds. It must let the player navigate by site, term, object type, and narrative thread. The journal should preserve the difference between what Tera observed and what she currently believes.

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

The single-player experience is a steadily tightening loop of exploration, archival reconstruction, translation, and political realization. The player begins with uncertainty and marginality. By the end, Tera holds evidence that could materially reshape the colony’s understanding of itself.

## Core loop

- Explore a site and find text, objects, routes, and contradictions.
- Capture evidence and assign initial meanings.
- Return to the institute and compare findings against old notes.
- Revise hypotheses, unlock new lines of travel, and deepen the historical picture.
- Deal with growing wartime scrutiny and the consequences of knowing too much.

## Progression model

Progression is knowledge-first. The player does not mainly gain power through damage output, inventory rarity, or crafting level. They gain power by being less wrong about the world.

# Story

Temple Delve follows Tera, a graduate student attached to a nearly forgotten institute on an Avalon colony world at war. She begins what appears to be a modest archaeological project concerning a supposedly extinct native human branch. Through a sequence of ruins and archival discoveries, she learns that extinction was the language of administration, not the plain truth. The native population was dwindling at contact, but Terran authorities consolidated control through education, reclassification, selective preservation, and historical reframing. Tera’s translations reveal that the colony’s official story, and therefore part of the current war’s ideological foundation, rests on mistranslation and erasure. The late game turns on what she does with that truth.

# Hours of gameplay

A realistic target for a premium first release is 8 to 12 hours for the main path, with additional optional journal completion, cross-site inference work, and alternate evidence handling adding replay or completionist depth. A shorter, denser experience is preferable to a bloated one full of repeated corridors and diluted discoveries.

# Victory conditions

The player “wins” by completing Tera’s core reconstruction: identifying the real nature of the native branch’s continuity, understanding the mechanics of its assimilation and historical rewriting, and making a consequential decision about publication, suppression, staged release, or entrusted transfer of evidence. The ending state should reflect not only what was found, but how responsibly and convincingly it was assembled.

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

**Over-scope:** high-fidelity art and multi-site authorship can balloon quickly. Mitigate by shipping a vertical slice with one institute space and one major site before committing to the full site ladder. **UI complexity:** the journal and translation surface can overwhelm players. Prototype the journal early and prove navigation, comparison, and readability before scaling content. **Traversal drift:** movement systems can sprawl into a separate action game. Restrict verbs to those that support site readability and authored route design. **Story didacticism:** politically charged archaeology can turn preachy. Let evidence, contradiction, and character stakes lead; avoid one-note faction morality. **Engine churn:** mid-production upgrades destabilize tools. Pick a stable Godot 4.6 branch target and upgrade only behind explicit review gates.

## Open design threads

- How descendant continuity is represented: one key community, several fragmented groups, or mostly linguistic survivals plus archival absence.
- How much of the war reaches the player physically: checkpoints and travel restrictions may suffice; direct combat sequences should stay rare unless deliberately expanded.
- Whether the late archive site includes living custodians, automated protective systems, or only the remains of a last concealment effort.
- How much ending branching the narrative allows without multiplying content beyond reason.

# Appendix A: Site progression

Sites are ordered so language lessons, historical lessons, and present-day relevance compound.

**1 — Contact Shrine / Memorial Court.** Language: formulaic ritual phrasing, titles, repeated names, sacred spatial markers. History: the native branch had complex public memory practices and was not culturally primitive. Today: modern commemorative myths flatten earlier institutions.

**2 — Administrative Terrace.** Language: civic terms, office titles, territorial markers, formal records. History: terms once translated as “tribal” were administrative and legal. Today: border and legitimacy narratives may rest on bad translations.

**3 — Frontier Watch Complex.** Language: command language, logistics markings, emergency decrees. History: ancient crisis management and frontier fracture echo the current war. Today: precedent for how civil fracture was escalated and narrated.

**4 — School / Mission Ruins.** Language: hybrid texts, classroom materials, rewritten glosses, imposed vocabulary. History: assimilation and educational suppression were deliberate. Today: ties cultural erasure to present identity conflict.

**5 — Late Archive Refuge.** Language: continuity records, private language use, concealed terms, preservation tags. History: the extinction narrative was politically produced; descendants remained. Today: shows why the war rests partly on false colonial memory.

# Appendix B: Objects

**Inscribed wall surfaces** are core translation content and environmental context; treat art priority as very high. **Portable tablets and slates** carry concentrated text and comparative language evidence (high). **Ritual implements** ground sacred and legal overlap (medium-high). **Archive storage items** support cross-linking evidence and chronology (medium-high). **Domestic tools and vessels** teach daily-life vocabulary and continuity clues (medium). **Colonial signage and textbooks** show rewriting and imposed meaning (high).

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

**-260 to -235:** late native decline. Population falls, major institutions weaken, and some sacred or civic sites pass from active use into memorial or custodial use. **-230 to -205:** Avalon arrival and protectorate phase; colonists map sites and mistranslate institutions through Terran categories. **-205 to -160:** assimilation phase—schooling, administrative reclassification, language suppression, and selective elite co-option accelerate; the institute is founded. **-160 to -110:** managed memory era; the official “vanishing people” narrative hardens; sites are sealed, removed, or depoliticized and dissenting scholarship is buried. **-110 to -40:** colonial order fractures; uneven development, reform, backlash, and heritage politics return; the institute declines. **-40 to present:** road to war—resource and jurisdiction crises turn heritage into a proxy battlefield; cultural restoration becomes politically explosive; Tera begins her work in the present.

## Narrative throughline

Tera starts by trying to finish an overlooked research problem. She ends by understanding that the scholarship itself was part of the mechanism of erasure. Her central arc is from diligent researcher to corrective witness: still a scholar, but one who can no longer pretend that translation is neutral.
