# NEON HORIZON: ISTANBUL 2077
## MASTER GAME DESIGN DOCUMENT
**Version:** 3.2 — Consolidated Master Version  
**Setting:** Istanbul, 2077  
**Genre:** Open-World Cyberpunk Action RPG  
**Engine:** Unreal Engine 5  
**Target Platforms:** PC, PlayStation 5, Xbox Series X/S  
**Camera:** First-Person  
**Main Story Target:** 32–38 hours  
**Side Content Target:** 20+ hours  
**Status:** Consolidated design document. Detailed technical implementation of certain systems will be finalized during development.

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
19. Technical Infrastructure and Unreal Engine 5
20. Vertical Slice: Tuzla Transfer — Manifest Zero
21. Production Plan and Priorities
22. Design Status and Open Topics

---

# 1. PROJECT IDENTITY AND DESIGN PHILOSOPHY

## 1.1. Game Identity

**NEON HORIZON: ISTANBUL 2077** is an open-world action RPG set in a technologically advanced, corporate-controlled version of future Istanbul.

The game combines character-driven storytelling, maritime culture, technological ethics, personal relationships, and corporate control over society.

The player controls a maritime technician with practical technical field experience. Known publicly as **E**, the protagonist becomes involved in a corporate conspiracy after an experimental SEY-7 processor, containing fragments of Kaan Demir's consciousness, becomes integrated into his neural interface.

Their involuntary partnership gradually develops into a complex relationship involving trust, identity, friendship, and the right to exist.

The protagonist's true identity is deliberately concealed from the player and the people he meets. His complete name is revealed only later in the story.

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

Path tracing is an aspirational visual target, not a mandatory requirement for the entire game.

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

## 4.3. Corporate Color Identities

| Corporation | Main Colors | Color Reference |
|---|---|---|
| KoraSyn | Ice white, clinical blue | `#00E5FF` |
| Aegis Marmara | Matte anthracite, industrial orange | `#FF3D00` |
| Axiom Tel | Dark navy, electric blue | `#1A237E` |
| BoğazDock | Gunmetal, construction yellow | `#FF5722` |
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

## 5.5. Lara

**Role:** Senior KoraSyn data security analyst.

Lara discovers information about PROJECT MERIDIAN.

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

## 5.6. Kaan Demir / SEY-7

**Role:** Former Tuzla chief engineer; fragmented consciousness inside SEY-7.

Kaan worked as a chief engineer in Tuzla during the 2050s.

He investigated the dangers of autonomous systems and the deaths of workers.

KoraSyn eventually targeted him and copied fragments of his consciousness into an experimental processor.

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

An experimental processor containing fragmented parts of Kaan Demir's consciousness.

### Blue Echo

An experimental capsule that temporarily changes the neural synchronization between Ceyhun and Kaan.

### PROJECT REBIRTH

A project designed to transfer digital Kaan into a physical biosynthetic body.

## 6.2. Chronological Timeline

| Period | Event |
|---|---|
| 2050s | Kaan works as a chief engineer in Tuzla. |
| 2050s | Kaan investigates autonomous system failures and worker deaths. |
| Approximately 25 years before 2077 | Kaan and Elif are together. |
| 2077 | Ceyhun encounters SEY-7. |
| 2077 | PROJECT MERIDIAN is gradually exposed. |
| 2077 | The story reaches one of five possible endings. |

Exact dates and character birth years are not mandatory canon details at this stage.

---

# 7. MAIN MISSION CHAIN

## ACT I — SALTY TRACE
**Target duration: Hours 1–8**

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

### Mission 2: Emergency Call

An emergency call arrives from a disabled KoraSyn cargo vessel near Tuzla.

The vessel is identified as **Poyraz-IV**.

### Mission 3: Dead Shipment

The protagonist boards the vessel.

Findings:

- The crew is dead.
- Ship systems are damaged.
- Cargo records have been altered.
- Evidence of neural experiments is discovered.

SEY-7 activates and becomes integrated into the protagonist's neural interface.

### Mission 4: Voice of the Raven

The protagonist begins hearing Kaan.

Aegis attacks the vessel.

Blue Echo becomes involved, and the player must escape by sea.

### Mission 5: The Chip That Cannot Be Removed

Kerem and Büşra investigate the processor.

They discover that removing it could damage the protagonist's brainstem.

The identity of Kaan begins to emerge.

### Mission 6: Altered Manifest

Büşra discovers forged cargo records.

The connection between BoğazDock and KoraSyn becomes clearer.

