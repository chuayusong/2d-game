# 2D Platformer Game - Setup Instructions

This document provides the setup instructions for the 2D platformer game scripts.

## 1. Project Setup

1.  Create a new 2D project in Unity.
2.  Create a `Scripts` folder in your `Assets` directory.
3.  Copy all the C# script files (`PlayerMovement.cs`, `CameraController.cs`, `GameManager.cs`, `EnemyAI.cs`, `Item.cs`, `Inventory.cs`, `PlayerCombat.cs`, `PlayerStats.cs`) into the `Assets/Scripts` folder.
4.  Create the following tags: "Ground", "Enemy", "Item".
5.  Create a new layer named "Enemy" and assign it to your enemy prefabs.

## 2. Player Setup

1.  Create a 2D sprite for your player.
2.  Add a `Rigidbody2D` component to the player sprite.
3.  Add a `BoxCollider2D` component to the player sprite.
4.  Attach the following scripts to the player sprite:
    *   `PlayerMovement.cs`
    *   `Inventory.cs`
    *   `PlayerCombat.cs`
    *   `PlayerStats.cs`
5.  Create an empty game object as a child of the player and name it "AttackPoint". Position it in front of the player. This will be the point from which the player attacks.
6.  On the `PlayerCombat` component in the Inspector, drag the "AttackPoint" game object to the `attackPoint` field.
7.  Set the `attackRange` and `attackDamage` to your desired values.
8.  Select the "Enemy" layer in the `enemyLayers` layer mask.

## 3. Camera Setup

1.  Select your main camera.
2.  Attach the `CameraController.cs` script to the main camera.
3.  Drag the player game object to the `Target` field in the Inspector.
4.  Adjust the `offset` to position the camera correctly relative to the player.
5.  Adjust the `smoothing` value to control how smoothly the camera follows the player.

## 4. Platform Setup

1.  Create a platform sprite.
2.  Add a `BoxCollider2D` component to the platform sprite.
3.  Tag the platform sprite as "Ground".

## 5. Enemy Setup

1.  Create a 2D sprite for your enemy.
2.  Add a `Rigidbody2D` component to the enemy sprite.
3.  Add a `BoxCollider2D` component to the enemy sprite.
4.  Attach the `EnemyAI.cs` script to the enemy sprite.
5.  Drag the player game object to the `Target` field in the Inspector.
6.  Set the `speed`, `maxHealth`, and `xpValue` to your desired values.
7.  Assign the enemy to the "Enemy" layer.
8.  Tag the enemy game object as "Enemy".
9.  Create a prefab for the enemy and assign it to the `itemDropPrefab` field in the `EnemyAI` component if you want the enemy to drop an item.

## 6. Item Setup

1.  Create a 2D sprite for your item.
2.  Add a `BoxCollider2D` component to the item sprite and set it to be a trigger.
3.  Attach the `Item.cs` script to the item sprite.
4.  Set the `itemName` in the Inspector.
5.  Tag the item game object as "Item".
6.  Create a prefab for the item. You can then assign this prefab to the `itemDropPrefab` field on your enemy prefabs.

## 7. Game Manager Setup

1.  Create an empty game object in your scene and name it "GameManager".
2.  Attach the `GameManager.cs` script to it. This script is a placeholder for now, but you can add your game logic to it.
