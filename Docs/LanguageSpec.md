# Temple Delve Language Spec

This document is the working ruleset for the ancient language used in inscriptions and related translation systems. It is intentionally a **living specification**. The goal is to lock the structural rules first so vocabulary, inscriptions, and gameplay-facing translation systems stay coherent as the language grows toward a roughly 1000-word lexicon.

This version establishes:

- phonology,
- romanization,
- mora and script structure,
- phonotactics,
- grammar skeleton,
- register behavior,
- and constraints for future lexicon work.

It does **not** yet define the full lexicon.

---

## 1. Design goals

The language should feel:

- ancient but readable,
- systematic enough to support gameplay deduction,
- flexible enough to support both **civic** and **sacred** use,
- and structurally compatible with a **syllabic / moraic script** inspired by the current glyph studies.

It should support a **Heaven's Vault-like translation loop** in which players infer meaning from repetition, placement, and context rather than from a direct cipher or simple substitution alphabet.

---

## 2. Core structure

### Language type

- Mostly **agglutinative**
- A few simple **particles**
- No **articles**
- Pronouns are often **omitted** when context makes reference clear

### Basic syntax

- Default word order: **SOV**
- Modifiers typically come **before** the head they modify
- Postpositional / suffixal behavior is preferred over prepositions

### Script type

- **One glyph per mora**
- Dots mark **voicing**
- Syllable writing is primarily based on **CV morae**
- Final codas are restricted and written with dedicated mora signs

---

## 3. Phonology

## 3.1 Vowels

The language has **8 vowels**.

Romanized inventory:

- `a`
- `e`
- `i`
- `o`
- `u`
- `ä`
- `ï`
- `ë`

### Working pronunciation targets

These are practical pronunciation targets, not strict IPA law:

- `a` = open central / fronted open vowel
- `e` = mid front vowel
- `i` = high front vowel
- `o` = mid back rounded vowel
- `u` = high back rounded vowel
- `ä` = open central vowel distinct from `a`
- `ï` = high central or lax high front-central vowel
- `ë` = mid central vowel / schwa-like vowel

### Design note

The five-vowel core (`a e i o u`) should dominate common vocabulary. The marked vowels (`ä ï ë`) should appear often enough to matter, but not so often that the language becomes visually noisy or hard for players to track.

---

## 3.2 Consonants

The language has **15 consonants**.

Romanized inventory:

- `p`
- `t`
- `k`
- `s`
- `sh`
- `m`
- `n`
- `ng`
- `r`
- `l`
- `y`
- `w`
- `h`
- `b`
- `d`

### Special note on `g`

`g` is **not** a general onset consonant in the base language at this stage.

Instead:

- `g` is permitted as a **final coda**
- and may appear in script history as a voiced or derived form related to the `k` family

This keeps the consonant inventory at 15 while preserving the requested final `-g`.

---

## 4. Mora and phonotactics

## 4.1 Allowed syllable / mora shapes

The core mora pattern is:

- `V`
- `CV`

Allowed final codas:

- `-n`
- `-ng`
- `-g`

### Word-level shape

Typical words should be built from:

- `CV`
- `CV.CV`
- `CV.CV.CV`
- `CVN`
- `CV.CV.NG`
- `CV.CV.G`

Examples here are structural only, not lexicon entries.

### Disallowed or discouraged shapes

Unless later revisions explicitly permit them, avoid:

- onset clusters
- word-initial codas
- complex codas beyond `n / ng / g`
- dense consonant stacking

This keeps the language compatible with the moraic script and with gameplay readability.

---

## 4.2 Phonotactic tendencies

Recommended tendencies for future word creation:

- Common roots should favor open syllables
- Heavy use of `CV.CV` and `CV.CV.CV`
- Final `-n` should feel common and grammatical
- Final `-ng` should feel weightier, older, or more lexical
- Final `-g` should be rarer and more marked than `-n`

### Sound texture

The intended sound is **medium complexity**:

- clearer and more regular than a naturalistic highly eroded language,
- but less minimal than a pure five-vowel CV language,
- with enough variation to support sacred, civic, and formal registers.

## 4.3 Phonotactic matrix

The matrix below marks onset-plus-vowel combinations as:

- `L` = fully legal and ordinary
- `M` = legal but marked, archaic, or less common
- `X` = disallowed in the standard language

