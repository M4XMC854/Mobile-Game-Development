# Lucky Break (Placeholder name)

**A mobile dice-based game developed in Unity.**

## 1. Overview

[Lucky Break] is a mobile dice game where players roll dice, collect dots and coins, buy upgrades, roll sixes and progress through increasingly challenging rounds.

Players must reach the required number of sixes while managing their available rolls and making use of upgrades to improve their chances of success.

The game features a progression system, an in-game currency, an upgrade shop and multiple rounds of gameplay.

## 2. Development Requirements

### Software
- **Game engine:** Unity [6000.3.27f2]
- **Target platform:** [iOS]
- **Programming language:** C#

## 3. Opening the Project

1. Download or clone the project repository.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Navigate to the downloaded project folder.
5. Open the project using Unity [6000.3.27f2].
6. Allow Unity to finish importing the project.
7. Open the main game scene.
8. Press Play in the Unity Editor to run the game.

## 4. Building the Game (iOS)

To create an iOS build of the game:

1. Open the project in Unity.
2. Navigate to **File → Build Profiles**.
3. Select **iOS** as the target platform.
4. Select **Switch Platform** if iOS is not already the active platform.
5. Ensure all required scenes are included in the build.
6. Check the Player Settings, including the bundle identifier and other relevant iOS settings.
7. Select **Build** and choose an output location.
8. Open the generated Xcode project on a Mac using Xcode.
9. In Xcode, select the appropriate development team and configure code signing.
10. Select the target iOS device and build the project.

**Note:** Building and signing the final iOS application requires macOS and Xcode.

## 5. Installing the Game (iOS)

To install the game on an iOS device:

### Using Xcode

1. Connect an iPhone or iPad to a Mac.
2. Open the generated Xcode project.
3. Select the connected device as the build destination.
4. Ensure the development team and code signing settings are configured.
5. Select **Run** in Xcode.
6. Wait for the application to build and install on the device.
7. Launch the game from the device's home screen.


## 6. Gameplay and Controls

The objective is to reach the required number of sixes in each round, within the given amount of rolls.

Players can:
- Roll the dice to generate random results.
- Work towards the sixes target for the current round.
- Manage their remaining rolls.
- Earn dots and coins through progression.
- Purchase upgrades to improve gameplay.
- Progress through rounds and increasingly challenging stages.

Controls:
- Swipe to roll the dice
- tap is used for every other control in the game
- Tap can be used for roll as well by changing the swipe to roll setting on the settings page.

## 7. Save System

Saving occurs for all required information such as:
- Currency
- round progress
- settings
- upgrades

Saving occurs whenever the game is interrupted, backgrounded or quit. This ensures the game always saves when the player may quit the game to ensure the player is right where they left off.

To create the save system the foundation of the code is from Lab 07 of module Mobile Development.

## 8. Asset Acknowledgements / References

A separate references document is provided alongside this project. It contains the full list of third-party assets, packages, tutorials and adapted code used during development, including their respective sources and licences.
You can find this in the same location as this READ.ME file, it is named References.txt

## 9. Known Issues

See the Milestone 3 release notes for the prioritised list of known faults, their severity and whether they are planned to be addressed before the final January release.

---

**Project:** [Lucky Break]  
**Engine:** Unity [6000.3.27f2]  
**Release:** Milestone 3 Release Candidate
