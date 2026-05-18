# Pathfinding & Field of View AI Demo

A Unity demo showcasing AI systems for enemy detection and navigation.
Control the player with WASD and try to reach the End without being spotted.

## How It Works
The player walks through corridors from Start to End.
Enemies patrol predefined nodes and react when the player 
enters their field of view.

## AI Systems Implemented
- **Pathfinding** — node-based navigation for enemy patrol routes
- **Field of View (FOV)** — enemy vision cone detection
- **Alert System** — enemies notify each other when player is spotted
- **Search Behavior** — enemies search the last known position 
before returning to patrol

## Enemy Behavior States
- **Patrol** — moves between predefined nodes
- **Chase** — pursues player when detected in FOV
- **Search** — wanders around last known position for a few seconds
- **Return** — goes back to patrol route if player is not found

## Player
- Move with WASD through corridors from Start to End
- Must avoid enemy field of view

## Built With
- Unity 6
- C#

## Status
Completed — academic project (no win/lose condition)
