# Eden Avrahami – Guinea Pig Run

## Overview

**Ever wondered what it’s like to be a guinea pig in a petting zoo?**  
Well, wonder no more — because it’s *terrifying*. 

In **Guinea Pig Run**, you play as an innocent, sleepy guinea pig who just wants to nap…  
but a determined little girl has declared you her new best friend.  
Run, dodge, and fire hay bullets to survive her unstoppable affection.

---

## 🔗 Links

- 🎮 [Play the Game](https://edenavra.itch.io/guinea-pig-run)
- 📹 [Gameplay Video](https://youtu.be/J5Na6o_aocA)
- 💻 [Code Review Video](https://youtu.be/cuXwpjD0t4I)
- 🧾 [UML Diagram](Assets/_EABL/Docs/EABL_GameplayFlow-EABL_Gameplay_Architecture___UML_Class_Diagram.png)

---

## 🎮 Instructions

- **Move**: Arrow Keys
- **Shoot Hay**: When standing still
- **Drink Water (Speed Boost)**: Walk over water ponds
- **Collect Hay (for shooting)**: Walk over hay piles
- **Goal**: Survive all three boss phases and defeat the girl before she catches you.

---

## 📖 Story

You are a humble guinea pig, living your best life at the local petting zoo.  
Your only dream: peace, quiet, and maybe a nap in the hay.

Unfortunately, a small human has other plans. She wants to *hug you forever*.  
Armed with your wits, hay ammo, and hydration, you must fight for your personal space — and your right to sleep. 😴

---

## 🐹 Player Mechanics

### Movement
Move freely around the petting zoo, dodge attacks, and collect hay or water to stay alive.

### Attack
- **Hay Bullets** – Fired in short bursts to deal damage. Automatically refilled by stepping over hay piles.

### Power-ups
- **Water Bowl** – Temporarily increases your movement speed.
- **Hay Stack** – Refills your ammo supply.

---
## 🐦 Enemies – The Ostriches

Not all danger comes from the girl — the petting zoo itself has turned against you!  
During the second boss phase, the barn bursts open, releasing **stampeding ostriches** that can **trample the guinea pig**.

- These enemies move in **straight lines**, adjusting direction to head toward the player.
- Each one can **withstand two hits** from hay bullets before disappearing.
- If they collide with an obstacle or the hay bullets, they **change direction** towards the guinea pig.
- If they hit the guinea pig, they can cause serious damage.
---

## 👧 Boss – The Girl

### Attack Phases
1. **Phase 1 - Carrot Toss:**  Throws vegetables with suspicious precision.

2. **Phase 2 - Barn Chaos:**  Opens the barn and summons stampeding ostriches.
3. **Phase 3 - Cuddle Chase:**  Runs directly toward the guinea pig, attempting to catch (and smother) it, using AI to do so.

---
## 🏁 Win Condition

Defeat the girl by depleting her health bar across all three phases.  
If she catches you… prepare for the ultimate squeaky defeat (and a very tight hug). 🫣

---

## 🌾 Level Design

- **Arena**: A petting zoo environment with soft terrain, fences, hay piles, and water ponds.
- **Dynamic Hazards**: Moving ostriches, thrown carrots, and shifting boss behavior per phase.
---

## 🎨 Art

- Colorful, pixel-art style 2.5D sprites.
- Smooth character motion via **bone-based animations** and sprite sheet animations.
- **VFX Graph** used for power-up effects, particles, and victory/defeat screens.

---

## 🔊 Sound

### Music
- Playful and upbeat soundtrack representing the “battle between nap and chaos.”

### Effects
- Distinct SFX for player, enemies and boss hits.
- Victory and defeat jingles for comedic contrast.

---

## 🧩 UI

- Clear health bars for the guinea pig, the ostriches and the girl.
---

## ⚙️ Technical Highlights

- Multi-phase **boss AI system** with dynamic transitions.
- **Event-based loader** that transitions seamlessly between scenes.
- **Power-up mechanics** that modify player stats in real time.
- **Animation rig** using bones for smooth motion.
- **VFX Graph integration** for stylized visuals and feedback.

---

## 🌈 Inspiration

- Inspired by my sister, who once hugged a guinea pig a little too hard at the Holon petting zoo.
---

## 🧾 UML Diagram

The following UML diagram provides an overview of the **main gameplay systems** in *Guinea Pig Run*, focusing on the player, boss, power-ups, and core managers that control game flow, sound, and events.

![EABL Gameplay Architecture – UML Class Diagram](Assets/_EABL/Docs/EABL_GameplayFlow-EABL_Gameplay_Architecture___UML_Class_Diagram.png)

---

## 💡 Notes

- Developed in Unity 2D with C#
- Created within the Department of Visual Communication at Bezalel Academy of Arts and Design, in collaboration with The Hebrew University of Jerusalem

