# NEON HORIZON: ISTANBUL 2077
## MASTER GAME DESIGN DOCUMENT
**Version:** 3.3 — Unity Edition (upgraded from v3.2, 25 December 2026)  
**Setting:** Istanbul, 2077  
**Genre:** Open-World Cyberpunk Action RPG  
**Engine:** Unity 6 (URP)  
**Target Platforms:** Windows PC first; PlayStation 5 and Xbox Series X/S later  
**Performance Target:** Stable 60 FPS at 1080p on an RTX 2060 (6 GB)  
**Camera:** First-Person  
**Main Story Target:** 12–15 hours in the first release; 32–38 hours is the full vision  
**Side Content Target:** 10+ hours in the first release; 20+ hours is the full vision  
**Status:** Current master document. New rules marked **[3.3]** are first versions, to be tuned by playing. Section 24 lists every change.

---

# TABLE OF CONTENTS

1. Project Identity and Design Philosophy
2. Game World and Istanbul 2077
3. Districts and Map Structure
4. Corporations and Power Dynamics
5. Characters and Relationships
6. Main Story and Chronological Flow
7. Main Mission Chain
8. Side Missions and Police Missions
9. Mission Connections and Choice System
10. Five Main Endings
11. Core Gameplay Loop
12. Player Skills and Progression
13. Hacking, Blue Echo, and SEY-7
14. Vehicles, Boats, and Maritime Gameplay
15. Equipment, Inventory, and Economy
16. Combat, Stealth, and Environmental Interaction
17. NPC, Dialogue, and Relationship Systems
18. Audio, Music, and Visual Design
19. Technical Infrastructure and Unity
20. Vertical Slice: Tuzla Transfer — Manifest Zero
21. Production Plan and Priorities
22. Design Status and Open Topics
23. Existing Game Content, Adapted
24. Changes from v3.2

---

# 1. PROJECT IDENTITY AND DESIGN PHILOSOPHY

## 1.1. Game Identity

**NEON HORIZON: ISTANBUL 2077** is an open-world action RPG set in a technologically advanced, corporate-controlled version of future Istanbul.

The game combines character-driven storytelling, maritime culture, technological ethics, personal relationships, and corporate control over society.

The player controls a maritime technician with practical technical field experience. Known publicly as **E**, the protagonist becomes involved in a corporate conspiracy after **SEY-7**, an experimental biochip, becomes integrated into his neural interface. **Kaan Demir** is the person inside that chip.

Their involuntary partnership gradually develops into a complex relationship involving trust, identity, friendship, and the right to exist.

The protagonist's true identity is deliberately concealed from the player and the people he meets. His complete name is revealed only later in the story.

**Writing note:** this document uses "Ceyhun" and "E" for the same person. Players see only "E" until Mission 23.

## 1.2. Core Design Philosophy

> "What makes a person human: their body, their memories, or their choices?"

The game explores several central questions:

- Does an uploaded consciousness remain human?
- Can memories be trusted if they can be altered?
- Does technology liberate people, or make them dependent?
- Is sacrificing someone acceptable if it means saving a friend?
- Can destroying an oppressive corporate system create something even worse?
- Is a person's identity defined by their name, their memories, or the people who know them?

## 1.3. Core Design Principles

- Istanbul is a character in its own right, not merely a backdrop.
- Maritime and technical expertise must translate into actual gameplay.
- Player choices must influence the world, not just dialogue.
- Major characters must have independent goals, histories, and personal boundaries.
- Combat must not always be the only solution.
- Electrical systems, hydraulics, cranes, radar, communications, and infrastructure must provide meaningful interactions.
- The project must not copy Night City, Cyberpunk 2077, or their distinctive characters and story elements.
- Reference games are quality benchmarks and sources of inspiration, not sources of content to reproduce.

## 1.4. Visual Target

The visual direction is realistic, cinematic 3D.

- GTA V Enhanced Edition serves as a baseline for environmental quality and technical optimization.
- Cyberpunk 2077 serves as an atmospheric reference for lighting, environmental detail, and futuristic city design.
- High-quality PBR materials and detailed textures.
- Detailed building facades, interiors, ports, shipyards, and industrial environments.
- Neon lighting, holographic displays, wet reflections, and atmospheric effects.
- Dynamic weather and meaningful day-night variation.
- Historical Istanbul architecture existing alongside advanced technology.

Path tracing is not used. The look comes from textures, models, light placement, reflections and animation, which also keeps 60 FPS possible.

---

# 2. GAME WORLD AND ISTANBUL 2077

## 2.1. General World Concept

Istanbul in 2077 is a city of contrasts.

Historic neighborhoods and traditional buildings coexist with massive technology corporations, industrial ports, high-security skyscrapers, and advanced transportation systems.

The city is structured around three broad social and environmental layers:

1. **Street Level:** Working-class neighborhoods, markets, underground businesses, and everyday civilian life.
2. **Industrial and Maritime Level:** Shipyards, ports, warehouses, logistics networks, and industrial infrastructure.
3. **Corporate Level:** Skyscrapers, laboratories, data centers, private security facilities, and wealthy residential districts.

## 2.2. Central Themes

- Displacement and migration.
- Digital immortality versus physical existence.
- Debt, economic inequality, and corporate control.
- Privacy, identity, and trust.
- The relationship between technology and human freedom.

## 2.3. Population and Social Structure

The city's population includes:

- Turkish, Ukrainian, Filipino, Egyptian, and Romanian port workers.
- Unregistered sailors and welders.
- Hydraulic and electrical technicians.
- Undocumented migrants.
- Data smugglers.
- Union activists.
- Unlicensed cybernetic surgeons.
- Corporate executives and private security personnel.

Different districts have distinct social structures, economic conditions, and relationships with corporations.

## 2.4. International Connections

Istanbul's importance extends beyond Turkey.

The city is connected to:

- Black Sea grain and mineral transportation routes.
- Mediterranean submarine fiber-optic networks.
- Far Eastern supply chains.
- Illegal neurotechnology markets.
- Data and identity laundering operations.

These international connections influence the economy, corporate activity, maritime missions, and underground networks.

---

# 3. DISTRICTS AND MAP STRUCTURE

## 3.1. Main Districts

| District | Main Organizations | Environment | Gameplay Focus |
|---|---|---|---|
| Ataşehir Financial District | KoraSyn, Axiom Tel | Skyscrapers, plazas, monorail | Social engineering, cyber infiltration |
| Kadıköy, Moda, Bahariye | Underground networks, Meridyen Nöro | Neon streets, traditional architecture, clinics | Black market, combat, exploration |
| Üsküdar, Kuzguncuk, Çengelköy | Traditional groups, BoğazDock connections | Historic buildings, coastal homes | Investigation, stealth, dialogue |
| Bostancı, Maltepe, Pendik, Tuzla | Aegis Marmara, BoğazDock | Ports, factories, dry docks | Maritime missions, cranes, sabotage |
| Aydos Forest, Şile | Independent groups, smugglers | Forests, radar stations, scrapyards | Tracking, exploration, vehicle missions |
| Harem | Port and transportation networks | Older transport infrastructure | Smugglers, secret passages |
| Fikirtepe | Corporate contractors, neighborhood residents | Urban redevelopment, high-rise buildings | Defense, social missions |

**[3.3] How the map is loaded**

The current map is 10 × 10 km around Kadıköy, Üsküdar and Ataşehir. Everything beyond it is a separately loaded area, reached by boat, tunnel or Marmaray:

| Order | Area | Contains |
|---|---|---|
| 1 | Main map (exists) | Kadıköy, Moda, Kalamış, Üsküdar, Kuzguncuk, Ataşehir, Bostancı, Fikirtepe, Harem |
| 2 | Tuzla | Shipyard, dry dock, container yard; Manifest Zero |
| 3 | Maltepe–Pendik | Scrapyard, factories, coast |
| 4 | Aydos–Şile | Forest, radar station, smugglers' coast |

## 3.2. Kadıköy and Moda

Key environmental elements:

- Street markets.
- Nightclubs.
- Illegal technology shops.
- Underground clinics.
- Holographic advertisements.
- Pirate radio stations.
- Safehouses.

These districts serve as important locations for exploration, character interactions, and underground activities.

## 3.3. Tuzla

Tuzla is one of the game's most important industrial and maritime areas.

Environmental elements include:

- Dry docks.
- Container yards.
- Gantry cranes.
- Autonomous cargo systems.
- Hydraulic platforms.
- Security towers.
- Underwater passages.
- Illegal cargo depots.

Kaan's past and the secret shipments connected to KoraSyn are strongly tied to this region.

## 3.4. Kuzguncuk and Üsküdar

These districts preserve more of Istanbul's historical identity.

Environmental elements include:

- Historic buildings.
- Traditional coastal homes.
- Narrow streets.
- Bosphorus views.
- Old residential architecture.

They are particularly important for emotional missions involving Kaan and Elif.

## 3.5. Ataşehir

Ataşehir represents corporate power.

Important locations include:

- KoraSyn headquarters.
- Axiom Tel headquarters.
- Research laboratories.
- Data centers.
- Corporate checkpoints.
- Monorail infrastructure.
- Final-operation locations.

