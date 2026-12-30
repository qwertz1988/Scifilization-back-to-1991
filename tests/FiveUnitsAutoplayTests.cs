// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The computer players with the five units of Dec 2026 in whole turns at war. Left out of the
// usual run by its name (CLAUDE.md). CIVONE_FIVE_SEED picks the world, CIVONE_FIVE_LOG a report.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	public class FiveUnitsAutoplayTests
	{
		[Theory]
		[InlineData("feudal")]
		[InlineData("gunpowder")]
		[InlineData("modern")]
		public void TheComputerPlayersBuildAndUseThem(string age)
		{
			bool modern = age == "modern";
			short seed = short.TryParse(Environment.GetEnvironmentVariable("CIVONE_FIVE_SEED"), out short s) ? s : (short)4242;
			Sim.NewGame(width: 80, height: 50, seed: seed, difficulty: 2);
			Settings.Instance.Autopilot = true;
			Game g = Game.Instance;
			Sim.RunTurns(60);
			UnitType[] watched = { UnitType.Pikemen, UnitType.Dragoons, UnitType.MachineGunners, UnitType.MobileSam, UnitType.AttackHelicopter, UnitType.Bomber, UnitType.Armor };
			Player[] ps = g.Players.Where(p => p is not null && g.PlayerNumber(p) != 0 && p.Cities.Length > 0).ToArray();
			foreach (Player p in ps)
			{
				foreach (IAdvance a in Common.Advances)
					if (modern ? a is not FusionPower : a is Feudalism or Monarchy or Masonry or BronzeWorking or HorsebackRiding or IronWorking || (a is Gunpowder && age == "gunpowder")) p.AddAdvance(a, false);
				foreach (City c in p.Cities)
				{
					c.Size = Math.Max(c.Size, (byte)(modern ? 10 : 6));
					if (modern) foreach (IBuilding b in new IBuilding[] { new Factory(), new PowerPlant(), new Aqueduct(), new Temple(), new MarketPlace() }) c.AddBuilding(b);
				}
				// Something in the air from the start, so that the short war has aircraft in it.
				if (modern)
					foreach (UnitType t in new[] { UnitType.AttackHelicopter, UnitType.AttackHelicopter, UnitType.Bomber, UnitType.MobileSam })
						g.CreateUnit(t, p.Cities[0].X, p.Cities[0].Y, g.PlayerNumber(p));
				foreach (Player q in ps) if (q != p) p.DeclareWar(q);
			}
			var seen = new Dictionary<IUnit, (int First, int Last, int Moves, int X, int Y)>();
			int landed = 0, attacks = 0, atSea = 0;
			int end = (int)g.GameTurn + 40, reached = Sim.RunTurns(40, t =>
			{
				foreach (IUnit u in g.GetUnits().Where(u => watched.Contains(u.Type)))
				{
					seen[u] = seen.TryGetValue(u, out var o) ? (o.First, t, o.Moves + (u.X != o.X || u.Y != o.Y ? 1 : 0), u.X, u.Y) : (t, t, 0, u.X, u.Y);
					if (u is not AttackHelicopter h) continue;
					attacks += h.AttacksMade;
					if (h.Tile.City is null && !h.Tile.IsOcean) landed++;
					if (h.Tile.IsOcean && !h.Tile.Units.Any(c => c is Carrier) && h.MovesLeft == 0) atSea++;
				}
			});
			string report = $"seed {seed} {age} turn {reached}/{end}: " + string.Join(", ", watched.Select(w =>
				$"{w} {seen.Count(k => k.Key.Type == w)} seen {seen.Count(k => k.Key.Type == w && k.Value.Last < reached)} lost {seen.Where(k => k.Key.Type == w).Sum(k => k.Value.Moves)} moved"))
				+ $"; helicopters: {attacks} attacks won, {landed} turns landed in the open, {atSea} at sea";
			if (Environment.GetEnvironmentVariable("CIVONE_FIVE_LOG") is { Length: > 0 } log) File.AppendAllText(log, report + "\n");
			Assert.Equal(end, reached);
			Assert.True(modern ? attacks > 0 && seen.Keys.Any(u => u is MachineGunners)
				: age == "feudal" ? seen.Keys.Any(u => u is Pikemen) : seen.Keys.Any(u => u is Dragoons), report);
		}
	}
}