### Mission 7: Woman in the Tower

The protagonist meets Lara.

She is hiding information about her corporation.

### Mission 8: First Trust

Ceyhun and Kaan begin cooperating.

The mission establishes that Kaan cannot simply take control of the protagonist without permission.

---

## ACT II — TWO MINDS, ONE SHORE
**Target duration: Hours 8–26**

### Mission 9: Lost Memories

The player investigates Kaan's past through shipyard records and historical evidence.

### Mission 10: Blue Echo

Büşra and Defne develop a way to synchronize Ceyhun and Kaan.

### Mission 11: Manifest Zero

A secret transfer involving BoğazDock and Aegis must be infiltrated.

Team roles:

- Büşra handles signals and cameras.
- Kerem operates cranes.
- Ceyhun infiltrates from the sea.
- Kaan assists with security systems.

The team steals an encrypted manifest.

Afterward, Kaan asks to borrow the protagonist's body for one night so he can see Elif.

### Mission 12: House in Kuzguncuk

The team visits Elif.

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
**Target duration: Hours 26–38**

### Mission 18: Exposed Target

KoraSyn exposes Ceyhun and SEY-7.

Consequences include:

- Aegis checkpoints.
- Increased drone patrols.
- Communication restrictions.

### Mission 19: Old Workers

The player gathers evidence proving that Kaan was deliberately targeted.

### Mission 20: Final Testimony

The Eren Kaya police mission chain reaches its central stage.

### Mission 21: Price of Records

The player combines information gathered by:

- Elif.
- Büşra.
- Lara.

The player chooses whether to disclose, conceal, or use the evidence.

### Mission 22: Ataşehir Data Core

The player infiltrates the corporate data center with Lara.

Kaan's key can be used to destroy PROJECT MERIDIAN.

### Mission 23: Final Tuzla Operation

The final data-transfer facility is located on top of an old shipyard.

### Mission 24: Final Decision

The player's final outcome depends on:

- Corporate relationships.
- Character relationships.
- Evidence collected.
- Trust between Ceyhun and Kaan.
- PROJECT REBIRTH progress.

Five main endings are possible.

**Design note:** The mission sequence is not a rigid prerequisite chain. Side missions and character quests branch throughout the story.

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

# 9. MISSION CONNECTIONS AND CHOICE SYSTEM

## 9.1. Main Mission Flow

```text
Last Shift
    |
Emergency Call
    |
Dead Shipment
    |
SEY-7 Activation
    |
Voice of the Raven
    |
The Chip That Cannot Be Removed
    |
Altered Manifest
    |
Woman in the Tower
    |
First Trust
    |
Manifest Zero
    |
    +-------------------------+
    |                         |
House in Kuzguncuk      Debt and Workshop
    |                         |
    +------------+------------+
                 |
        Two Minds, One Shore
                 |
        Plan for a Second Life
                 |
           Exposed Target
                 |
          Ataşehir Data Core
                 |
        Final Tuzla Operation
                 |
           Final Decision
                 |
       +----+----+----+----+
       |    |    |    |    |
       A    B    C    D    E
```

This is a high-level narrative overview, not a mandatory linear mission progression.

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

## ENDING A — RAVEN'S FREEDOM

Ceyhun gives Kaan full control.

Kaan destroys KoraSyn and PROJECT MERIDIAN.

Fragments of consciousness spread across global networks.

However, Ceyhun's biological body enters a permanent vegetative state.

Elif cares for him in Kadıköy.

**Central theme:** Kaan gains freedom at the cost of Ceyhun.

## ENDING B — TWO MINDS, ONE LIFE

The player makes a deal with KoraSyn.

Kaan is frozen as a stable subroutine.

Ceyhun receives a new identity and financial compensation.

He can live comfortably, but Kaan remains only as a voice.

**Central theme:** Safety is chosen over freedom.

## ENDING C — LAST ECHO: A SECOND LIFE

<badge color="success">Both characters survive</badge>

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

- Defne's PROJECT REBIRTH quest.
- Kerem's mechanical prototype.
- Büşra's identity integrity system.
- Lara's corporate files.
- Elif's records.
- High trust between Ceyhun and Kaan.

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

Corporate control weakens, but a power vacuum attracts new groups.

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

Perk scoring, progression triggers, and the final skill tree will be designed and balanced during development.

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

## 13.2. Blue Echo

Blue Echo temporarily synchronizes the neural patterns of Ceyhun and Kaan.

Possible effects include:

- Access to Kaan's technical skills.
- Scanning cybernetic weaknesses.
- Altered time perception.
- Access to military encryption systems.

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

Exact models and statistics have not yet been finalized.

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

Exact equipment models and statistics have not yet been decided.

## 15.2. Economy

The economy uses three primary resource categories.

| Resource | Purpose |
|---|---|
| Company Credits | Official purchases and services |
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

Numeric economic balance will be designed during development.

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

## 17.2. Major Character Conversations

The target is approximately 20–30 authored conversation topics for major characters.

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

---

# 19. TECHNICAL INFRASTRUCTURE AND UNREAL ENGINE 5

## 19.1. Game Engine

**Unreal Engine 5** is the selected game engine.

Previous Unity 6.7 agent drafts do not change this decision. They may only be considered as design references when relevant and approved.

## 19.2. Planned Technology

Potential UE5 technologies include:

- Nanite.
- Lumen.
- World Partition.
- HLOD.
- Texture Streaming.
- Volumetric Fog.
- Chaos.

## 19.3. Suggested Game Modules

- Player Controller.
- Interaction System.
- Mission System.
- Dialogue System.
- Relationship System.
- Reputation System.
- Inventory System.
- Vehicle System.
- Boat System.
- Hacking System.
- Blue Echo System.
- Save System.
- World State System.

This is a proposed architecture. Detailed Blueprint and C++ implementation decisions will be made during development.

## 19.4. Development Hardware

Current development hardware:

| Component | Specification |
|---|---|
| GPU | NVIDIA RTX 2060, 6 GB VRAM |
| CPU | Intel 10th-generation H-series i7 |
| RAM | 32 GB |
| Display | 1080p |

## 19.5. Development Priorities

- Start with a small playable area.
- Use modular environments.
- Optimize textures and VRAM usage.
- Implement LOD and HLOD.
- Avoid unnecessarily oversized materials.
- Profile performance regularly.
- Expand the world incrementally.

Path tracing is not required for the development baseline.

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

---

# 21. PRODUCTION PLAN AND PRIORITIES

## 21.1. Production Stages

### Stage 1 — Core Gameplay

- First-person movement.
- Interaction.
- Mission system.
- Dialogue.
- Inventory.

### Stage 2 — Maritime Systems

- Poyraz-IV prototype.
- Boat physics.
- Docking.
- Radar and AIS.
- Repair mechanics.

### Stage 3 — Technical Gameplay

- Electrical puzzles.
- Hydraulics.
- Crane operation.
- Hacking.
- Environmental interaction.

### Stage 4 — Characters and Story

- Ceyhun.
- Kerem.
- Büşra.
- Lara.
- Kaan.
- Dialogue and relationship systems.

### Stage 5 — Vertical Slice

Implement Manifest Zero as a playable mission.

### Stage 6 — World Expansion

Expand the following districts:

- Kadıköy.
- Tuzla.
- Üsküdar.
- Ataşehir.
- Other planned areas.

### Stage 7 — Content Production

- Main missions.
- Side missions.
- Police missions.
- Character missions.
- Final missions.

### Stage 8 — Optimization and Quality

- Performance.
- Save systems.
- Mission testing.
- NPC behavior.
- Visual quality.
- Audio quality.

## 21.2. Development Priority Table

| Priority | Systems |
|---|---|
| Very High | Player movement, interaction, mission system, Poyraz-IV |
| High | Electrical and hydraulic gameplay, hacking, dialogue, choices |
| Medium | Relationships, economy, vehicle catalog |
| Later | Large-scale open-world expansion |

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
- SEY-7 contains fragments of Kaan's consciousness.
- Blue Echo enables neural synchronization.
- Poyraz-IV is the main boat.
- There are five main endings.
- Final C allows Kaan to receive a new body while Ceyhun survives.
- Unreal Engine 5 is the selected engine.
- The visual direction is realistic and cinematic.
- Istanbul architecture and maritime culture must be preserved.

## 22.2. Design Targets Not Yet Fully Implemented

The following systems still require detailed design and implementation:

- Detailed vehicle physics.
- Economy balance.
- Perk tree.
- NPC schedules.
- Complete day-night system details.
- Numeric corporate reputation.
- Full vehicle modification list.
- Weapon and equipment catalog.
- Hacking puzzle rules.
- All dialogue branches.
- Blueprint implementations.

These topics must not be presented as finalized technical systems until they are actually designed and implemented.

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

Unity agent proposals do not supersede the Unreal Engine 5 decision.

Unapproved proposals are not canon.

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