---

# 4. CORPORATIONS AND POWER DYNAMICS

## 4.1. The Five Main Corporations

### KoraSyn
**Industry:** Neural networks and biotechnology.

- Public identity: Brain preservation and advanced medical technology.
- Secret operations: PROJECT MERIDIAN.

### Aegis Marmara
**Industry:** Defense and security.

- Public identity: Maritime security and corporate protection.
- Secret operations: Sabotage and experimental weapons testing.

### Axiom Tel
**Industry:** Telecommunications and data infrastructure.

- Public identity: Communications and network services.
- Secret operations: Surveillance and information censorship.

### BoğazDock
**Industry:** Ports and logistics.

- Public identity: Shipping and cargo transportation.
- Secret operations: Illegal human and neurotechnology shipments.

### Meridyen Nöro
**Industry:** Black-market neurotechnology.

- Public identity: Exclusive neurotechnology services.
- Secret operations: Illegal testing of experimental implants.

## 4.2. Legacy Brands and Corporate Structure

Existing project companies remain part of the new corporate structure:

| Legacy Brand | Parent Corporation | Field |
|---|---|---|
| Ceybiotech | KoraSyn | Biotechnology and neural research |
| Asedefense | Aegis Marmara | Defense and security |
| Startech | Axiom Tel | Telecommunications |
| İstLogistics | BoğazDock | Maritime and logistics |

These legacy identities must remain consistent throughout the project.

**[3.3] Street names.** The Turkish names already used in the game stay alive as what ordinary people call the companies. Official signs, contracts and news use the corporate name; neighbours, dockers and old signboards use the street name.

| Corporation | Legacy brand | Street name | Building in the game |
|---|---|---|---|
| KoraSyn | Ceybiotech | Abıhayat | Abıhayat tower and laboratory |
| Aegis Marmara | Asedefense | Yatağan | Yatağan campus |
| Axiom Tel | Startech | Uluğbey | Uluğbey tower and server floor |
| BoğazDock | İstLogistics | Kadırga | Kadırga Lojistik |
| Meridyen Nöro | None | "Meridyen" | The five implant clinics |

**Kenthabitat** remains as the construction contractor behind the Fikirtepe demolitions. It is a contractor, not a sixth main corporation.

**The UFUK Council** is the private table where the corporations settle shared business. They do not trust each other; they only need each other.

## 4.3. Corporate Color Identities

| Corporation | Main Colors | Color Reference |
|---|---|---|
| KoraSyn | Ice white, clinical blue | `#00E5FF` |
| Aegis Marmara | Matte anthracite, industrial orange | `#FF3D00` |
| Axiom Tel | Dark navy, electric blue | `#1A237E` |
| BoğazDock | Gunmetal, construction yellow | `#FFC107` |
| Meridyen Nöro | Dark purple, matte gold | `#6200EA` |

## 4.4. Corporate Conflict

Each corporation controls a different aspect of society:

- KoraSyn controls consciousness-related technology.
- Aegis Marmara seeks military and security advantages.
- Axiom Tel controls communications and data.
- BoğazDock controls physical logistics and transportation.
- Meridyen Nöro operates in the illicit technology market.

Their interests overlap, creating opportunities for alliances, betrayal, manipulation, and conflict.

## 4.5. Corporate Leverage System

The player can influence corporations through:

- Cooperation.
- Evidence collection.
- Betrayal.
- Information trading.
- Public disclosure.
- Destruction or concealment of evidence.

Important evidence may include:

- Cargo manifests.
- Neural autopsy records.
- Raw corporate data.
- Experimental research files.

Corporate trust and corporate risk must be tracked separately where appropriate.

**[3.3] Starting rules**

| Value | Range | Effect |
|---|---|---|
| Trust, per corporation | 0–100, starts at 20 | 40: small contracts. 70: insider access |
| Risk, per corporation | 0–100, starts at 0 | 25: more cameras. 50: patrols and checkpoints. 75: hunting teams |

- Risk falls by 5 per game day if the player stays quiet.
- Helping one corporation against another raises trust with the first and risk with the second.
- The player sees words such as "watched" or "hunted", not raw numbers.

## 4.6. World Reactions to Corporate Actions

Examples:

- Sabotaging KoraSyn's neural network increases Aegis security activity and drone deployment.
- Raiding a BoğazDock shipment raises Meridyen component prices and may cause some clinics to close.
- Disabling an Axiom Tel fiber connection temporarily takes local radar and communication systems offline.

These reactions should make corporate conflict visible in the game world.

---

# 5. CHARACTERS AND RELATIONSHIPS

## 5.1. Ceyhun — Public Identity: E

**Role:** Main playable character  
**Occupation:** Maritime technician

The protagonist is introduced to the world simply as **E**.

When strangers, NPCs, or professional contacts ask his name, he introduces himself as:

> "E."

He does not casually introduce himself as Ceyhun or Efe.

His full identity is a deliberately concealed narrative detail.

**Identity rules:**

- Publicly known name: E.
- Everyday short form: E.
- Hidden second name: Efe.
- Full name: Ceyhun Efe.
- The complete name must not be revealed early in the story.
- The player should discover the full name through a meaningful late-game scene involving either Kerem or Kaan (SEY-7).

His professional skills include:

- Marine electrical systems.
- Batteries and inverters.
- Power distribution.
- Electronics diagnostics.
- Radar and AIS systems.
- Navigation and communications.
- Hydraulic and mechanical field repairs.
- Crane and cargo systems.
- Boat operation.

**Personality:**

- Calm.
- Practical.
- Loyal.
- Technically capable.
- More comfortable solving practical problems than discussing personal matters.

His initial motivation is to protect his workshop and boat. He gradually becomes involved in a much larger conspiracy.

**[3.3] Family:** his father, **İlyas Kaptan**, vanished at sea on 14 November 2069. The official report says "storm". The sea was calm. His father's old boat at Kalamış is E's home until Mission 4. This story is told in the *Calm Sea* chain (section 23.2).

## 5.2. Kerem

**Role:** Ceyhun's childhood friend  
**Specialization:** Mechatronics field engineering

Technical abilities:

- Hydraulics.
- Pneumatics.
- Actuators.
- Exoskeletons.
- Industrial robots.
- Heavy drones.
- Gantry cranes.
- Mechanical defense systems.

Kerem shares a brother-like bond with the protagonist.

His personal story involves workshop debt and his relationship with Defne.

He is one of the people closest to the protagonist and is a possible character through whom the player's full name can eventually be revealed.

**[3.3] The debt:** Kerem borrowed money for his mother's operation. The lender asked only one thing in return: "where are you?" This is how Aegis keeps finding the team. Kerem confesses by himself in Mission 13. He made a mistake; he is not a villain and does not die.

## 5.3. Defne

**Role:** Underground technology supplier  
**Location:** Moda and Bahariye

Specializations:

- Medical implants.
- Subsea sensors.
- Illegal cyberware.
- Neurotechnology.
- Underground clinics.

Defne is pragmatic and protects her own interests.

Her relationship with Kerem and her connection to PROJECT REBIRTH make her important to the main story and Final C.

**[3.3] Cover and past:** Defne runs **Cızırtı Plak ve Kahve**, a record shop and café in Moda. The supply business works from behind it. She once cleaned audio for Axiom Tel and erased a human voice she was told was noise. That guilt is why she helps.

## 5.4. Büşra / Valkyrie-06

**Role:** Elite netrunner who escaped Axiom Tel data centers.

Technical abilities:

- Port automation.
- Satellite encryption.
- AIS spoofing.
- Camera systems.
- Data recovery.
- Network analysis.
- Communications systems.

Büşra has muscular dystrophy, which limits her physical mobility during field operations.

This must be portrayed respectfully. Her physical limitations must not be treated as a reduction in her intelligence, agency, or importance.

Ceyhun can assist with physical relay operations while Büşra handles the digital side.

**[3.3]** Büşra works from her own station: first the safehouse, later Poyraz-IV. She plans missions and gives orders; she is never someone the player has to rescue because of her illness.

## 5.5. Lara

**Role:** Senior KoraSyn data security analyst.

Lara discovers information about PROJECT MERIDIAN.

**[3.3] Two lives:** by day Lara Aksu is a KoraSyn analyst. By night she is an independent digital artist and musician who performs at BeforeLife. She records neighbourhoods that are being erased. Her mother, **Dr. Nermin Aksu**, was a founding scientist of PROJECT UFUK and is officially dead.

Her relationship with the protagonist develops through:

- Trust.
- Honesty.
- Personal choices.
- Visits and dates.
- Personal missions.
- Conversations.
- Corporate secrets.
- Family records.

Lara must have her own agency and boundaries. Her relationship with the protagonist must not be treated as an automatic reward.

## 5.6. Kaan Demir — the person inside SEY-7

**Role:** Former Tuzla chief engineer; the human consciousness inside the SEY-7 biochip.

**Naming rule:** **SEY-7 is the biochip. Kaan is the person.** Enemies and corporate files say "SEY-7" or "the asset". Friends say "Kaan". Before Mission 5, when nobody knows who he is, subtitles show "Unknown voice".

