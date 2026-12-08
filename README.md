# Scary Heights! – VR Experience

A virtual reality experience developed as a solo final project for the **VR Systems and Humans** course at the University of Oulu, 2026.

## Overview

Scary Heights! is an immersive VR experience designed to encourage players to confront their fear of heights in a virtual environment. Players explore floating islands, cross narrow wooden bridges, interact with magical objects and retrieve a gemstone to complete the experience.

## Features

- Meta Quest 2 PCVR and Google Cardboard support
- Continuous locomotion and PCVR teleportation
- Controller-free, gaze-based Android locomotion
- Angle-restricted movement with surface detection
- Physics-based magical force-push interaction
- XR object grabbing and gaze-based collection
- Automatic respawning after falling
- Environmental audio and atmospheric effects
- Audiovisual completion feedback

## VR interaction design

The Cardboard implementation addresses the limitations of controller-free VR by restricting movement to intentional downward gaze at walkable surfaces. Players can observe the heights directly below them without automatically moving forward.

The project demonstrates the Dangerous and Impossible principles of RIDE through high-altitude exploration and a fictional floating-island environment.

## Performance optimization

- Simplified physics colliders
- Automated removal of unnecessary vegetation shadows
- Reduction of redundant environmental objects
- PC and mobile URP configuration
- Shadow and post-processing optimization
- GPU instancing and SRP Batcher configuration

The PCVR experience achieved approximately 72 FPS during testing on a Meta Quest 2 connected to a desktop equipped with an RTX 3080 and Intel i7-12700.

## Technologies

- Unity
- C#
- Universal Render Pipeline
- XR Interaction Toolkit
- OpenXR
- Google Cardboard XR SDK
- Git

## Repository contents

This repository showcases selected original scripts and documentation from the completed project.

Third-party assets and course-provided dependencies are intentionally excluded due to redistribution considerations. This repository is a technical portfolio showcase rather than a complete, independently buildable Unity project.

See ASSET_CREDIT.md for third-party asset information.

## Developer

Heikki Tolonen  
Computer Science – University of Oulu