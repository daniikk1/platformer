<img width="1382" height="670" alt="image" src="https://github.com/user-attachments/assets/efe09145-b5e0-41b9-bd74-c0be449c55de" /># Little Knight

2D pixel-art action platformer for Android built in **Unity 6** with **C#**, **URP**, **Shader Graph**, local save system, and **Google AdMob** integration.

---

## Key Features
* **Combat & Movement:** responsive 2D platforming, jumping, shooting, knockback/invulnerability frames, camera screen-shake, and pixel-art animations (`PlayerMovement`).
* **Enemies & Progression:** multiple enemy types (`SimpleEnemy`, `SkeletonArcher`, `Lancer`), level completion screen (`LevelCompletePanel`), scene progression (`LevelManager`), and persistent save data (`SaveManager`).
* **Visual Polish & Performance:** dissolve death shader via `MaterialPropertyBlock`, URP post-processing, and object pooling (`ObjectPool`) for projectiles and effects.
* **Monetization (AdMob):**
  * **Banner** in the main menu.
  * **Interstitial** between levels with a `180s` cooldown.
  * **Rewarded** ad for player resurrection (`RevivePanel`), granting revival strictly inside the reward callback.

---

## Tech Stack & Build Configuration
* **Engine:** Unity 6 (2D / URP)
* **Language:** C# (Visual Studio)
* **Target Platform:** Android (`IL2CPP`, `ARM64`, `.apk` & `.aab` builds)
* **Ads SDK:** Google Mobile Ads Unity Plugin (`v11.7.0`, test Ad Unit IDs)

---

## Project Structure & Documentation
* `Assets/Scripts/` — gameplay, UI, audio, save system, `LevelManager`, `AdManager`, and `PlayerMovement`.
* `Assets/Scenes/` — main menu and playable levels.
* `DECISIONS.md` — key architectural, technical, and gameplay decisions.
* `privacy-policy.html` — privacy policy page published via GitHub Pages: `https://daniikk1.github.io/platformer/privacy-policy.html`

---

## How to Run & Build in Unity
1. Clone the repository and open the project folder in **Unity 6**.
2. Open the main menu scene and verify that `AdManager` is present.
3. Check **Assets -> Google Mobile Ads -> Settings** to ensure the official test Android App ID is configured (`ca-app-pub-3940256099942544~3347511713`).
4. Switch target platform to **Android** (`IL2CPP`, `ARM64`) in **Build Profiles** and build `.apk` or `.aab` outside the repository.

---

## Author & Links
* **Author:** [Даниял / daniikk1]
* **Privacy Policy:** `https://daniikk1.github.io/platformer/privacy-policy.html`
* **Contact:** `daniyal.khussainov@narxoz.kz`
