# What did I learn

Through this project, I discovered how challenging yet rewarding it can be to combine game development with cybersecurity. It was my first real opportunity to explore game creation after wanting to do so for a long time, and it allowed me to experience security not as an abstract concept, but as something that directly shapes gameplay, architecture, and user experience.

Designing a game that was intentionally hackable gave me a completely new perspective on how software systems are both built and attacked. I had to think like a developer, aiming to protect the integrity of the game world, and simultaneously like an attacker, searching for ways to exploit it. This dual perspective made me appreciate how fragile trust boundaries can be in interactive applications. I learned how client-side manipulation interacts with server-side validation, and how even a small oversight, such as trusting a position update or damage value, can compromise the entire system.

Implementing the custom UDP-based server deepened this understanding. Every design decision, from packet structure to synchronization logic, had security implications. I learned how to create and maintain a binary packet protocol that could reject malformed or malicious inputs, and why idempotent, server-authoritative updates are critical to prevent desynchronization. I also realized that reliability mechanisms such as acknowledgements or sequence numbers are not only about stability, but also about defensive design, ensuring that state changes cannot be forged, repeated, or reordered to gain an advantage.

The project also highlighted how security extends beyond code. Building cross-platform support introduced subtle risks: differences between Windows and Linux builds, IL2CPP behavior, or obfuscation could unintentionally expose or hide attack surfaces. I learned that even protective measures such as code obfuscation are not silver bullets; they slow attackers down but cannot replace well-structured validation and threat modeling.

Most importantly, I realized that developing secure systems, especially in games, is far more complex than it first appears. True security cannot be added later, it must be designed into the system from the very beginning. This project gave me a deep appreciation for the delicate balance between openness, playability, and protection.   



# What were difficulties during the project

## Security in a new domain

One of the first challenges was simply entering a completely new domain: game development. Unity’s component-based design, physics, and rendering systems were all new to me. But from a security perspective, they also introduced many implicit trust boundaries that normal software engineering rarely exposes. It quickly became clear that gameplay logic, network communication, and visual effects all shared a common risk: code running on the client can never be trusted. Realizing that even something as simple as a movement script or health counter could become an attack surface changed how I approached every part of the codebase.

## Designing a secure communication protocol

Creating my own UDP-based protocol between the Unity client and the .NET server sounded simple at first, but it turned into a deep security problem. I had to decide how packets were structured, serialized, and versioned, while also preventing malformed or malicious inputs from crashing or corrupting the server state. Handling packet loss, duplication, and reordering added another layer of difficulty, especially since attackers could deliberately exploit these weaknesses. Building idempotent message handling and robust input validation became essential to avoid desynchronization or logic bypasses.

## Balancing hackability and integrity

A unique aspect of this project was that the game was meant to be hackable. However, creating intentional vulnerabilities while keeping the rest of the system reliable was a constant balancing act. If the client had too much control, players could trivially manipulate state; if the server enforced too much, the challenge became impossible. Finding this middle ground required a clear definition of which parts were intentionally insecure (for learning purposes) and which parts needed to be realistically hardened. This experience demonstrated how easily trust can leak between components and how fine-grained permission boundaries need to be when designing secure systems. I occasionally, during development found exploits myself that needed to be fixed.

## Implementing server authority and validation

The transition from a client-driven prototype to a server-authoritative model exposed many subtle security issues. Initially, players could send arbitrary position or action packets, meaning a modified client could teleport or perform impossible moves. To fix this, I had to implement server-side checks for every action: verifying position deltas, enforcing map boundaries, and clamping invalid values. I also introduced heartbeats and session validation to prevent spoofing. These mechanisms required significant redesign but were essential to ensure that no unauthorized state changes could occur.

## Detecting and mitigating cheats

Working on cheat detection turned out to be one of the most eye-opening aspects from a security standpoint. Speed hacks, packet flooding, and memory manipulation attacks revealed how fragile an unvalidated system can be. This project taught me another central lesson of security engineering: prevention is about defining and enforcing invariants rather than trying to block every possible exploit.


## Tooling and platform security inconsistencies
Cross-platform development also introduced subtle security implications. The IL2CPP build pipeline behaved differently on Linux and Windows, and even small path or serialization differences could lead to inconsistencies that attackers might exploit. Moreover, integrating the ConfuserEx obfuscator raised questions about the actual effectiveness of code obfuscation in real-world protection, highlighting that security through obscurity is never enough but still has educational value when teaching reverse engineering.


## Scope and realistic security goals

Lastly, scoping the security aspect was unexpectedly difficult. I wanted to demonstrate multiple forms of exploitation: from Cheat Engine memory hacks to packet tampering and logic bugs, but also to build a reliable server that resisted them. Balancing these opposing goals within limited time taught me yet again, an already known lesson: perfect security is unattainable, and a good security design is one that defines clear assumptions, limits the trust surface, and fails safely when attacked.


# Future work

Even after completing the project, many security-related aspects remain open and are worth expanding in the future. One major area for improvement lies in server-side validation. A more robust and fully server-authoritative model for movement, hit detection, and state changes would further reduce opportunities for manipulation. The goal would be for the server to define the absolute “truth” about the game world, treating all incoming client data merely as suggestions to be verified and constrained.

Another key direction would be the creation of additional hackable challenges to illustrate different types of vulnerabilities in a controlled environment, for instance, race conditions or integer overflows. These new challenges would deepen the project’s educational value by showing how diverse attack vectors can emerge and how they can be mitigated, while in the same time, deepen my knowledge in those security aspects.

In the longer term, I would also like to integrate multiplayer functionality and a lightweight persistence layer through an account or session system. Beyond improving gameplay, such features would introduce new security questions, including authentication, authorization, and session hijacking prevention. These topics would provide a valuable next step in exploring security within real-time, stateful systems while adding a big layer of complexity and possible knowledge gain.

Although the project’s focus was clearly on security, it remains difficult to let go of the polishing and creative details of the game itself. There is always the temptation to harden just one more system, refine one more feature, or tighten one more validation rule. Yet one of the most valuable lessons in this process was learning when to stop, to recognize that no system can ever be perfectly secure, and that sometimes, closing the project is itself part of the discipline of security and software engineering.