Kaan worked as a chief engineer in Tuzla during the 2050s.

He investigated the dangers of autonomous systems and the deaths of workers.

KoraSyn eventually targeted him and copied fragments of his consciousness into the experimental SEY-7 biochip.

His narrative progression:

1. Begins as a threatening presence.
2. Gradually cooperates with Ceyhun.
3. Develops trust.
4. Recovers fragments of his past.
5. Reconnects with Elif.
6. Becomes central to the question of digital and physical identity.

Kaan must not be treated as merely an AI assistant. He is a human being whose consciousness has been fragmented and trapped inside technology.

He is also a possible source of the protagonist's full-name reveal.

## 5.7. Elif

**Role:** Kaan's former fiancée.

Approximately 25 years ago, Elif and Kaan were together.

She lives in an old coastal apartment in Kuzguncuk.

She never truly believed the official report of Kaan's death and has continued investigating his disappearance.

She possesses records connected to KoraSyn's archives.

At first, she does not know that a digital version of Kaan still exists.

## 5.8. Eren Kaya

**Role:** Senior detective specializing in digital and corporate crimes.

Eren distrusts the influence of corporations over the police.

He is central to the police mission chain and has personal stakes in the investigation.

---

## 5.9. Antagonists and Supporting Characters [3.3]

These people come from the earlier Unity story and give the corporations a human face.

| Character | Role |
|---|---|
| **Ferda Arkan** | KoraSyn director and head of the UFUK Council. Polite and convincing. Believes MERIDIAN prevents suffering. Offers Ending B |
| **Tuna Saygın** | Aegis field commander. Hunts the team from Mission 4. May lower his weapon at the end if the player spared his people |
| **Dr. Nermin Aksu** | Lara's mother. Helped build UFUK, then stole SEY-7 and put it on Poyraz-IV |
| **Sönmez** | Aegis manager who tries to buy the father's tape |
| **İlyas Kaptan** | E's father; now only a voice in the Polonez core |
| **Rıza Kaptan** | Old captain forced to sign the false storm report |

---

# 6. MAIN STORY AND CHRONOLOGICAL FLOW

## 6.1. Important Story Terminology

### PROJECT UFUK

A broad official research program involving human memory, consciousness, and digital identity.

### PROJECT MERIDIAN

A secret branch of PROJECT UFUK.

Its operations include:

- Copying consciousness.
- Fragmenting consciousness.
- Synchronizing neural patterns.
- Integrating consciousness into military AI.
- Monitoring and manipulating corporate decisions.

### SEY-7

An experimental neural **biochip**, and the seventh prototype of its series. It holds the fragmented consciousness of Kaan Demir. SEY-7 is the object; Kaan is the person inside it.

The six earlier prototypes, SEY-1 to SEY-6, failed. Finding what remains of them is an optional collection (section 23.4).

### Blue Echo

An experimental capsule that temporarily changes the neural synchronization between Ceyhun and Kaan.

### PROJECT REBIRTH

A project designed to transfer digital Kaan into a physical biosynthetic body.

## 6.2. Chronological Timeline

| Period | Event |
|---|---|
| 2050 | KoraSyn starts PROJECT UFUK as a treatment for memory loss. |
| Early 2050s | Kaan is chief engineer in Tuzla and investigates system failures and worker deaths. He and Elif are together. |
| About 2052 | Kaan is targeted. His consciousness is copied; his death is reported as an accident. |
| 2050s–2060s | UFUK closes officially. MERIDIAN continues in secret. Prototypes SEY-1 to SEY-6 fail. |
| 14 November 2069 | The ship *Düz Deniz* carries 212 sleeping people to the Polonez facility. İlyas Kaptan sees it and disappears. |
| 2075 | MERIDIAN's prediction system starts a hidden trial in Kadıköy. |
| 2077 | Dr. Aksu steals SEY-7 and ships it on Poyraz-IV. Aegis stops the vessel. E answers the emergency call. |
| 2077 | PROJECT MERIDIAN is gradually exposed. |
| 2077 | The story reaches one of five possible endings. |

Exact dates and character birth years are not mandatory canon details at this stage.

---

# 7. MAIN MISSION CHAIN

## ACT I — SALTY TRACE
**Target duration:** first release about 4 hours; full vision hours 1–8

### Mission 1: Last Shift in Kadıköy

The protagonist works on small boat engines and marine systems.

Gameplay introductions:

- Movement.
- Environmental interaction.
- Electrical repairs.
- Mechanical repairs.
- Kerem and Defne.
- Workshop and boat economy.

The player is introduced to the protagonist as E.

**[3.3] Opening scene (kept from the earlier story):** black screen, a distant ferry horn, rain on the deck, a phone ringing. Kerem: *"Ulan E, hâlâ uyuyor musun?"* There is a small job in Bostancı: a fisherman's engine, little money, plenty of tea. The first interaction is repairing E's own engine.

### Mission 2: Emergency Call

An emergency call arrives from a disabled KoraSyn cargo vessel near Tuzla.

The vessel is identified as **Poyraz-IV**.

**[3.3] What it is:** a 24-metre KoraSyn courier vessel with a small crew, a hold and an advanced power system. It is small enough for a few people to run. E goes there in his father's boat.

### Mission 3: Dead Shipment

The protagonist boards the vessel.

Findings:

- The crew is dead.
- Ship systems are damaged.
- Cargo records have been altered.
- Evidence of neural experiments is discovered.

The SEY-7 biochip activates and becomes integrated into the protagonist's neural interface. The hold also contains one sealed Blue Echo capsule.

### Mission 4: Voice of the Raven

The protagonist begins hearing Kaan.

Aegis attacks the vessel.

The player uses the single Blue Echo prototype capsule and must escape by sea.

**[3.3] How Poyraz-IV becomes the team's boat:** the father's boat is hit and lost. E restarts Poyraz-IV's engine and escapes aboard it. Kerem hides the vessel at Kalamış and Büşra removes its transponder. Tuna Saygın is seen for the first time.

### Mission 5: The Chip That Cannot Be Removed

Kerem and Büşra investigate the processor.

They discover that removing it could damage the protagonist's brainstem.

The identity of Kaan begins to emerge.

### Mission 6: Altered Manifest

Büşra discovers forged cargo records.

The connection between BoğazDock and KoraSyn becomes clearer.

**[3.3] The twist:** the records say Poyraz-IV sank **two days before** the emergency call. Officially the vessel does not exist, so nobody can legally reclaim it and the team can use it.

Detective Eren Kaya first contacts E after this mission. The police chain opens.

### Mission 7: Woman in the Tower

The protagonist meets Lara.

She is hiding information about her corporation.

**[3.3]** First contact is at BeforeLife, where she performs. The "tower" is where she works, not where she can speak.

### Mission 8: First Trust

Ceyhun and Kaan begin cooperating.

The mission establishes that Kaan cannot simply take control of the protagonist without permission.

---

## ACT II — TWO MINDS, ONE SHORE
**Target duration:** first release about 6 hours; full vision hours 8–26

### Mission 9: Lost Memories

The player investigates Kaan's past through shipyard records and historical evidence.

### Mission 10: Blue Echo

Büşra and Defne study the empty capsule from Mission 4 and build a repeatable, safer version. From here on, Blue Echo is a normal player ability.

### Mission 11: Manifest Zero

A secret transfer involving BoğazDock and Aegis must be infiltrated.

Team roles:

- Büşra handles signals and cameras.
- Kerem operates cranes.
- Ceyhun infiltrates from the sea.
- Kaan assists with security systems.

The team steals an encrypted manifest.

Afterward, Kaan asks to borrow the protagonist's body for one night so he can see Elif.

**[3.3] Choice:** *agree* and Kaan speaks to Elif himself in Mission 12, or *refuse* and E speaks for him. Both continue the story. Refusing with honesty does not lower trust.

### Mission 12: House in Kuzguncuk

E goes to Elif alone. The team waits aboard Poyraz-IV, close to the shore.

She initially does not recognize Kaan.

Kaan eventually reveals himself.

The player discovers evidence that Kaan was deliberately selected for the experiment.

### Mission 13: Debt and Workshop

Kerem's workshop is threatened.

Defne's supply agreements become important.

Possible objectives:

- Protect the workshop.
- Resolve the debt.
- Investigate corporate connections.
- Make relationship-related decisions.

### Mission 14: Erased Family

Lara discovers that PROJECT MERIDIAN can influence decision-making.

**[3.3]** The prediction system has been running in Kadıköy for two years. E finds his own file: the chance that he would answer the emergency call was calculated at 94%. Kaan: *"What would the other six percent have done?"* E: *"Fixed the engine."*

Honesty becomes important to the relationship.

### Mission 15: Coastal Key

Büşra discovers a key connected to Kaan.

The key is linked to:

- Coastal infrastructure.
- Port automation.
- Corporate data.

### Mission 16: Safehouse

Aegis attacks the Kadıköy safehouse.

Every character contributes:

- Ceyhun handles power and electrical systems.
- Kerem handles mechanical defenses.
- Büşra handles networks.
- Defne provides equipment and medical support.
- Kaan assists with system access.

