# Between Two Paws — 2D Top-Down Adventure

**Role:** Game Programmer · **Studio:** Eternal Art Games · **Engine:** Unity 6 (2D, C#) · **Duration:** Feb – Jul 2026

A 3-stage 2D top-down adventure in Unity 6 where Paw the cat explores neighborhoods, talks to NPCs, battles NavMesh-driven enemies with claw combos, and collects 4 keys to shatter locked gates.

---

## Core Systems & Technical Impact

### 1. Hitbox Melee Combat & Physics
- **`PlayerMovement`**: Responsive top-down movement using `Rigidbody2D.MovePosition` with clean directional sprite `Flip()`.
- **`PlayerCombat` & `HealthBar`**: Cooldown-gated `Physics2D.OverlapCircleAll` melee attacks (`attackRange = 0.48`, Scene-view Gizmo hitbox) paired with a UI `Slider` health bar for fair hit detection and rapid Inspector tuning.

### 2. 2D NavMeshPlus Pursuit AI & Data-Driven Dialogue
- **`Enemy`**: 2D **NavMeshPlus** `NavMeshAgent` pursuit AI (`detectionRange = 5`, `maxHealth = 3`) with a `Hurt`/`IsDead` animation state machine.
- **`Dialogue`**: Triggered via `KeyCode.I` with Inspector-serialized `speaker[]`, `dialogueWords[]`, and `potraits[]` arrays—enabling non-programmers to author NPC conversations without touching C# code.

### 3. Progression Gates, Timeline Cutscenes & Scene Flow
- **`KeyManager`**: Tracks a `0/4` `TMP_Text` key counter and shatters the locked `RockDoor` once all keys are collected.
- **`ChangeSceneOnTimer` & `MainMenu`**: Supports **8+ Unity Timeline cutscenes** (`PlayableDirector`) with `KeyCode.E` instant skip to streamline narrative pacing while keeping replayable runs fast.

---

## Repository Structure

```text
between-two-paws/
├── Script/
│   ├── PlayerMovement.cs
│   ├── PlayerCombat.cs
│   ├── Enemy.cs
│   ├── Dialogue.cs
│   ├── KeyManager.cs
│   ├── HealthBar.cs
│   ├── ChangeSceneOnTimer.cs
│   └── MainMenu.cs
└── README.md
```

---

## Tech Stack
- **Engine:** Unity 6 (2D, NavMeshPlus, Unity Timeline, TextMeshPro)
- **Language & IDE:** C#, Visual Studio Code
- **Version Control:** GitHub

---

## Play & Contact
- **Playable Build (itch.io):** [raihanrizkyhermawan.itch.io/between-two-paws](https://raihanrizkyhermawan.itch.io/between-two-paws)
- **GitHub:** [github.com/raihan386](https://github.com/raihan386)