| Onset | a | e | i | o | u | ä | ï | ë |
|---|---|---|---|---|---|---|---|---|
| V-only | L | L | L | L | L | L | L | L |
| p | L | L | L | L | L | L | L | L |
| b | L | L | L | L | L | L | L | L |
| t | L | L | L | L | L | L | L | L |
| d | L | L | L | L | L | L | L | L |
| k | L | L | L | L | L | L | L | L |
| s | L | L | L | L | L | L | M | L |
| sh | L | L | L | L | L | L | M | L |
| m | L | L | L | L | L | L | L | L |
| n | L | L | L | L | L | L | L | L |
| ng | L | L | M | L | L | L | M | L |
| r | L | L | L | L | L | L | M | L |
| l | L | L | L | L | L | L | M | L |
| y | L | M | X | L | L | L | X | M |
| w | L | L | M | M | X | L | X | M |
| h | L | L | L | L | L | L | L | L |

### Matrix notes

- `y` does not combine with `i` or `ï` in the standard language because the glide-vowel sequence collapses historically.
- `w` does not combine with `u` and is rare before `o`; these sequences tend to merge or simplify in speech.
- `ng` as an onset is allowed, but front-vowel combinations are marked and should be uncommon outside older or sacred vocabulary.
- `sï`, `shï`, `rï`, `lï`, `ngi`, and `ngï` should be treated as unusual but available for lexical contrast when needed.

## 4.4 Legal mora table

The canonical legal mora inventory for the standard language is:

### Vowel morae

- `a`
- `e`
- `i`
- `o`
- `u`
- `ä`
- `ï`
- `ë`

### Fully productive CV series

- `pa pe pi po pu pä pï pë`
- `ba be bi bo bu bä bï bë`
- `ta te ti to tu tä tï të`
- `da de di do du dä dï dë`
- `ka ke ki ko ku kä kï kë`
- `sa se si so su sä së`
- `sha she shi sho shu shä shë`
- `ma me mi mo mu mä mï më`
- `na ne ni no nu nä nï në`
- `ra re ri ro ru rä rë`
- `la le li lo lu lä lë`
- `ha he hi ho hu hä hï hë`

### Restricted but legal CV series

- `sï`
- `shï`
- `rï`
- `lï`
- `nga nge ngo ngu ngä ngë`
- `ngi`
- `ngï`
- `ya ye yo yu yä yë`
- `wa we wi wo wä wë`

### Illegal standard-series morae

- `yi`
- `yï`
- `wu`
- `wï`

These may appear later only as:

- foreign spellings,
- deliberate archaisms,
- or scribal variants outside the standard language.

### Final coda morae

- `n`
- `ng`
- `g`

### Coda usage notes

- `n` is the most common final coda and is frequently grammatical.
- `ng` is lexical, weighty, and often older or more formal in tone.
- `g` is the rarest final coda and should be used sparingly, often where a term is old, compact, or heavily fossilized.

---

## 5. Romanization rules

Romanization is for design, tooling, and internal content creation. It is not necessarily the final player-facing scholarly transcription system.

### Conventions

- Use lowercase by default
- Use macrons only later if long vowels become phonemic; they are not assumed now
- Use `sh` as a digraph
- Use `ng` as a single consonant or final coda sequence depending on structure
- Use `ä ï ë` consistently instead of switching among multiple spellings

### Mora segmentation

When needed for tools or internal clarity, separate morae with periods:

- `ka.rï.na`
- `to.shë.ng`

Do not use hyphens for normal lexical segmentation unless marking morphology.

---

## 6. Script assumptions

The script is treated as an ancient **moraic syllabary** with strong family resemblance among glyphs.

## 6.1 Writing unit

One glyph corresponds to one mora:

- vowel-only morae
- consonant-vowel morae
- coda morae for final `n`, `ng`, and `g`

## 6.2 Dotting

Dots mark **voicing**.

At minimum:

- undotted glyph families represent the unvoiced or base series
- dotted glyph forms represent the voiced series where relevant

This is especially important for relationships such as:

- `p` / `b`
- `t` / `d`
- potentially historical `k` / derived `g`

## 6.3 Script-family logic

The script should be designed so that:

- each consonant family shares a recognizable structural core,
- vowel differences are handled through regular internal variation,
- and dotting is visually obvious but not overly decorative.

This is important for both language feel and gameplay legibility.

## 6.4 Register and orthography

The same script underlies both civic and sacred language, but sacred inscriptional practice may preserve:

