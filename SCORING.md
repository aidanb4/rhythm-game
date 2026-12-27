# Hit window
+- 165ms
based closely off to Friday Night Funkin's window

# Grades and points
Grade               How far off                        Points
Sick                0 to 45ms                          +350
Good                over 45ms to 90ms                  +200
Bad                 over 90ms to 135ms                 +100
Poor                over 135ms to 165ms                 -50
Miss                over 165ms or no press             -100

a press exactly on the boundary receives the better grade
total score can be negative

# Combos
Full combo: every hit counts (Poor thru sick), only a Miss breaks it
Combo does not provide a score multiplier
Displays "Full Combo" message at end of the song

# Key Presses
"Ghost Tapping" : a press with no note in range does nothing
if two notes can take one press, the earlier note receives it

# Accuracy
accuracy percentage : points earned / (# of notes * 350) * 100
accuracy percentage will never be below 0%
display accuracy percentage up to two decimal places (ex. 89.96%)