### Mission 17: Plan for a Second Life

Defne discovers PROJECT REBIRTH.

A possible physical body for Kaan may exist.

---

## ACT III — FOGGY BOSPHORUS
**Target duration:** first release about 4 hours; full vision hours 26–38

### Mission 18: Exposed Target

KoraSyn exposes the protagonist and SEY-7.

**[3.3] Name protection:** the broadcast shows his face and the single letter "E". Büşra had already erased his civil record, so even the corporation cannot publish his name.

Consequences include:

- Aegis checkpoints.
- Increased drone patrols.
- Communication restrictions.

### Mission 19: Old Workers

The player gathers evidence proving that Kaan was deliberately targeted.

**[3.3]** Former UFUK participants also speak. One wants justice, one is afraid, one says the project gave back a daughter's face. There is no single right answer.

### Mission 20: Final Testimony

The Eren Kaya police mission chain reaches its central stage.

**[3.3]** This mission is police mission 7. If the player skipped the chain, Eren still calls and a shorter version is played, with less evidence and no police support in Act III. *Clean Record* follows as an optional mission.

### Mission 21: Price of Records

The player combines information gathered by:

- Elif.
- Büşra.
- Lara.

The player chooses whether to disclose, conceal, or use the evidence.

### Mission 22: Ataşehir Data Core

The player infiltrates the corporate data center with Lara.

Kaan's key opens the core and **prepares** the destruction of PROJECT MERIDIAN. The last command can be given only at the Tuzla transfer facility, so the final choice stays in Mission 24.

### Mission 23: Final Tuzla Operation

The final data-transfer facility is located on top of an old shipyard.

**[3.3]**
- **Before the operation:** a long, quiet dinner aboard Poyraz-IV. Who comes depends on how the player treated them. The full name is revealed here (section 17.5).
- **During it:** Axiom Tel shuts the city down district by district to feed the transfer. Neighbours use candles and generators. The player can cut the nodes or restore power to people; there is not enough time for both.

### Mission 24: Final Decision

The player's final outcome depends on:

- Corporate relationships.
- Character relationships.
- Evidence collected.
- Trust between Ceyhun and Kaan.
- PROJECT REBIRTH progress.

Five main endings are possible.

**[3.3] Last image of every ending:** the phone rings and Kerem says his opening line again. Who answers, and how, depends on the ending. In Ending A it is Kaan who answers.

**Design note:** The main missions unlock in order, except that Missions 12 and 13 can be played in either order. Side missions and character quests branch throughout the story.

---

# 8. SIDE MISSIONS AND POLICE MISSIONS

## 8.1. Character Missions

| Mission | Character | Description |
|---|---|---|
| Kalamış Ghost | Defne | Investigate loan sharks' luxury yacht, sabotage it, recover goods, or expose the debt. |
| Tuzla Cargo Line | Kerem | Defend the workshop during an Aegis raid or rescue equipment. |
| Actuator Crisis | Kerem | Resolve an overheating exoskeleton problem by obtaining cooling systems or parts from a BoğazDock foundry. |
| Blind Spot | Büşra | Place a physical transmitter at the Çamlıca relay station. |
| Erased Records | Lara | Recover family records and decide whether to hide or publish them. |
| PROJECT REBIRTH Archive | Defne | Investigate the Meridyen archive and body prototype; unlock preparation for Final C. |

## 8.2. Regional Side Missions

### Off-Book Passage — Tuzla
Smuggle undocumented workers out of a blockade.

### Foreign File — Ataşehir
Recover or investigate a blackmail recording involving a consular official.

### Last Shift — Pendik
Investigate the staged death of a union leader.

### Rust Giant — Maltepe
Investigate a military mech abandoned in a scrapyard.

### Last Voyage — Kadıköy
Help an old captain who has hijacked an autonomous ferry.

### Lost Frequency — Kuzguncuk
Protect a pirate radio station from Axiom Tel jamming.

### Red Tag — Caddebostan
Stop a virus affecting cybernetic pets.

### The House by the Shore — Üsküdar
Explore Kaan's memories and Elif's home.

### Forest Signal — Aydos
Investigate an illegal AI server.

### Night Watch — Fikirtepe
Protect residents from corporate demolition operations.

### Missing Child — Moda
Rescue a child trapped in a hacked virtual-reality loop.

### Last Letter — Çengelköy
Deliver an encrypted holocrystal.

### False Hero — Bahariye
Help a reckless self-proclaimed cyber-vigilante.

### One Day of Freedom — Ataşehir
Help an android escape a KoraSyn laboratory.

### Dirty Money — Bostancı
Retrieve a corporate safe from the seabed.

### Dark Line — Harem
Find an illegal cybernetic surgeon operating in old transit tunnels.

## 8.3. Police Mission Chain — Eren Kaya

### 1. Missing File — Moda
Investigate a dead corporate lawyer with severed neural cables.

### 2. False Patrol — Kadıköy
Document unauthorized civilian executions carried out by Aegis personnel.

### 3. The Mole Inside — Üsküdar
Investigate an officer connected to a corporation.

### 4. Night Raid — Bostancı
Raid an illegal cyberware hangar.

### 5. Missing Witness — Aydos
Protect a former Meridyen surgeon.

### 6. Coastal Trail — Harem
Investigate a smugglers' depot.

### 7. Final Testimony — Ataşehir
Rescue Eren's kidnapped daughter.

### 8. Clean Record — Variable Location
Expose the police chief or accept a bribe.

---

## 8.4. First-Release Selection [3.3]

All 30 missions above stay in the design. The first release builds these 14 beside the main story:

| Group | Missions |
|---|---|
| Character (6) | Kalamış Ghost, Tuzla Cargo Line, Actuator Crisis, Blind Spot, Erased Records, PROJECT REBIRTH Archive |
| Police (4) | Missing File, False Patrol, The Mole Inside, Clean Record (*Final Testimony* is main Mission 20) |
| Regional (4) | Off-Book Passage, Last Voyage, Lost Frequency, The House by the Shore |

The other missions follow in updates. The *Calm Sea* chain and three heists already in the game are added to this list (section 23).

---

# 9. MISSION CONNECTIONS AND CHOICE SYSTEM

## 9.1. Main Mission Flow

```text
ACT I - SALTY TRACE
 1 Last Shift in Kadıköy
 2 Emergency Call
 3 Dead Shipment ............... SEY-7 activates
 4 Voice of the Raven .......... Poyraz-IV is taken
 5 The Chip That Cannot Be Removed
 6 Altered Manifest ............ police chain opens
 7 Woman in the Tower
 8 First Trust
        |
ACT II - TWO MINDS, ONE SHORE
 9 Lost Memories
10 Blue Echo ................... ability unlocked
11 Manifest Zero ............... vertical slice
        |
        +------------------------+
        |                        |
12 House in Kuzguncuk    13 Debt and Workshop    (either order)
        |                        |
        +-----------+------------+
                    |
14 Erased Family
15 Coastal Key ................. Ending D route opens
16 Safehouse
17 Plan for a Second Life ...... Ending C route opens
        |
ACT III - FOGGY BOSPHORUS
18 Exposed Target
19 Old Workers
20 Final Testimony
21 Price of Records ............ Ending B opens or closes
22 Ataşehir Data Core
23 Final Tuzla Operation ....... full name revealed
24 Final Decision
        |
   +----+----+----+----+
   A    B    C    D    E
```

## 9.2. Choice Categories

### Information Sharing

- Deliver information.
- Sell information.
- Release information publicly.
- Destroy information.

### Mission Approach

- Stealth.
- Hacking.
- Dialogue.
- Combat.

### Evidence Management

- Preserve evidence.
- Publish evidence.
- Use evidence as leverage.
- Hide evidence.

## 9.3. Mission Consequences

Choices can influence:

- Corporate trust and risk.
- Character relationships.
- Trust between Ceyhun and Kaan.
- Available evidence.
- Unlocked missions.
- Regional security.
- Black-market prices.
- Police support.
- Ending eligibility.

**[3.3] Choice rule:** every important choice is saved as a flag and must have at least one visible result in a **later act**, not only in the same mission.

| Flag | Set in | Pays off in |
|---|---|---|
| `kaan_body_loan` | 11 | 12, 24 |
| `kerem_forgiven` | 13 | 16, 23, *Calm Sea* finale |
| `lara_told_truth` | 14 | 22, epilogue |
| `evidence_use` (publish, hide, leverage) | 21 | 22, 24 |
| `council_deal` | 21 | 24 (Ending B) |
| `tuna_people_spared` | 4, 11, 16 | 23 |
| `blackout_choice` | 23 | Epilogue |

## 9.4. Mission Design Template

A typical mission may include:

1. Reach the target area.
2. Gather intelligence.
3. Choose an approach: stealth, hacking, or dialogue.
4. Complete the objective.
5. Decide the outcome.
6. Experience the world reaction.

Not every mission must follow this exact structure.

Mission variety is important. Long sequences consisting exclusively of combat missions should be avoided.

---

# 10. FIVE MAIN ENDINGS

## Ending Conditions [3.3]

