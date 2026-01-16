\# Complex Systems – Autonomous Delivery Simulation



\## Overview

This project was developed for the \*\*Complex Systems module\*\*. It demonstrates the progression from a single autonomous agent to a fully adaptive \*\*multi-agent delivery system\*\* using different path-planning and coordination strategies.



The simulation is built in \*\*Unity\*\* and consists of \*\*three main tasks\*\*, each increasing in complexity.



---



\## Task 1 – Single Agent Navigation

\- A single autonomous delivery agent operates in a 3D environment.

\- The environment is represented as a waypoint graph.

\- The agent uses \*\*A\\\*\*\* pathfinding to find the shortest and most efficient path between the start and goal nodes.

\- This task focuses on optimal path planning and basic autonomous behavior.



---



\## Task 2 – Multi-Agent Coordination

\- The system is extended to include \*\*multiple delivery agents\*\* operating simultaneously.

\- All agents share the same environment and waypoint network.

\- A \*\*raycasting-based collision avoidance system\*\* is implemented to prevent collisions.

\- When agents approach the same path segment, the slower agent temporarily waits before continuing.

\- Performance metrics such as agent state, speed, distance traveled, and deliveries completed are monitored.



---



\## Task 3 – Hybrid and Adaptive Path Planning

\- A \*\*hybrid path-planning approach\*\* is introduced.

\- \*\*Ant Colony Optimization (ACO)\*\* is used during the delivery phase, allowing agents to explore routes and improve path selection using pheromones, alpha (α), beta (β), and Q values.

\- After completing a delivery, agents switch to \*\*A\\\*\*\* pathfinding to return to the starting point using the shortest path.

\- Agent speed increases by \*\*10% after each successful delivery\*\*, demonstrating learning through experience.

\- The system exhibits \*\*emergent behavior, adaptation, and decentralized decision-making\*\*, which are key characteristics of a complex adaptive system.



---



\## Technologies Used

\- \*\*Unity (3D)\*\*

\- \*\*C#\*\*

\- Waypoint Graph Navigation

\- A\* Pathfinding

\- Ant Colony Optimization (ACO)

\- Raycasting for Collision Avoidance



---



\## How to Run the Project

1\. Clone the repository:

&nbsp;  ```bash

&nbsp;  git clone https://github.com/dhadkan99/Complex-System.git



