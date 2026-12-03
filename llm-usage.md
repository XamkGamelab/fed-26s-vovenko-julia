# LLM Usage Record

This record covers meaningful LLM assistance across the development of Little Stonewood. The **Prompt** fields are in English. When several back-and-forth messages addressed the same task, the prompt is a concise English translation/summary of that exchange rather than a verbatim transcript. I made the project changes in Unity and reviewed the results there; the assistant did not independently run the project.

## Entry 1 — Building placement and the core management loop

- **Date:** 2026-10-29
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Building placement, building data, resource costs, grid occupancy, and the existing game architecture.
- **Purpose:** Extend the baseline management game so buildings can be selected and placed on the grid while checking placement rules and resource costs.
- **Prompt:** “Help me connect building selection and grid placement to the existing game systems. A placement should check occupied cells and available resources, then create and register the building.” (English summary of the related prompts.)
- **Output:** The assistant explained how the cursor, simulation manager, building data, resource system, and grid can share responsibilities in the placement flow.
- **Usage:** I used this guidance while working with the existing game scripts and building data assets. The placement rules and values were configured for the project rather than left as generic examples.
- **Verification:** I placed buildings in Play Mode and observed placement messages in the Unity Console. I also used the game to check that placement and resource displays worked together.
- **My understanding:** The simulation manager coordinates placement, while building data holds per-building settings and the grid tracks occupied cells. The placement code must validate requirements before spending resources and registering the new building.

## Entry 2 — Construction visuals and effects

- **Date:** 2026-10-29
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Construction progress visuals and the placement, construction, and completion particle effects.
- **Purpose:** Connect visual feedback to the building lifecycle without adding a separate construction simulation.
- **Prompt:** “Help me make construction progress and particle effects respond to the building's existing construction state, using the project's event-based structure.” (English summary of the related prompts.)
- **Output:** The assistant described separating gameplay state from presentation, and having visual components respond to building or game events.
- **Usage:** I used the guidance while setting up the construction visual/effect scripts and assigning effect prefabs to buildings.
- **Verification:** I observed building placement and construction in Play Mode. Later, I adjusted particle prefab direction after noticing that some effects were difficult to see from the gameplay camera.
- **My understanding:** Construction timing belongs to the building/simulation logic. The visual effect should react to that state, so changing an effect does not change the production or construction rules.

## Entry 3 — Save and load

- **Date:** 2026-11-05
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Persistence for resources and placed buildings.
- **Purpose:** Understand how to save persistent game data and recreate the runtime game state when loading.
- **Prompt:** “Help me structure save and load for resources and buildings. Which data should be serialized, and how should buildings be restored without saving runtime object references?” (English summary of the related prompts.)
- **Output:** The assistant explained separating persistent data from runtime objects, serializing state as JSON, and rebuilding scene objects from saved building data.
- **Usage:** I used this explanation while implementing the project's save/load flow and building state capture and restoration.
- **Verification:** I used the save/load controls in the project and checked that saved resources and buildings were restored. The project code also checks grid occupancy when restoring buildings.
- **My understanding:** A save file should contain values needed to reconstruct the game, such as resource amounts, building types, and grid positions, rather than references to live Unity objects. Each system is responsible for serializing and restoring its own state.

## Entry 4 — Main menu, pause menu, and UI presentation

- **Date:** 2026-11-12
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Main menu and pause-menu UI in `StagingScene`.
- **Purpose:** Arrange and connect the menu controls while keeping the game HUD and pause interface usable.
- **Prompt:** “Help me set up the menu and pause controls in the existing scene, including Play, Pause, Save Game, and Load Game.” (English summary of the related prompts.)
- **Output:** The assistant provided Unity UI setup guidance and explanations for connecting button actions to the existing managers.
- **Usage:** I arranged the menu elements and assigned the existing button artwork and controls in Unity.
- **Verification:** I viewed the menu in Game view and used the available menu controls in Play Mode.
- **My understanding:** UI buttons should call the responsible game or UI manager methods, while the game-state system controls whether gameplay is active or paused.

## Entry 5 — Production chain, placement requirements, and day/night behavior

- **Date:** 2026-11-19
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Woodcutter, Quarry, and Smelter configuration and production behavior.
- **Purpose:** Make building types form a connected resource loop and ensure their placement and operation have gameplay consequences.
- **Prompt:** “Help me configure a production chain where the Woodcutter produces Wood, the Quarry produces Stone, and the Smelter consumes Wood and Stone to produce Metal. The Woodcutter and Quarry should need nearby world resources, and production should pause at night.” (English summary of the related prompts.)
- **Output:** The assistant helped reason about connecting building configuration, input/output resources, placement checks, and day/night production state.
- **Usage:** I configured the building data and worked on the corresponding placement and simulation behavior in the project.
- **Verification:** I checked the building data in the Inspector and observed resource and production state in Play Mode. I also checked the placement feedback when the required nearby resource was missing.
- **My understanding:** The Smelter links the two gathered resources to Metal. The placement conditions make map position matter, while the day/night state changes when production can progress.

## Entry 6 — Building upgrades and cursor instructions

