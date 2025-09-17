# Lift Systeem Installatie

Om het liftsysteem te installeren, volg deze stappen:

## 1. Lift GameObject Setup

1. Maak een leeg GameObject genaamd "Elevator" in je scene
2. Voeg een BoxCollider2D component toe (ingesteld als Trigger)
3. Voeg het "ElevatorSystem" script toe

## 2. Posities van Verdiepingen

1. Maak 10 lege GameObjects voor elke verdieping (Floor1, Floor2, etc.)
2. Plaats ze op de juiste posities in je scene
3. Sleep ze in het "Floor Positions" array in de ElevatorSystem component (in volgorde)

## 3. UI Setup

1. Maak een Canvas voor de UI
2. Voeg het "ElevatorUI" script toe aan het Canvas
3. Maak deze elementen onder het Canvas:
   - Text (TMP) element voor "Floor: X" display
   - "Up" knop
   - "Down" knop
4. Sleep het Canvas naar het "Elevator UI" veld in de ElevatorSystem
5. Sleep de knoppen en tekst naar de juiste velden in ElevatorSystem

## 4. Player Tag

Zorg ervoor dat je spelerspersonage de "Player" tag heeft.

## 5. TextMeshPro

Dit systeem gebruikt TextMeshPro. Als je deze nog niet hebt geïnstalleerd:
1. Ga naar Window > Package Manager
2. Zoek naar "TextMeshPro"
3. Installeer het pakket

## Hoe het Werkt

- Druk op F bij de lift om de UI te openen
- Gebruik de knoppen om naar boven of beneden te gaan
- Op één verdieping is een "anomalie"
- Als je de anomalie vindt, ga je een verdieping omlaag
- Als je een andere verdieping dan 10 bezoekt zonder anomalie, word je teruggestuurd naar verdieping 10 