Every available ending is offered in Mission 24. The player always chooses; no ending is forced.

| Ending | Conditions |
|---|---|
| **A — Raven's Freedom** | High trust with Kaan. Ceyhun gives control willingly and is told the cost first |
| **B — Two Minds, One Life** | The Council deal was accepted in Mission 21 and the evidence was not published |
| **C — Last Echo** | All six preparations below and high trust |
| **D — Corporate Collapse** | Coastal Key from Mission 15. **Always available**, so no player can get stuck |
| **E — New Horizon** | Medium trust or higher, *Blind Spot* completed, Poyraz-IV range upgrade installed |

A locked ending shows a short hint about what was missing. Mission 22 is the last point to finish the preparations, and the game warns the player before it.

## ENDING A — RAVEN'S FREEDOM

Ceyhun gives Kaan full control.

Kaan destroys KoraSyn and PROJECT MERIDIAN.

Fragments of consciousness spread across global networks.

However, Ceyhun's biological body enters a permanent vegetative state.

Before the choice, Kaan says clearly what it will cost and asks Ceyhun to refuse if he has any doubt.

Elif cares for him in Kadıköy.

**Central theme:** Kaan gains freedom at the cost of Ceyhun.

## ENDING B — TWO MINDS, ONE LIFE

The player makes a deal with KoraSyn.

Kaan is frozen as a stable subroutine.

Ceyhun receives a new identity and financial compensation.

He can live comfortably, but Kaan remains only as a voice.

**Central theme:** Safety is chosen over freedom.

## ENDING C — LAST ECHO: A SECOND LIFE

**This is the ending in which Kaan is not erased and Ceyhun does not die. Both of them continue living.**

PROJECT REBIRTH is successfully completed.

Kaan's digital consciousness is transferred into a new physical biosynthetic body.

### The New Body

The body includes:

- Biosynthetic neural tissue.
- A cybernetic skeleton.
- Mechanical actuators.
- Balance sensors.
- A sensory interface.
- Artificial circulation.
- Artificial respiration.

### Character Contributions

| Character | Contribution |
|---|---|
| Ceyhun | Electrical systems, energy supply, and neural connections |
| Kerem | Skeleton, mechanical structure, and actuators |
| Büşra | Consciousness transfer and identity integrity |
| Defne | Biosynthetic tissue and medical systems |
| Lara | Records and corporate access |
| Elif | Identity and memory |

### Unlock Conditions

To unlock this ending, the player must complete the necessary preparation:

- Defne's PROJECT REBIRTH quest — *PROJECT REBIRTH Archive*.
- Kerem's mechanical prototype — *Actuator Crisis*.
- Büşra's identity integrity system — *Blind Spot*.
- Lara's corporate files — *Erased Records*.
- Elif's records — *The House by the Shore*.
- High trust between Ceyhun and Kaan.

After the transfer the SEY-7 biochip is empty. It is an object again; Kaan is a person with a body.

### Final Sequence

The transfer begins.

Kaan's digital consciousness disconnects from the processor.

For a moment, Ceyhun believes Kaan is gone.

Then the new body awakens.

Kaan must relearn:

- Walking.
- Touch.
- Breathing.
- Balance.
- Physical movement.

He is no longer limited to a digital existence.

The two eventually reunite with Elif in Kuzguncuk.

### Epilogue

Several weeks later:

- Kaan has a physical body.
- Ceyhun is alive.
- Their friendship continues.
- Kerem and Defne reopen the workshop.
- Büşra builds an independent communications network.
- Lara's relationship with Ceyhun depends on the player's earlier choices.
- Kaan experiences the smell of the sea.
- The engine of Poyraz-IV starts.
- The sun rises over the Bosphorus.

**Central theme:**

> Humanity is not merely the possession of a body. It is the ability to choose again.

## ENDING D — CORPORATE COLLAPSE

The player attacks Axiom Tel's backbone infrastructure.

Communications, security systems, and financial networks collapse.

Corporate control weakens, but a power vacuum attracts new groups. Hospitals, transport and money suffer first.

**[3.3] Kaan:** he stays in the biochip with Ceyhun. Both live, but with the networks gone nobody can move him to a body or a vault for years.

**Central theme:** Freedom can create chaos.

## ENDING E — NEW HORIZON

Kaan is transferred into an independent submarine data vault.

The team escapes aboard Poyraz-IV toward international Black Sea waters.

They begin building an independent technological system.

The future is hopeful, but uncertain.

**Central theme:** A new beginning requires leaving the old system behind.

---

# 11. CORE GAMEPLAY LOOP

## 11.1. Primary Gameplay Loop

```text
EXPLORATION
     |
GATHER INFORMATION
     |
CHOOSE AN APPROACH
     |
EXECUTE THE MISSION
     |
MAKE A CHOICE
     |
EXPERIENCE CONSEQUENCES
     |
REWARDS / RELATIONSHIPS / WORLD CHANGES
     |
NEW MISSIONS AND EXPLORATION
```

## 11.2. Available Activities

- Main missions.
- Side missions.
- Police missions.
- Maritime missions.
- Boat operation.
- Repairs.
- Hacking.
- Black-market activities.
- Cafés, coffeehouses and playable mini-games.
- NPC conversations.
- Relationship quests.
- Exploration.
- Corporate operations.

## 11.3. Player Freedom

The player should be able to approach challenges through:

- Stealth.
- Hacking.
- Technical expertise.
- Social interaction.
- Combat.

Combat should not be mandatory for every situation.

---

# 12. PLAYER SKILLS AND PROGRESSION

## 12.1. Technical Skills

- Electrical systems.
- Power distribution.
- Batteries and inverters.
- Electronics diagnostics.
- Hydraulics.
- Mechanical repairs.

## 12.2. Maritime Skills

- Boat operation.
- Navigation.
- Radar.
- AIS.
- Communications.
- Maritime operations.
- Diving and underwater exploration.

## 12.3. Digital Skills

- Quick hacking.
- Camera access.
- Network access.
- Alarm manipulation.
- Data copying.
- Neural analysis.

## 12.4. Field Skills

- Stealth.
- Environmental interaction.
- Tactical movement.
- Equipment handling.
- Combat.
- Tracking and exploration.

## 12.5. Progression Rules [3.3]

Skills improve by doing, as they already do in the game. Each branch has levels 0–10, with a perk choice at 3, 6 and 9.

| Branch | Improves by | Level 3 | Level 6 | Level 9 |
|---|---|---|---|---|
| Combat (exists) | Winning fights | Faster reload | Counter-move | Finisher |
| Driving (exists) | Speed and drifting | Less skid | Stronger vehicles | Emergency boost |
| Technical (exists) | Repairs, hacks, salvage | Sees faults | Fewer repair steps | Turns machines into traps |
| Social (exists) | Conversation, helping neighbours | Better prices | New dialogue routes | Neighbours hide you |
| Maritime (new) | Sailing, docking, radar work | Clearer radar | False AIS identity | Silent running |

No branch is required to finish the main story.

---

# 13. HACKING, BLUE ECHO, AND SEY-7

## 13.1. Quick Hacking

The quick-hack interface is keyboard-based.

Potential targets include:

- Cameras.
- Doors.
- Terminals.
- Alarms.
- Electronic locks.
- Drones.
- Port automation.
- Communications.
- Radar and AIS systems.

Hacking should be integrated into environmental puzzles and mission approaches.

**[3.3] Rules**

- Each hack costs battery charge. Charge returns slowly, or quickly at an electrical panel.
- Distance and walls make a hack slower. Being seen interrupts it.
- Important targets use a short puzzle: route power from input to output without crossing a guarded node. 10–30 seconds, no more than three per mission.
- A failed hack raises suspicion; it does not end the mission.
- The existing hack menu with its colours, sounds and data link is kept.

## 13.2. Blue Echo

Blue Echo temporarily synchronizes the neural patterns of Ceyhun and Kaan.

Possible effects include:

- Access to Kaan's technical skills.
- Scanning cybernetic weaknesses.
- Altered time perception.
- Access to military encryption systems.

**[3.3] Starting values**

| Rule | Value |
|---|---|
| Duration | 12 seconds; up to 20 with high trust |
| Cooldown | 90 seconds |
| Safe uses | 2 per mission; each extra use adds one strain level |
| Strain 1 / 2 / 3 | Visual distortion / false memories / brief loss of control |
| Recovery | Sleeping, or treatment at Defne's |

### Limitations and Risks

Blue Echo is not an unlimited enhancement.

Its use is limited by:

- Duration.
- Physical condition.
- Emotional state.
- Neural synchronization stability.

Overuse may cause:

- Visual distortions.
- Memory confusion.
- Motor-control risks.

## 13.3. SEY-7 and Shared Control

Kaan cannot continuously or independently control Ceyhun's body without permission.

Shared control must remain a story-driven and choice-driven mechanic.

**[3.3]** When Kaan takes over, the player keeps playing: movement feels different, the interface changes colour, and holding one key always returns control to Ceyhun.

The relationship between the two characters must be based on cooperation, trust, and meaningful decisions.

---

# 14. VEHICLES, BOATS, AND MARITIME GAMEPLAY

