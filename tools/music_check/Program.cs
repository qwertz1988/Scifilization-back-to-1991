// Plays two seconds of each tune, one after the other, through the game's own window code and SDL.
// music_check <folder of the built game> <folder of the 1991 game> <tunes, 3-44> ...
// SDL_AUDIODRIVER=disk SDL_DISKAUDIOFILE=<file> writes the sound to a file instead.
using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Threading;

string game = Path.GetFullPath(args[0]);
const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
AssemblyLoadContext.Default.Resolving += (context, name) =>
	File.Exists(Path.Combine(game, name.Name + ".dll")) ? context.LoadFromAssemblyPath(Path.Combine(game, name.Name + ".dll")) : null;
Assembly core = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(game, "CivOne.dll"));
Assembly sdl = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(game, "CivOne.SDL.dll"));
NativeLibrary.SetDllImportResolver(sdl, (name, _, _) => name.Contains("SDL2") ? NativeLibrary.Load(Path.Combine(game, "SDL2.dll")) : IntPtr.Zero);

byte[] driver = File.ReadAllBytes(Path.Combine(args[1], "ASOUND.CVL"));
ConstructorInfo tune = core.GetType("CivOne.Original.OriginalMusic")!.GetConstructors(Any)[0];

Type window = sdl.GetType("CivOne.GameWindow")!;
object instance = RuntimeHelpers.GetUninitializedObject(window);
MethodInfo play = window.GetMethod("PlayMusic", Any)!;
FieldInfo open = window.BaseType!.GetField("_audioOpen", Any)!;
string State() => open.GetValue(instance) is true ? "open" : "closed";
foreach (string number in args[2..])
{
	var clock = System.Diagnostics.Stopwatch.StartNew();
	object music = tune.Invoke(new object[] { driver, int.Parse(number) });
	play.Invoke(instance, new[] { music });
	long start = clock.ElapsedMilliseconds, longest = 0;
	while (clock.ElapsedMilliseconds < 2000)
	{
		Thread.Sleep(16);
		long before = clock.ElapsedMilliseconds;
		play.Invoke(instance, new[] { music });
		longest = Math.Max(longest, clock.ElapsedMilliseconds - before);
	}
	Console.WriteLine($"tune {number}: started in {start} ms, longest update {longest} ms, sound {State()}");
}
play.Invoke(instance, new object[] { null });
window.GetMethod("StopAudio", Any)!.Invoke(instance, null);
Console.WriteLine($"stopped, sound {State()}");