- older spellings,
- conservative mora choices,
- more formal or fossilized forms,
- and less phonologically reduced word shapes.

---

## 7. Grammar skeleton

This section locks the broad grammar direction without fully specifying every ending yet.

## 7.1 Nouns

Nouns are expected to be:

- lexically simple at the root level,
- modified by suffixes,
- and interpretable by context rather than articles.

Articles do not exist.

Definiteness and specificity are inferred from:

- word order,
- discourse context,
- particles,
- or classifier-like constructions if added later.

## 7.2 Verbs

Verbs should favor agglutinative suffix chains.

The eventual verb complex should support:

- tense / time reference,
- aspect,
- mood,
- and possibly evidential or ritual marking later if needed.

For now, keep the system moderate in density, not maximal.

## 7.3 Case and relations

Grammatical relations should generally be marked through suffixes or postpositional elements rather than independent prepositions.

Early recommended categories for later development:

- subject / topic distinction
- direct object marking when clarity is needed
- locative
- directional / allative
- genitive / associative
- instrumental or means

## 7.4 Particles

The language should use a **small** set of particles for discourse-level functions such as:

- topic,
- contrast,
- quotation,
- question,
- emphasis,
- and clause-linking.

Particles should stay limited. The language should remain mostly suffix-driven.

## 7.5 Pronouns

Pronouns are allowed, but are often **omitted** when context is sufficient.

This is especially appropriate for:

- monumental inscriptions,
- ritual formulae,
- formal legal language,
- and terse environmental text.

## 7.6 Case system

The language uses a moderate case system built primarily through suffixes.

### Core cases

| Case | Suffix | Core use |
|---|---|---|
| Absolutive | `-0` | unmarked citation form; subject of intransitives; default noun form |
| Genitive / Associative | `-na` | possession, belonging, association, "of" |
| Accusative / Patient | `-ta` | direct object; affected patient when needed for clarity |
| Dative / Allative | `-mu` | to, toward, for |
| Locative | `-ki` | in, at, on |
| Ablative / Source | `-ri` | from, out of, away from |
| Instrumental / Comitative | `-de` | by means of, with |
| Essive / Role | `-shë` | as, in the role of, in the state of |

### Case notes

- The **absolutive** is intentionally unmarked to keep inscriptional noun phrases compact.
- The **genitive** should be very common in civic and sacred inscriptions alike.
- The **essive** is especially useful for ritual and administrative statements of identity or office.
- Topic and contrast are handled by particles, not by case suffixes.

### Ordering

When multiple noun suffixes are needed later, the expected order is:

`noun root -> number / classifier if any -> case -> discourse particle`

## 7.7 Verb system

Verbs are agglutinative and do not require subject agreement.

### Default verb template

`verb root -> derivation -> aspect -> tense / mood -> clause particle`

Not every slot is required in every verb.

### Derivational slots

| Function | Suffix | Use |
|---|---|---|
| Causative | `-ka` | cause or make do |
| Applicative / Benefactive | `-mu` | do for, do toward, add beneficiary or goal |
| Middle / Reflexive | `-si` | self-directed, internally affected, ritualized self-action |
| Stative / Resultative | `-ngë` | become in a state, remain in a state |

### Aspect slots

| Aspect | Suffix | Use |
|---|---|---|
| Perfective | `-ti` | bounded event, completed act |
| Imperfective | `-ra` | ongoing, unfolding, descriptive |
| Habitual | `-na` | repeated, customary, general truth |
| Inceptive | `-ha` | begin to, come to do |

### Tense / mood slots

| Tense / mood | Suffix | Use |
|---|---|---|
| Nonpast | `-0` | default present / gnomic / immediate future |
| Past | `-i` | past event or completed prior action |
| Future / Intentive | `-u` | expected or intended action |
| Irrealis / Subjunctive | `-e` | possible, desired, hypothetical, subordinate |
| Imperative | `-a` | command, instruction, ritual injunction |

### Verb notes

- The language relies on **aspect** more heavily than on a large tense inventory.
- Sacred language is expected to preserve more habitual, stative, and imperative formulas.
- Civic language is expected to favor clearer perfective and nonpast use.
- Negative marking is better handled by a particle at this stage than by a dedicated verbal suffix.

## 7.8 Particle inventory

Particles are intentionally few and high-value.