## 14.1. Vehicle Philosophy

Vehicle handling should be semi-realistic, with a strong sense of weight and physics inspired by GTA IV.

Vehicles are gameplay and mission tools, not merely transportation.

Potential vehicle classes:

- Cars.
- Motorcycles.
- Boats.
- Trucks.
- Futuristic vehicles.
- Industrial machinery.

**[3.3]** The game already has textured cars, motorcycles, a speedboat, a motor yacht, a sailing boat, a ferry and public transport. All of them stay. New work is limited to the kinds the story needs: Poyraz-IV, an Aegis patrol boat, a smuggler boat and one truck.

## 14.2. Poyraz-IV

Poyraz-IV is the main boat and mobile safehouse.

Its planned features include:

- Diesel-hybrid propulsion.
- Modular power systems.
- Radar.
- Sonar.
- AIS.
- Communications equipment.
- Jammers.
- Storage.
- Workshop facilities.
- Armor.
- Modular upgrade slots.

## 14.3. Poyraz-IV Mission Activities

- Covert sea approaches.
- Escapes.
- Coastal operations.
- Cargo and equipment transportation.
- Diving.
- Radar and AIS tracking.
- Mobile-base operations.

## 14.4. Maritime Gameplay

Important gameplay characteristics include:

- Acceleration.
- Turning radius.
- Hull weight.
- Waves and weather.
- Docking.
- Harbor maneuvers.

Navigation systems include:

- Radar.
- AIS.
- Sonar.
- Maritime traffic information.
- Fog and visibility.
- Storms and waves.

Technical repair gameplay includes:

- Engines.
- Electrical systems.
- Batteries.
- Inverters.
- Hydraulics.
- Communications.

**[3.3] Core technical rules**

| System | How it plays |
|---|---|
| Repair | Find the fault with the multimeter, isolate power, replace or reroute, test. A wrong order causes a spark, noise or lost time |
| Hydraulics | Keep pressure in the safe zone while opening valves in the right order |
| Radar | Shows ships within 2 km. Fog hides you from eyes, not from radar |
| AIS | On: legal but visible. Off: hidden but suspicious near patrols. False identity: needs Büşra |
| Docking | Low speed and a good angle. Hard contact makes noise and damages the hull |
| Crane | Player or Kerem moves a load to make a bridge, cover or distraction |

## 14.5. Other Maritime Vessels

Potential vessel types:

- Aegis patrol boats.
- Corporate security ships.
- Smuggler vessels.
- Autonomous cargo ships.

Maritime encounters should not rely exclusively on gun combat.

Alternative approaches include:

- Radar deception.
- Route changes.
- Fog.
- Stealth.
- Environmental obstacles.

---

# 15. EQUIPMENT, INVENTORY, AND ECONOMY

## 15.1. Ceyhun's Technical Equipment

### Marine Toolkit

- Multimeter.
- Electrical testing equipment.
- Cables and connectors.
- Fuses and relays.
- Hand tools.
- Electronics repair tools.

### Field Equipment

- Portable power unit.
- Communications device.
- Data extraction module.
- Diagnostic tool.
- Marine navigation equipment.
- Diving equipment.

The nine existing weapons, armour, cyberware slots and loot bag stay in the game. Only the marine toolkit and data extraction module are new.

## 15.2. Economy

The economy uses three primary resource categories.

| Resource | Purpose |
|---|---|
| Turkish lira (₺) | Everyday purchases, services and most rewards; replaces "Company Credits" to match the game |
| Parts & Marine Fuel | Black-market modifications and maintenance |
| Leverage Data | Influence and bargaining power |

## 15.3. Economic Interactions

Possible uses include:

- Boat maintenance.
- Workshop upgrades.
- Technical equipment.
- Black-market implants.
- Fuel purchases.
- Selling information.
- Corporate rewards.

**[3.3] First balance rule:** current rewards are ₺8,000–28,000 for street jobs and ₺12,000–48,000 for story chapters. Prices are tuned so that one evening of play buys one useful upgrade. Leverage Data never converts directly to money without a consequence.

---

# 16. COMBAT, STEALTH, AND ENVIRONMENTAL INTERACTION

## 16.1. Technical Combat

The protagonist's technical expertise can be used during combat.

Potential environmental interactions include:

- High-voltage cables.
- Marine fuel lines.
- Electrical panels.
- Hydraulic platforms.
- Gantry cranes.
- Containers.
- Security drones.
- Industrial machines.

## 16.2. Stealth

Stealth options include:

- Camera manipulation.
- Radar deception.
- Disabling security networks.
- Alternative entry points.
- Approaching by sea.
- Social engineering.

**[3.3] Detection**

| Level | Guards | Player can |
|---|---|---|
| Calm | Walk their routes | Move freely in cover |
| Curious | Look towards a sound or shape | Wait or distract |
| Searching | Check the area in pairs | Relocate, hack, hide |
| Alarm | Call help and close doors | Escape, fight, or cut the alarm |

Light, distance, speed, rain and engine noise all matter. An alarm changes the mission; it does not fail it, unless the scene says so beforehand.

## 16.3. Non-Combat Solutions

The design target is for approximately 60% of important missions to offer meaningful non-combat solutions.

This is a target, not a requirement that every mission be non-lethal.

---

# 17. NPC, DIALOGUE, AND RELATIONSHIP SYSTEMS

## 17.1. NPC Behavior

NPC behavior can be influenced by:

- Occupation.
- District.
- Time.
- Weather.
- Player reputation.
- Previous choices.
- Corporate influence.

**[3.3]** People follow four simple parts of the day: morning, work, evening, night. Shops open and close with them. The neighbourhood remembers: events are heard the next morning on Neon FM and in the coffeehouse.

## 17.2. Major Character Conversations

The first release targets 10–12 authored conversation topics for each major character; the full vision is 20–30.

Topics may include:

- First meetings.
- Greetings.
- Repeat encounters.
- Previous missions.
- Important decisions.
- Personal goals.
- Relationships.
- World events.

## 17.3. Character Relationships

Important relationships include:

- Kerem.
- Defne.
- Büşra.
- Lara.
- Kaan.

Relationships must not be reduced to numerical values alone.

They should consider:

- Trust.
- Honesty.
- Previous decisions.
- Personal missions.
- Character boundaries.

**[3.3] Trust levels:** low, medium and high. The player sees them through behaviour: tone, who calls first, who comes to help. Honesty raises Kaan's trust, not obedience.

## 17.4. Social Activities

Potential activities include:

- Visiting characters.
- Dates.
- Workshop visits.
- Coastal walks.
- Conversations.
- Neighborhood activities.

## 17.5. Protagonist Identity and Name Reveal

The protagonist's public identity is **E**.

This is an intentional narrative choice, not a placeholder or a temporary development name.

### Public Introduction

When an NPC asks the protagonist's name, the standard introduction is:

> "E."

The protagonist does not introduce himself to strangers as Ceyhun or Efe.

NPC dialogue, mission introductions, professional contacts, and everyday conversations should use **E**.

### Hidden Identity

The protagonist's full name is **Ceyhun Efe**.

The name reveal must happen late in the story.

It should be delivered by either:

- Kerem, his childhood friend; or
- Kaan Demir / SEY-7, whose relationship with the protagonist has developed throughout the story.

The scene must feel personal and earned. It should not be presented as an ordinary database entry or a casual exposition dump.

**[3.3] The scene:** Mission 23, on the deck after dinner. With **high trust**, Kaan says it; he has seen it in their shared memories and kept it to himself. Otherwise **Kerem** says it, as he did when they were children.

**[3.3] What must hide the name until then**

- Subtitles, phone, missions, save files, police and corporate records all show "E".
- Kerem says "E" or "kardeşim". Rıza Kaptan and his father say "evlat".
- Defne, Lara, Büşra and strangers say "E".
- Voice lines that already say "Ceyhun" or "C" are recorded or generated again.
- Store page and trailers must not show the name.

The reveal should establish that the protagonist has been known to the world as E, while the people closest to him know the person behind that name.

**Important continuity rule:** Do not reveal the full name prematurely through ordinary NPC dialogue, mission titles, public introductions, or early character descriptions.

---

# 18. AUDIO, MUSIC, AND VISUAL DESIGN

## 18.1. Audio Identity

The soundscape combines traditional and futuristic Istanbul elements.

Potential audio elements:

- Distorted kemençe.
- Tulum.
- Synthwave.
- Shipyard hammers.
- VHF radio static.
- Ferry and boat engines.
- Seagulls.
- Waves.
- Rain.
- Traffic.
- Drones.

## 18.2. Music by District

| Area | Musical Direction |
|---|---|
| Kadıköy | Underground electronic music and synthwave |
| Tuzla | Industrial electronic music |
| Ataşehir | Sterile corporate electronic music |
| Kuzguncuk | Calm, emotional, locally inspired music |
| Maritime operations | Atmospheric, low-tempo music |

## 18.3. Visual Environment

Important visual elements:

- Neon lighting.
- Holograms.
- Wet asphalt and water reflections.
- Fog.
- Rain.
- Industrial lighting.
- Historical Istanbul architecture.
- Modern skyscrapers.
- Detailed interiors.