- **Date:** 2026-11-26
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Building upgrades, upgrade indicators, cursor input, and player instructions.
- **Purpose:** Add a meaningful use for Metal and make the upgrade interaction understandable to the player.
- **Prompt:** “Help me implement building upgrades that spend Metal and improve production, show when a building can be upgraded, and explain that the world cursor must be over the building when the player clicks.” (English summary of the related prompts.)
- **Output:** The assistant discussed connecting the upgrade action to the cursor/building selection flow and making the interaction condition clear in the tutorial text.
- **Usage:** I implemented/configured the upgrade interaction and added the cursor-hover instruction to the in-game controls. The upgrade remains tied to clicking a completed building under the world cursor.
- **Verification:** I tried the interaction in Play Mode. The in-game instruction now says to move the cursor over a completed building with a green arrow before left-clicking.
- **My understanding:** The cursor position determines which building receives the upgrade. The arrow and instruction communicate the condition; the upgrade system spends Metal and changes production speed.

## Entry 7 — Removing the locked-land prototype

- **Date:** 2026-12-03
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Project scope and the locked-land purchasing feature.
- **Purpose:** Determine whether land purchasing was needed to meet the project requirements.
- **Prompt:** “Should we drop the locked-land feature? It does not seem to relate to the project requirements.” (Translated from Russian.)
- **Output:** The assignment requires a student-selected extension but does not require land purchasing. Building upgrades are a suitable management extension.
- **Usage:** I decided to remove the locked-land feature and keep the building-upgrade mechanic as my student-selected extension.
- **Verification:** I compared the suggestion with the assignment brief. I then checked the game after removing the land overlay; the assistant did not independently inspect the final project files.
- **My understanding:** The upgrade mechanic adds a resource-management decision because Metal can be spent to improve building production. Land purchasing was optional and was not needed to satisfy the brief.

## Entry 8 — Particle direction and one-shot effects

- **Date:** 2026-12-03
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** `PlacementPuff`, `ConstructionDust`, and `ConstructionComplete` particle prefabs.
- **Purpose:** Make construction particles spread visibly around buildings, in a one-shot effect, instead of appearing to move only vertically in the gameplay view.
- **Prompt:** “The effect spreads strictly vertically, so it is barely visible. The placement puff should spread around the building like a funnel. Both the puff and construction dust should spread this way, but play once instead of looping.” (Translated and condensed from the exchange.)
- **Output:** The assistant suggested checking the particle system's cone shape, local orientation, and looping/one-shot settings.
- **Usage:** I changed the particle prefab settings in Unity. I reported that one effect worked while another still looped, and that the completion effect initially moved downward. I later reported that the result seemed okay.
- **Verification:** I observed the effects in Unity and used their visible direction in the Scene/Game view to identify the remaining problem. The assistant did not inspect the final prefab settings or verify the final build.
- **My understanding:** A cone emitter's orientation controls the direction of its spread. The effect needs to be checked from the gameplay camera view, since its direction can look different from another Scene view angle.

## Entry 9 — Audio fixes and smelter sound

- **Date:** 2026-12-03
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Construction hammer audio at night and Smelter production audio.
- **Purpose:** Stop the construction hammer sound from continuing at night and add a production sound for the Smelter.
- **Prompt:** “The construction hammer sound does not stop at night, and the Smelter has no production sound. Help me fix both issues and find a suitable free sound.” (English summary of the related prompts.)
- **Output:** The assistant discussed stopping the relevant audio source during the night transition, assigning a separate sound to metal production, and finding a suitable clip.
- **Usage:** I found/imported `SFX_smelter.mp3` and worked on the sound assignments and behavior in Unity.
- **Verification:** I reported that the audio seemed okay after trying the game. The assistant did not independently listen to or test the final build.
- **My understanding:** Each sound source needs to follow the intended day/night behavior. Metal production needs its own clip assignment instead of reusing the Woodcutter or Quarry sound.

## Entry 10 — Exit button artwork and behavior

- **Date:** 2026-12-03
- **Model:** ChatGPT - GPT-6 (Codex), with the image-generation tool.
- **Target:** Pause-menu exit button artwork and behavior.
- **Purpose:** Add a way to close the game and make the new button match the existing Load Game and Save Game buttons.
- **Prompt:** “Add a button to close the game in this menu and draw an image for it.” Then: “The new button image looks visually different; make it match the others.” (Translated from Russian.)
- **Output:** The assistant generated revised Exit Game button artwork based on the provided menu-button references and explained how to connect a quit action in Unity.
- **Usage:** I used the generated image for the exit button and followed the Unity setup guidance. I said the feature was basically ready.
- **Verification:** I reviewed the artwork in the Unity project. I did not provide a separate confirmation that the quit action was tested in the final standalone build.
- **My understanding:** The button should close the standalone game; in the Unity Editor, its equivalent behavior is to stop Play Mode.

## Entry 11 — Windows build packaging and GitHub Release

- **Date:** 2026-12-03
- **Model:** ChatGPT - GPT-6 (Codex)
- **Target:** Windows build archive and GitHub Release.
- **Purpose:** Identify which files belong in the build ZIP and what to enter on the GitHub Release page.
- **Prompt:** “What should I put in the ZIP?” and “I need to make a release, but I do not know what to write.” (Translated from Russian.)
- **Output:** The assistant explained that the executable must stay with the build's data folder and runtime files, and suggested concise release notes.
- **Usage:** I archived the complete Windows build folder and published a GitHub Release titled `Little Stonewood 0.1.0`, tagged `v0.1.0`, with `LittleStonewood_Windows.zip` attached.
- **Verification:** I checked the published release page and confirmed that the ZIP was listed as a downloadable asset.
- **My understanding:** The executable depends on its adjacent Unity data and runtime files, so they need to be distributed together. The Moodle submission asks for the URL of the final repository commit, while the release page provides the game download.
