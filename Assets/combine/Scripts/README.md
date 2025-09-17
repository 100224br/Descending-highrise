# Eenvoudige PlayerMovement Setup

Om het PlayerMovement script in te stellen op je speler:

1. Sleep het PlayerMovement.cs script op je spelerspersonage in de Scene.

2. In de Inspector van het PlayerMovement component:
   - Pas de Move Speed aan naar wens (standaard 5)

3. Zorg dat je speler een Rigidbody2D component heeft met:
   - Body Type: Dynamic
   - Constraints: Freeze Rotation Z (aangevinkt)

4. Zorg dat je speler een Collider2D component heeft (Box Collider 2D of Capsule Collider 2D).

5. Besturing:
   - A: Naar links bewegen
   - D: Naar rechts bewegen 