The visual identity must remain distinctly Istanbul-inspired.

## 18.4. Existing Audio Kept [3.3]

- Neon FM news and the danger layer in the music.
- Saz, ney and darbuka join the kemençe and tulum.
- Turkish is the main voice language; English subtitles come with the first release.

---

# 19. TECHNICAL INFRASTRUCTURE AND UNITY

## 19.1. Game Engine

**Unity 6 with URP** is the selected engine, and the existing C# project is the base. The game is not restarted.

## 19.2. Planned Technology

| Need | Unity solution |
|---|---|
| Large detailed scenes | LOD models, merged 1 km distant blocks (exists), GPU Resident Drawer if tests show a gain |
| Lighting | Baked light and reflection probes, few real-time lights, ambient occlusion |
| Open-world loading | Existing 250 m streaming system; separate areas for Tuzla and later districts |
| Fog | Height fog and a few light-shaft meshes |
| Physics | Unity physics, already used for vehicles and ragdolls |
| Weak hardware | Render scale with STP or FSR, and Low / Medium / High presets |

## 19.3. Game Modules

| Module | Status |
|---|---|
| Player, interaction, vehicles, traffic, police | Exists |
| Mission, dialogue, relationships | Exists; needs the 24-mission story and choice flags |
| Inventory, loot, cyberware, economy | Exists |
| Hacking | Exists; needs drones, cranes, radar and the puzzle |
| Boats | Exists; needs docking, radar, AIS and Poyraz-IV |
| Save and world state | Exists; needs a version number and new flags |
| Stealth detection | Basic |
| Repair, hydraulics, crane | New |
| Shared control and Blue Echo | New |
| Corporate trust and risk | New |

## 19.4. Development Hardware

| Component | Specification |
|---|---|
| GPU | NVIDIA RTX 2060, 6 GB VRAM |
| CPU | Intel Core i7-10875H, 8 cores / 16 threads |
| RAM | 32 GB |
| Display | 1080p, 143 Hz |

## 19.5. Performance Budget

| Resource | Limit |
|---|---|
| Slowest 1% of frames | 16.7 ms |
| Average frame | 12 ms |
| Visible triangles | 3 million |
| Video memory | 4.5 GB |
| Textures | 2K near, 1K elsewhere |
| Shadow-casting lights | Sun plus 2–4 |
| Full-detail pedestrians | About 20 |
| Game size | Under 100 GB |

Last standalone test (25 December 2026, 1080p): 83–90 FPS on average, but the slowest 1% of frames took 17–20 ms in day, night, driving and the worst Çamlıca view. **Removing that gap is the first task.**

## 19.6. Development Priorities

- Measure the standalone game, not the editor.
- Start with a small playable area and expand step by step.
- Use modular environments, LOD and shared materials.
- Reduce a feature that breaks the budget before starting the next one.
- Use only assets that are free for commercial use; nothing from other games.

---

# 20. VERTICAL SLICE — TUZLA TRANSFER: MANIFEST ZERO

## 20.1. Overview

**Target Duration:** Approximately 15 minutes.

**Purpose:** Demonstrate the game's core mechanics within one playable mission.

The mission follows Ceyhun, Büşra, and Kerem as they infiltrate a secret transfer operation at a Tuzla shipyard.

Their objective is to steal an encrypted manifest containing information about KoraSyn's human experiments.

## 20.2. Mission Flow

```text
Poyraz-IV APPROACH
        |
BÜŞRA AIS / RADAR ANALYSIS
        |
PATROL DETECTION CHECK
        |
STEALTH APPROACH OR ALTERNATIVE ROUTE
        |
DOCKING
        |
CEYHUN: HYDRAULIC / ELECTRICAL REPAIR
        |
KEREM: GANTRY CRANE OPERATION
        |
SHIPYARD INFILTRATION
        |
STEALTH / HACKING / COMBAT OPTIONS
        |
RETRIEVE ENCRYPTED MANIFEST
        |
EVACUATION
        |
RETURN TO POYRAZ-IV
        |
MISSION RESULT
```

## 20.3. Mission Stages

### Stage 1: Sea Approach

Environmental conditions:

- Rain.
- Fog.
- Poyraz-IV controls.
- Radar and AIS systems.
- Büşra's guidance.
- Aegis patrol avoidance.

### Stage 2: Technical Intervention

A hydraulic system is malfunctioning.

The player uses:

- Ceyhun's marine toolkit.
- Electrical repair mechanics.
- Hydraulic interaction.

Kerem operates the crane.

### Stage 3: Infiltration

The player chooses an approach.

Available options include stealth, hacking, and combat.

### Stage 4: Encrypted Disk

The team retrieves the encrypted manifest.

### Stage 5: Escape

The player escapes using the shipyard environment.

Possible environmental elements include:

- Cranes.
- Containers.
- Industrial machinery.
- Environmental obstacles.

The exact enemy layout will be decided during level design.

## 20.4. Vertical Slice Test Criteria

The playable mission must demonstrate:

- Arrival by boat.
- Functional radar and AIS interaction.
- Hydraulic interaction.
- Crane operation.
- At least two different approaches.
- Manifest retrieval.
- Mission-result saving.
- Replay without corrupting mission state.
- **[3.3]** Checkpoints after docking, after the repair and after the manifest.
- **[3.3]** Being detected changes the route but does not fail the mission.
- **[3.3]** Slowest 1% of frames at 16.7 ms or less in rain and fog.
- **[3.3]** A new player finishes it without help.

---

# 21. PRODUCTION PLAN AND PRIORITIES

Durations are rough and assume one part-time person with AI help.

| Phase | Work | Finished when | Rough time |
|---|---|---|---|
| **0. Stable 60** | Street props, memory, shadows, presets | Budget in 19.5 is met | 2–4 weeks |
| **1. New canon** | Names, corporations, choice flags, adapted old content | No early "Ceyhun"; old saves load or reset clearly | 2–3 weeks |
| **2. Technical gameplay** | Repair, hydraulics, radar, AIS, docking, crane, stealth | Each works alone in a test area | 4–6 weeks |
| **3. Vertical slice** | Tuzla and Manifest Zero | All criteria in 20.4 pass | 6–8 weeks |
| **4. Act I** | Missions 1–8 | A new player finishes without help | 3–4 months |
| **5. Act II** | Missions 9–17, first side missions | Choices change later missions | 4–6 months |
| **6. Act III** | Missions 18–24 | All five endings reached in tests | 4–6 months |
| **7. Release** | Voice, balance, settings, licences, outside testers | Full playthrough without a crash | 2–3 months |

## 21.1. Development Priority Table

| Priority | Systems |
|---|---|
| Very High | Stable 60 FPS, mission flags, Poyraz-IV |
| High | Repair, hydraulics, radar, stealth, Kaan's dialogue |
| Medium | Corporate trust and risk, economy balance, relationships |
| Later | Maltepe–Pendik, Aydos–Şile, consoles, full voice acting |

**Rule:** no new district and no new large system before Manifest Zero is finished.

---

# 22. DESIGN STATUS AND OPEN TOPICS

## 22.1. Canonical Decisions

The following decisions are established:

- The setting is Istanbul in 2077.
- Ceyhun is the main protagonist.
- The protagonist publicly introduces himself as E.
- His full name is Ceyhun Efe.
- His full name is revealed late in the story by Kerem or Kaan.
- Kerem, Defne, Büşra, Lara, Kaan, and Elif are major characters.
- The game contains five main corporations.
- PROJECT UFUK and PROJECT MERIDIAN are central to the story.
- SEY-7 is the biochip; Kaan Demir is the person inside it.
- Blue Echo enables neural synchronization.
- Poyraz-IV is the main boat.
- There are five main endings.
- Final C allows Kaan to receive a new body while Ceyhun survives.
- Unity 6 (URP) is the selected engine; Windows PC comes first.
- Existing game content is kept and adapted, not deleted.
- Cafés and playable mini-games are protected content.
- The visual direction is realistic and cinematic.
- Istanbul architecture and maritime culture must be preserved.

## 22.2. Status of Open Design Topics

| Topic | Status in v3.3 |
|---|---|
| Perk tree, hacking rules, Blue Echo, stealth, corporate values | First rules written; tune by playing |
| Economy balance | First rule written; needs real play data |
| NPC schedules | Simple four-part day defined |
| Weapon and vehicle catalogue | Existing content is the base |
| All dialogue branches | Still open; written mission by mission |
| Vehicle physics and day-night cycle | Working versions exist; fine tuning is open |
| Full vehicle modification list | Later |
| Corporation and venue names | Need a trademark check before release |

A written rule is not a finished system. It counts as finished only after it works in the standalone game.

## 22.3. Canon Protection Principles

- Do not rewrite characters or the timeline without a valid reason.
- Do not remove good ideas merely to shorten the document.
- Preserve mission connections.
- Preserve all five endings.
- Do not change the positive outcome of Final C.
- Keep legacy brands under the new corporate structure.
- Do not silently introduce unapproved major characters, corporations, or mechanics.
- Do not copy distinctive content from other games.
- Preserve the protagonist's hidden-name reveal.
- Do not casually expose Ceyhun Efe's full name before the intended story moment.

