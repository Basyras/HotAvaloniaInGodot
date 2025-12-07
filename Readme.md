# Run via Godot
1) set `HotAvaloniaTest.csproj` as startup project 
2) edit `Godot.exe` launchprofile (inside VS or on disk `Properties/launchSettings.json` so that the executable path point to your godot.exe
3) use correct launch profile `Godot.exe`
4) Run via VS <3. 
 
The "Entry point" when running via godot is `RootNode.cs/_Ready()` (not `Program.cs`)


### Run avalonia standalone
`Program.cs` is not used by godot at all (but can be used to run Avalonia the standard way)

If you want to run Avalonia as normal app (via `Program.cs`):
1) Change launch profile to `HotAvaloniaTest`.
2) And run as normal. 



