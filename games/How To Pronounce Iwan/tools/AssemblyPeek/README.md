# AssemblyPeek

Small console tool that lists the types, fields, and methods of a .NET assembly. It reads only the metadata, so it works with Unity assemblies like `Assembly-CSharp.dll` without loading the game or its dependencies.

I use it to find classes like `Gun`, `Health`, and `WeaponManager` quickly before opening them in ILSpy.

## Usage

```bash
dotnet run -- "<game folder>/<Game>_Data/Managed/Assembly-CSharp.dll" Gun
```

The second argument is optional and filters types by name.

```
Gun
  field   Accuracy
  field   RateOfSpeed
  ...
  method  Reload()
  method  Update()
```