## 22.4. Sources and Traceability

This document consolidates information from:

- GDD v2.0.
- GDD v3.1.
- Manifest Zero mission design.
- Compatible system and level-design proposals.
- GDD v3.2.
- The Unity project: its GDD v1.0, `HIKAYE.md`, 11 playable story chapters and 3 heists.

The engine decision changed from Unreal Engine 5 to Unity 6 on 25 December 2026.

Unapproved proposals are not canon.

---

# 23. EXISTING GAME CONTENT, ADAPTED

**Rule:** nothing that already works is deleted. It is renamed, moved in the story, or given a new role.

## 23.1. World and Activities

| Existing content | Place in v3.3 |
|---|---|
| Kadıköy, Moda, Kalamış, Üsküdar, Ataşehir, Bostancı | Main map, unchanged |
| Four corporate buildings | KoraSyn, Aegis Marmara, Axiom Tel, BoğazDock; new official signs, old street names kept |
| Implant clinics | Meridyen Nöro's public face |
| Polonez facility: greenhouse, cryo floor, core | KoraSyn's secret MERIDIAN site; finale of *Calm Sea* |
| City's apartment | Second home and backup safehouse |
| BeforeLife, Westport, Hilton, Wyndham, other venues | Kept. BeforeLife is where E meets Lara |
| Five street gangs and district income | Kept, independent of the corporations |
| Gang *Kara Poyraz* and its boss *Reis Poyraz* | Renamed ***Kara Yel*** and ***Reis Karayel***, so "Poyraz" means only the boat |
| Police stars, hired crew, taxi, metro, ferry | Kept. Kerem can later join using the crew commands |
| Cafés, coffeehouses and playable mini-games | **Protected content**, listed in section 23.5 |
| Fishing, races, stray cats, courier jobs | Kept as neighbourhood life |
| Third-person view | Kept as an option; missions are designed for first person |

## 23.2. *Calm Sea* — E's Father (11 existing chapters)

The current main story becomes E's personal chain. It shows the same crime as Kaan's story from another side: what KoraSyn did to one engineer, it later did to 212 sleeping people.

| Chapter | Title | When | Adaptation |
|---|---|---|---|
| 1 | Düz Deniz | After Mission 5 | Defne finds the father's tape |
| 2 | Gece Vardiyası | After Mission 6 | BoğazDock's *Düz Deniz* ship log |
| 3 | Nakaratın Altı | After Mission 7 | Lara hears a hidden voice in her song |
| 4 | Uyku Paketi | After Mission 8 | KoraSyn sample 016 |
| 5 | Borç | **Part of Mission 13** | Kerem's confession and the loan papers |
| 6 | Rozet | After Mission 13 | Sönmez's offer at Aegis |
| 7 | Temizlenmiş Ses | After Mission 14 | Defne's guilt; Axiom Tel archive |
| 8 | Salacak'ta Bir Çay | After Mission 16 | Rıza Kaptan's testimony |
| 9 | Kök | After Mission 19 | Polonez, 212 tubes |
| 10 | Çekirdek | After Mission 19 | The father's voice and the choice |
| 11 | Sabah | After Mission 19 | The morning after |

**Link to the main story:** Kaan recognises the counting voice, because he heard it through the KoraSyn network for eight years. The chain is optional. Its evidence strengthens Mission 21.

**Its four outcomes stay:**

| Outcome | Effect on the main story |
|---|---|
| Wake everyone and broadcast | Strong public evidence; KoraSyn risk rises sharply |
| Let everyone sleep | Quiet ending; no evidence |
| Sell the key | A lot of money; Defne's and Kaan's trust falls |
| Bring the father home in the radio | Needs Kerem and Defne forgiven; his voice joins the dinner in Mission 23 |

## 23.3. Existing Heists

| Heist | Place in v3.3 |
|---|---|
| Taş Devri (jeweller, Suadiye) | Independent job, available from Act I |
| Kiracı Bulut (rent server) | Axiom Tel job, available after Mission 6; deleting the debts raises neighbourhood support |
| Konteyner 212 (container, Salacak) | BoğazDock job; its 300 radios tuned to one channel hint at *Calm Sea* |

## 23.4. Ideas Kept from the Earlier 28-Mission Draft

| Earlier idea | Used in |
|---|---|
| Opening phone call and closing echo | Missions 1 and 24 |
| 94% prediction file | Mission 14 |
| Shared dream of another person's memories | Mission 9 |
| Former participants with different opinions | Mission 19 |
| Turning two corporations against each other | Leverage system, Mission 21 |
| City blackout | Mission 23 |
| Quiet dinner on the boat | Mission 23 |
| Seven donors | Changed: traces of prototypes SEY-1 to SEY-6. All six add a scene with Kaan in Mission 24 |
| "SEY-7 is born from seven people" | **Replaced.** SEY-7 is the biochip and Kaan is the person inside |

## 23.5. Cafés and Playable Mini-Games (Protected)

**Rule:** these stay playable in every version. They may be improved, but not removed, reduced to background decoration, or closed permanently by the story.

| Place | What the player does | Place in v3.3 |
|---|---|---|
| Neighbourhood coffeehouses (kıraathane) | 101 okey, batak, tavla; tea, stove, old TV, regulars | News, rumours and side missions. Büşra, Kaan (by voice) and Eren join the conversations |
| Cızırtı Plak ve Kahve, Moda | Sit, drink coffee, eat dessert, listen to records | Defne's cover business; *Calm Sea* starts here |
| Bayramefendi Osmanlı Kahvecisi | Garden, sand coffee, seating corner | Quiet meetings and dates |
| Buckstar and street cafés | Order, sit, talk | Lara and informant meetings |
| Ejutsu gaming centre | Racing seats, 5v5 match, night waves | Tournament side activity; Axiom Tel runs the network |
| Optimum game hall | Pool, table football, air hockey, darts, rooftop penalties, rhythm training | Play with Kerem and other friends |

**How they matter**

- Playing with a friend opens conversations that are not available elsewhere.
- Regulars remember who won, who bought tea and what the player did in the district.
- During the Mission 23 blackout, one coffeehouse stays open by candlelight and becomes a neighbourhood meeting point.
- After Mission 11, Kaan may comment on a tavla game. He was good at it in the shipyard.
- No mini-game is required for the main story, and none blocks an ending.
- Existing card, tile and board rules stay as they are; later work covers balance, sound and hand animation.

**Vertical slice:** Manifest Zero returns the player to Kadıköy, where a coffeehouse game with Kerem is available straight away.

---

# 24. CHANGES FROM V3.2

| # | Gap or problem in v3.2 | Fix |
|---|---|---|
| 1 | Unreal Engine 5, consoles, path tracing | Unity 6, PC first, clear 60 FPS budget |
| 2 | SEY-7 and Kaan used as one name | Chip and person are named separately |
| 3 | Only Ending C had conditions | Conditions for all five; D is always available |
| 4 | Kaan's fate missing in Ending D | He stays in the chip with Ceyhun |
| 5 | Poyraz-IV had no route from KoraSyn ship to team boat | Taken in Mission 4; officially sunk |
| 6 | Blue Echo appeared in Mission 4 but was developed in Mission 10 | One prototype first, repeatable version later |
| 7 | Mission 18 could reveal the hidden name | Civil record already erased |
| 8 | Two possible name reveals, no scene chosen | Mission 23; the speaker depends on trust |
| 9 | Mission 22 destroyed MERIDIAN before the final choice | It only prepares the command |
| 10 | Mission 20 depended on an optional police chain | Short version for players who skipped it |
| 11 | "The team visits Elif" clashed with Kaan's private request | E goes alone; loan can be refused |
| 12 | Mission chart missed missions and showed an act as a mission | New chart with all 24 |
| 13 | Ending C needs were not tied to missions | Each one names its mission |
| 14 | 32–38 hours over 24 missions, 80–95 minutes each | 12–15 hours first, full vision kept |
| 15 | Corporations had no face | Ferda Arkan and Tuna Saygın |
| 16 | Aegis and BoğazDock colours nearly identical | BoğazDock is now real yellow |
| 17 | Skills, hacking, stealth, Blue Echo, repair and radar had no rules | First rules written |
| 18 | Existing Unity content had no place | Section 23 |
| 19 | Cafés and mini-games were not mentioned | Protected in section 23.5 and listed as activities |

---

# FINAL DESIGN NOTE

**NEON HORIZON: ISTANBUL 2077** is not simply a neon-lit version of Istanbul.

The player repairs boat engines, infiltrates ports, operates cranes, investigates corporate data networks, learns about a friend's consciousness, and lives with the consequences of personal choices.

The identity of the game is built around:

- Istanbul.
- Maritime life.
- Technical expertise.
- Human consciousness.
- Friendship.
- Love.
- Corporate power.
- Freedom.

The protagonist may introduce himself to the world with a single letter:

**E.**

But behind that name is a person whose full identity is known only to those closest to him.

The truth behind that identity becomes part of the story itself.

> **"The city changes. Does humanity remain?"**