| Particle | Function | Notes |
|---|---|---|
| `wa` | topic marker | marks discourse topic; often omitted in terse inscriptions |
| `li` | contrastive marker | "as for", contrast, opposition |
| `he` | interrogative particle | clause-final question marker |
| `ya` | quotative particle | marks speech, naming, citation, inscriptional saying |
| `më` | focus / emphasis | highlights a key term or contrastive focus |
| `no` | additive / also | also, too, in addition |
| `sha` | subordinator | when, because, as, that-in-clause-linking use |
| `ke` | conditional particle | if, in the event that |
| `ho` | vocative / address particle | formal address; more common in sacred language |
| `ti` | negation particle | simple clause negation; placed before the verb complex by default |

### Particle notes

- `ti` as a particle and `-ti` as perfective are intentionally distinct by placement.
- `ya` will be useful in inscriptional formulae and name statements.
- `wa`, `li`, and `më` provide most of the discourse contrast the language needs without requiring a large determiner system.

---

## 8. Registers

The language must support at least two major registers:

- **Civic**
- **Sacred**

They are not separate languages. They are two historically related registers of the same language.

## 8.1 Civic register

Civic language should feel:

- practical,
- administrative,
- legal,
- public-facing,
- and relatively direct.

Traits:

- clearer syntax
- less metaphor
- more functional vocabulary
- more productive everyday morphology

Likely domains:

- route markers
- decrees
- names of offices
- public notices
- processional instructions
- boundary or ownership marks

## 8.2 Sacred register

Sacred language should feel:

- older,
- more ceremonial,
- more conservative,
- and somewhat less transparent.

Traits:

- archaic vocabulary
- fossilized endings
- formulaic phrasing
- elevated metaphor
- preserved older semantic distinctions

Likely domains:

- liturgy
- memorial language
- offerings
- invocation formulae
- sanctified names and titles

## 8.3 Register relationship

The sacred register should preserve older layers of meaning that the civic register may simplify, repurpose, or abandon.

This is crucial for the broader game:

- civic language can help the player build structure,
- sacred language can preserve deeper or older meanings,
- and the tension between them can become a major translation mechanic later.

---

## 9. Lexicon-building rules

These rules exist to keep the eventual ~1000-word lexicon coherent.

## 9.1 Root shape recommendations

Preferred root shapes:

- `CV`
- `CV.CV`
- `CV.CV.CV`
- `CVN`

Less common but valid:

- `CV.NG`
- `CV.G`
- `CV.CV.N`

Avoid making too many roots feel identical in rhythm or vowel profile.

## 9.2 Semantic layering

When building roots, prefer semantic families that can support:

- architecture
- ritual
- administration
- kinship
- motion / route
- stone / material culture
- memory / name / witness
- sky / height / orientation

This will support the planned site ladder and translation gameplay.

## 9.3 Register allocation

When a concept exists in both civic and sacred usage, decide whether:

- both registers share the same root,
- one uses an older lexical root,
- or the sacred register preserves a conservative form while civic speech innovates.

This should be decided deliberately, not ad hoc.

---

## 10. Constraints for content and gameplay

Because this language is intended for translation gameplay:

- roots must recur in meaningful contexts,
- grammar must be learnable through pattern exposure,
- sacred vs civic differences must be systematic enough to notice,
- and inscriptions should be authorable from reusable lexical and morphological pieces.

Do not build the language as a pure novelty artifact. Build it as a **playable interpretive system**.

---

## 11. What is locked in this version

Locked:

- 8 vowels: `a e i o u ä ï ë`
- 15 consonants: `p t k s sh m n ng r l y w h b d`
- no general onset `g`
- syllable structure centered on `V` and `CV`
- final codas limited to `n`, `ng`, `g`
- SOV default order
- mostly agglutinative grammar
- small particle inventory
- no articles
- pronoun omission common
- one glyph per mora
- dotting used for voicing
- civic and sacred registers as related forms of one language

Not yet locked:

- full case inventory
- verb suffix inventory
- particle inventory
- honorific system
- final player-facing transcription conventions
- semantic root list
- the actual 1000-word lexicon

---

## 12. Next additions planned

The next expansions to this document should be:

1. full phonotactic matrix by consonant and vowel
2. initial morphology inventory
3. particle list
4. register-difference rules in more detail
5. semantic domains for the first 200 roots
6. starter lexicon and inscription authoring conventions

This document should be updated incrementally as those sections are decided.
