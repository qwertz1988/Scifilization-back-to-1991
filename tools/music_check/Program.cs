// Plays five seconds of a nation's tune through the game's own window code and SDL.
// music_check <folder of the built game> <folder of the 1991 game> <tune, 5-18>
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
object music = core.GetType("CivOne.Original.OriginalMusic")!.GetConstructors(Any)[0].Invoke(new object[] { driver, int.Parse(args[2]) });

Type window = sdl.GetType("CivOne.GameWindow")!;
object instance = RuntimeHelpers.GetUninitializedObject(window);
MethodInfo play = window.GetMethod("PlayMusic", Any)!;
int updates = 0;
for (DateTime end = DateTime.Now.AddSeconds(5); DateTime.Now < end; updates++) { play.Invoke(instance, new[] { music }); Thread.Sleep(16); }
FieldInfo open = window.BaseType!.GetField("_audioOpen", Any)!;
Console.WriteLine($"{updates} updates, sound {(open.GetValue(instance) is true ? "open" : "NOT open")}");
play.Invoke(instance, new object[] { null });
Console.WriteLine($"stopped, sound {(open.GetValue(instance) is true ? "STILL open" : "closed")}");
