// CivOne tests
//
// The buildings that the Options menu could once forbid (Circuses, Barricades, Aqueducts) are
// part of every game: 1991 had them, and a saved game that says otherwise gets them back.

using System.IO;
using System.Linq;
using CivOne.Buildings;

namespace CivOne.Tests
{
	public class BuildingOptionGateTests
	{
		[Fact]
		public void NoSavedGameForbidsABuilding()
		{
			Sim.NewGame(width: 80, height: 50);
			string path = Path.Combine(Settings.Instance.SavesDirectory, "forbidding.cos");
			try
			{
				Game.Instance.SaveCos(path);
				string save = File.ReadAllText(path);
				string line = save.Split('\n').First(l => l.TrimStart().StartsWith("civilopediaText:", System.StringComparison.OrdinalIgnoreCase)).TrimEnd('\r');
				string indent = line.Substring(0, line.Length - line.TrimStart().Length);
				bool camel = char.IsLower(line.TrimStart()[0]);
				string Off(string name) => $"\n{indent}{(camel ? char.ToLower(name[0]) : name[0])}{name.Substring(1)}: false";
				File.WriteAllText(path, save.Replace(line, line + Off("Circuses") + Off("Barricades") + Off("Aqueducts")));
				Sim.ResetState();
				Assert.True(Game.LoadCos(path));
				Player me = Game.Instance.HumanPlayer;
				foreach (var a in Common.Advances) me.AddAdvance(a, false);
				Sim.ClearTasks();
				foreach (IBuilding b in new IBuilding[] { new Colosseum(), new CityWalls(), new SamBattery(), new SdiDefense(), new Aqueduct(), new SewerSystem() })
					Assert.True(me.ProductionAvailable(b), b.GetType().Name);
			}
			finally { File.Delete(path); }
		}

		// The panel sizes itself from the number of entries, and the screen is 200px tall.
		// Another row is safe only while the arithmetic still fits — and the font
		// height is loaded data, so this cannot be reasoned about from the source alone.
		[Fact]
		public void TheOptionsPanelStillFitsOnTheScreen()
		{
			Sim.EnsureRuntime();
			int fh = Graphics.Resources.Instance.GetFontHeight(0);

			string src = System.IO.File.ReadAllText(System.IO.Path.Combine(
				Sim.RepoRoot(), "src", "Screens", "GameOptions.cs"));
			// One toggle lambda per row, which is the only part of an entry that is spelled
			// identically whether it reads Game or Settings.
			int entries = src.Split(new[] { "() => {" }, System.StringSplitOptions.None).Length - 1;
			Assert.True(entries >= 12, $"expected at least 12 options, counted {entries}");

			int panelH = (fh + 8) + ((entries + 1) / 2 * (fh + 2) + 4) + (fh + 6);
			Assert.True(panelH <= 200,
				$"the options panel is {panelH}px tall on a 200px screen with {entries} entries");
		}
	}
}
