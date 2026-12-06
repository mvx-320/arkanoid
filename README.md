# Arkanoid
#ArcadeGame #Bricks
Study Project in **Introduction to Game Programming**
In multiple Exercises we are programming Arkanoid.
## Power Ups
To the 3 PowerUp we implemented during the lesson (ExpandPaddle, ThroughBall & ExtraLive), I added 3 additional PowerUp during Exercise 10 (and drew all drop down Icon myself with LibreSprite).
- **SpeedBall**: Increases the Velocity of the ball and colors it red.
- **SteerBall**: A feature I invented where the paddle controls (`A` & `D`) steer the ball as well. This adds chaos and fun to game play. Also the PowerUp colors the ball blue (if SpeedBall is already active the ball is violet).
- **Laser**: Another feature I invented out of the proposed weapon PowerUp. This laser destroyes als blocks immediately but it is only on for 200ms (I drew is also with LibreSprite).

## Input
### Actions & Default Bindings
| Action | Keys | Discription |
| --- | --- | --- |
| `MoveLeft` | $\leftarrow$ / `A` / GamePad left stick to the left | Move paddle to the left |
| `MoveRight` | $\rightarrow$ / `D` / GamePad left stick to the right | Move paddle to the right |
| `LaunchBall` | `Space` / GamePad south button | Begins game by launching the ball | 
| `MouseLeft` | Left Mouse button | Toggles between **Button Conrtol** and **Mouse Control**. |
## AI Usage
- I used the Autocompletion AI feature, but mostly for the Syntax of formulars
- Brainstorming while making it run 

# TODO
- [ ] Don't clamp paddle by viewport
- [ ] Let the ball bounce different of were it hits the paddle