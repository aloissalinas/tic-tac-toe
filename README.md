# Tic-Tac-Toe

A Windows desktop Tic-Tac-Toe game with a best-of-five match format, player profiles and a computer opponent. Built with C# and WPF.

## How to play
1. Click **Start Match**, enter your name and choose a player icon.
2. Pick a game mode: **Player vs Player** or **Player vs Computer**.
3. Take turns placing your mark on the 3×3 board. Three in a row wins the round.
4. A match is five rounds. The player with the most round wins is the overall champion.

## Features
- Player vs Player and Player vs Computer modes
- Name and icon selection for each player, with input validation
- Round and score tracking across a five-round match, with a final scoreboard
- Animated winning line and round-end notifications
- Background music with fade transitions and sound effects
- How-to-play guide and developer profile screens

## Built with
- C# / .NET 10
- WPF (Windows Presentation Foundation), async/await for animations and audio fades

## Run it
**Requirements:** Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download), and Visual Studio with the *.NET desktop development* workload (optional).

- **Visual Studio:** open `TICTACTOE.slnx` and press **F5**.
- **Command line:**
  ```bash
  dotnet run --project TICTACTOE
  ```

## Project structure
```
TICTACTOE/
├─ MainWindow.xaml       Menu, setup, board and scoreboard screens
├─ MainWindow.xaml.cs    Game logic, computer moves, animations and audio
├─ App.xaml              App entry point
├─ Assets/               Player icons
└─ Audio/                Music and sound effects
```

## Credits
Player icons and theme are fan-made, inspired by Pixar's *Inside Out*. This project is not affiliated with or endorsed by Disney or Pixar.

## Author
Alois Salinas – BS Computer Engineering, Cebu Technological University
