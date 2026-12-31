// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The talks: the order of 1991 when a rival's emissary was received (knowledge, a demand, peace
// or war), and what the player may propose. Rules: the 1991 manual and the notes on its code at
// https://forums.civfanatics.com/threads/some-notes-about-diplomacy.678722/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Tasks;
using CivOne.Units;
using CivOne.UserInterface;
using Gov = CivOne.Governments;

namespace CivOne.Screens
{
	internal partial class King
	{
		private AggressionLevel Temper => _enemy.Civilization.Leader.Aggression;
		private AI Mind => AI.Instance(_enemy);
		private int Ours => Mind.MilitaryScore(Human);
		private int Theirs => Mind.MilitaryScore(_enemy);
		private bool FarStronger => Theirs > 0 && Theirs * 2 >= Ours * 3;
		private bool FarWeaker => Ours > 0 && Ours * 2 >= Theirs * 3;

		private static int Nukes(Player p) => Game.GetUnits().Count(u => u.Owner == Game.PlayerNumber(p) && u is Nuclear);

		// The leader of the world is everybody's enemy: late, large, first, and without the bomb.
		private bool Dominant => Game.GameTurn > 200 && Human.Cities.Length > 4 && _enemy.Cities.Length > 1 && Nukes(Human) == 0
			&& Game.Players.All(p => p is null || p == Human || p.IsDestroyed() || p.Score < Human.Score);

		private bool WantsWar => !Game.OutsidersAbroad
			&& !_enemy.HasAttitudeBonus(Human) && !_enemy.HasDefensePact(Human) && !_enemy.HasPeaceTreaty(Human)
			&& (Dominant || (Ours <= Theirs && (Temper == AggressionLevel.Aggressive || _enemy.HasGrudge(Human)
				|| (Human.IsAtWar(_enemy) && !Human.WithoutTreaty(_enemy) && Temper != AggressionLevel.Friendly))));

		// ── the emissary's talk ──────────────────────────────────────────────

		private void OpenTalk()
		{
			IAdvance[] theyHave = _enemy.Advances.Where(a => !Human.HasAdvance(a)).ToArray();
			IAdvance[] weHave = Human.Advances.Where(a => !_enemy.HasAdvance(a)).ToArray();
			if (WantsWar || theyHave.Length == 0 || weHave.Length == 0)
			{
				MakeDemand();
				return;
			}

			SetResponse(FaceState.Neutral, "There is much we know, and", "you do not. Shall we trade?");
			Choose(("Yes, let us exchange knowledge", () =>
			{
				IAdvance wanted = weHave.OrderByDescending(a => Mind.AdvanceDemandValue(a)).ThenBy(a => a.Name).First();
				SetResponse(FaceState.Neutral, $"We take {wanted.Name}.", "What do you wish to learn?");
				Choose(theyHave.OrderBy(a => a.Name).Take(MenuRowsAvailable()).Select(a => (a.Name, (Action)(() =>
				{
					_enemy.AddAdvance(wanted, false);
					GameTask.Enqueue(new GetAdvance(Human, a, "Traded"));
					MakeDemand();
				}))).ToArray());
			}), ("No, we have no need of it", MakeDemand));
		}

		// Tribute grows with the difficulty; a grudge doubles it, and the bomb on both sides
		// halves it and weighs their missiles against ours.
		private int Tribute()
		{
			int gold = (Game.Difficulty + 1) * 50;
			if (_enemy.HasGrudge(Human)) gold *= 2;
			int ours = Nukes(Human), theirs = Nukes(_enemy);
			if (ours > 0 && theirs > 0) gold = gold * theirs / (2 * ours);
			return Math.Max(25, gold);
		}

		private void MakeDemand()
		{
			bool demands = WantsWar || (FarStronger && Temper != AggressionLevel.Friendly
				&& !_enemy.HasAttitudeBonus(Human) && !_enemy.HasPeaceTreaty(Human));
			int gold = Tribute();
			IAdvance? secret = Human.Advances.Where(a => !_enemy.HasAdvance(a))
				.OrderByDescending(a => Mind.AdvanceDemandValue(a)).ThenBy(a => a.Name).FirstOrDefault();
			if (demands && Human.Gold >= gold)
			{
				SetResponse(FaceState.Angry, "You are not worthy of peace.", $"Pay {gold}{IconGlyphs.Gold}, and we spare you.");
				Choose(($"Pay {gold}{IconGlyphs.Gold}", () => { Pay(Human, _enemy, gold); Sign(); }), ("Your threats are empty", Refused));
			}
			else if (demands && secret is not null)
			{
				SetResponse(FaceState.Angry, "You amuse us. We spare you", $"for {secret.Name}.");
				Choose(($"Give {secret.Name}", () => { _enemy.AddAdvance(secret, false); Sign(); }), ("Your threats are empty", Refused));
			}
			else OfferPeace();
		}

		private static void Pay(Player from, Player to, int gold)
		{
			from.Gold -= gold;
			to.Gold += gold;
		}

		// Whoever wants war gets it; the others were bluffing.
		private void Refused()
		{
			if (WantsWar)
			{
				War("Then prepare for war!");
				return;
			}
			SetResponse(FaceState.Neutral, "Bold words. We shall let", "you live, for now.");
			OfferPeace(keepWords: true);
		}

		private void War(string words)
		{
			SetResponse(FaceState.Angry, words, "You will pay for your pride.");
			_enemy.DeclareWar(Human);
		}

		private void OfferPeace(bool keepWords = false)
		{
			bool atWar = Human.IsAtWar(_enemy);
			if (atWar && WantsWar)
			{
				SetResponse(FaceState.Angry, "We have nothing to offer.", "The war goes on.");
				return;
			}
			if (!atWar && Human.HasPeaceTreaty(_enemy))
			{
				SetResponse(FaceState.Neutral, "Our treaty stands.", "What do you wish of us?");
				ShowMenu(BuildMenu(false));
				return;
			}

			int gift = atWar && FarWeaker && !Human.WithoutTreaty(_enemy) ? Math.Min(_enemy.Gold, Tribute()) : 0;
			if (gift < 25) gift = 0;
			if (gift > 0) SetResponse(FaceState.Neutral, "Let there be peace. We give", $"you {gift}{IconGlyphs.Gold} to end this war.");
			else if (!keepWords) SetResponse(FaceState.Smiling, "Let our peoples live in peace.", "The treaty lies before you.");

			var choices = new List<(string, Action)>
			{
				($"Sign: {Emissary.PauseAfterTreaty} turns of peace", () => { Pay(_enemy, Human, gift); Sign(); })
			};
			// The Senate accepts any peace, in a Republic too, as in 1991.
			if (Human.Government is not (Gov.Democracy or Gov.Republic))
			{
				if (atWar) choices.Add(("Reject: the war goes on", () => SetResponse(FaceState.Angry, "So be it. Blood will flow.")));
				else if (Temper == AggressionLevel.Friendly) choices.Add(("Reject", () => SetResponse(FaceState.Neutral, "A pity. We shall ask again.")));
				else choices.Add(("Reject: this means WAR", () => War("You spurn our hand?")));
			}
			Choose(choices.ToArray());
		}

		private void Treaty(int turns)
		{
			if (Human.IsAtWar(_enemy)) Human.MakePeace(_enemy);
			Human.SetPeaceTreaty(_enemy, Math.Max(turns, Human.PeaceTreatyTurns(_enemy)));
			_enemy.SetPeaceTreaty(Human, Math.Max(turns, _enemy.PeaceTreatyTurns(Human)));
		}

		private void Sign()
		{
			Treaty(Emissary.PauseAfterTreaty);
			Human.SetTalkPause(_enemy, Emissary.PauseAfterTreaty);
			SetResponse(FaceState.Smiling, "It is signed. May this peace", "last. What else do you wish?");
			ShowMenu(BuildMenu(false));
		}

		// ── what the player may propose ──────────────────────────────────────

		// Whoever turned a request down hears no other for a while, or asking often enough would
		// get anything (the user, Dec 2026). Their own emissaries still come.
		internal const int RefusalPause = 8;

		private void TurnedDown() => Human.SetRefused((byte)Game.PlayerNumber(_enemy), RefusalPause);

		private void StillRefusing()
		{
			int turns = Human.RefusedTurns(_enemy);
			SetResponse(FaceState.Neutral, "You have had our answer.", turns == 1 ? "Come back next turn." : $"Come back in {turns} turns.");
			var choices = new List<(string, Action)> { ("Farewell", () => Farewell(this, EventArgs.Empty)) };
			if (!Human.IsAtWar(_enemy) && Human.Government is not Gov.Democracy)
				choices.Insert(0, ("This means WAR!", () => DeclareWarOnThem(this, EventArgs.Empty)));
			Choose(choices.ToArray());
		}

		private void Choose(params (string Text, Action Act)[] choices)
		{
			Menu menu = StyledMenu();
			foreach ((string text, Action act) in choices)
				menu.Items.Add(text).OnSelect((s, e) => { CloseMenus(); act(); });
			ShowMenu(menu);
		}

		private (string, Action) Back => ("Something else...", () => ShowMenu(BuildMenu(Human.IsAtWar(_enemy))));

		private (string, Action)[] MainChoices()
		{
			var list = new List<(string, Action)>
			{
				("Let us trade...", () => Choose(
					("Exchange knowledge", () => SeekKnowledge(this, EventArgs.Empty)),
					("Buy an advance for gold", BuyAdvance),
					("Sell an advance for gold", SellAdvance),
					("Trade maps", () => TradeMaps(this, EventArgs.Empty)),
					("Exchange embassies", ExchangeEmbassies),
					("Buy, sell or swap a city...", TradeCities), Back)),
				("Accept our gift...", () => Choose(
					("Give gold", GiveGold),
					("Give an advance", () => OfferTechnology(this, EventArgs.Empty)),
					("Give a city", () => OfferCity(this, EventArgs.Empty)),
					(Human.PaysTributeTo(_enemy) ? "End our yearly tribute" : "Pay you tribute every turn", PayTribute), Back)),
				("Of peace and war...", () => Choose(
					("Sign a peace treaty", ProposeTreaty),
					(Human.HasDefensePact(_enemy) ? "Renew defense pact" : "Propose defense pact", () => ProposePact(this, EventArgs.Empty)),
					("Join our war", JoinOurWar),
					("Make peace with another", MediatePeace),
					("Ally against the strongest", AllyAgainstStrongest),
					("Stop trading with another", ProposeEmbargo), Back)),
				("Hear our demands...", () => Choose(
					("Pay us tribute", () => SeekTribute(this, EventArgs.Empty)),
					("Pay us tribute every turn", DemandTribute),
					("Withdraw your troops", WithdrawTroops),
					("Gold, or it is war", () => Threaten(Prize.Gold)),
					("An advance, or it is war", () => Threaten(Prize.Advance)),
					("A city, or it is war", () => Threaten(Prize.City)), Back))
			};
			if (Human.Government is not Gov.Democracy) list.Add(("This means WAR!", () => DeclareWarOnThem(this, EventArgs.Empty)));
			list.Add(("Farewell", () => Farewell(this, EventArgs.Empty)));
			return list.ToArray();
		}

		private (string, Action)[] WarChoices() => new (string, Action)[]
		{
			("Let us make peace", () => SeekPeace(this, EventArgs.Empty)),
			("Sign a peace treaty", ProposeTreaty),
			("Pay us, and have peace", () => DemandTributeForPeace(this, EventArgs.Empty)),
			("Farewell", () => Farewell(this, EventArgs.Empty))
		};

		private void ExchangeEmbassies()
		{
			if (Human.HasEmbassy(_enemy) && _enemy.HasEmbassy(Human))
				SetResponse(FaceState.Neutral, "Our envoys already live", "in each other's capitals.");
			else if (!AIAccepts(60))
				SetResponse(FaceState.Neutral, "We want no foreign eyes", "in our capital.");
			else
			{
				Human.EstablishEmbassy(_enemy);
				_enemy.EstablishEmbassy(Human);
				SetResponse(FaceState.Smiling, "Agreed. Your envoy shall have", "a house beside our palace.");
			}
		}

		// Dearer as the world learns more; friends pay less, the ill-tempered ask more.
		private int Price()
		{
			int price = 60 + 12 * Math.Max(Human.Advances.Length, _enemy.Advances.Length);
			if (_enemy.HasAttitudeBonus(Human)) price = price * 4 / 5;
			if (Temper == AggressionLevel.Aggressive) price = price * 5 / 4;
			return price;
		}

		private void BuyAdvance()
		{
			IAdvance[] theirs = _enemy.Advances.Where(a => !Human.HasAdvance(a)).ToArray();
			int price = Price();
			if (theirs.Length == 0) SetResponse(FaceState.Smiling, "We have nothing left to teach.");
			else if (Human.Gold < price) SetResponse(FaceState.Neutral, $"Our secrets cost {price}{IconGlyphs.Gold} each.", "You do not have it.");
			else if (!AIAccepts(50)) SetResponse(FaceState.Angry, "Our secrets are not for sale.");
			else
			{
				SetResponse(FaceState.Neutral, $"{price}{IconGlyphs.Gold} for one secret.", "Which one?");
				Choose(theirs.OrderBy(a => a.Name).Take(MenuRowsAvailable() - 1).Select(a => (a.Name, (Action)(() =>
				{
					Pay(Human, _enemy, price);
					GameTask.Enqueue(new GetAdvance(Human, a, "Bought"));
					SetResponse(FaceState.Smiling, $"{a.Name} is yours.", "Use it wisely.");
				}))).Append(Back).ToArray());
			}
		}

		private void SellAdvance()
		{
			IAdvance[] ours = Human.Advances.Where(a => !_enemy.HasAdvance(a)).ToArray();
			int price = Math.Min(_enemy.Gold, Price() * 3 / 5);
			if (ours.Length == 0) SetResponse(FaceState.Neutral, "Your scholars know nothing", "that ours do not.");
			else if (price < 25) SetResponse(FaceState.Neutral, "Our treasury is empty.");
			else if (!AIAccepts(60)) SetResponse(FaceState.Neutral, "We need no lessons from you.");
			else
			{
				SetResponse(FaceState.Neutral, $"We pay {price}{IconGlyphs.Gold} for one secret.", "Which one do you offer?");
				Choose(ours.OrderByDescending(a => Mind.AdvanceDemandValue(a)).ThenBy(a => a.Name).Take(MenuRowsAvailable() - 1).Select(a => (a.Name, (Action)(() =>
				{
					_enemy.AddAdvance(a, false);
					Pay(_enemy, Human, price);
					SetResponse(FaceState.Smiling, $"{a.Name}. A fair bargain.");
				}))).Append(Back).ToArray());
			}
		}

		private void GiveGold()
		{
			if (RefusesGifts()) return;
			int[] sums = new[] { 50, 100, 250, 500 }.Where(g => g <= Human.Gold).ToArray();
			if (sums.Length == 0)
			{
				SetResponse(FaceState.Neutral, "Keep your coins. You need", "them more than we do.");
				return;
			}
			SetResponse(FaceState.Neutral, "Gold is always welcome.", "How much?");
			Choose(sums.Select(g => ($"{g}{IconGlyphs.Gold}: {g / 5} turns of goodwill", (Action)(() =>
			{
				Pay(Human, _enemy, g);
				_enemy.AddAttitudeBonus(Human, g / 5);
				SetResponse(FaceState.Smiling, "A generous gift.", $"{g / 5} turns of goodwill.");
			}))).Append(Back).ToArray());
		}

		private Player[] Others(Func<Player, bool> which) => Game.Players.Where(p => p is not null && p != Human && p != _enemy
			&& Game.PlayerNumber(p) != 0 && !p.IsDestroyed() && which(p)).Take(MenuRowsAvailable() - 1).ToArray();

		private void AskAbout(Player[] others, Action<Player> then) =>
			Choose(others.Select(p => ($"The {p.TribeNamePlural}", (Action)(() => then(p)))).Append(Back).ToArray());

		// What a war costs them: more against the strong, less for the warlike and for friends.
		private int WarPrice(Player foe)
		{
			int price = 100 * (Game.Difficulty + 1);
			price = Math.Max(price / 2, Math.Min(price * 2, price * Mind.MilitaryScore(foe) / Math.Max(1, Theirs)));
			if (Temper == AggressionLevel.Aggressive) price = price * 3 / 4;
			if (_enemy.HasAttitudeBonus(Human)) price = price * 3 / 4;
			return price;
		}

		private bool WouldFight(Player foe) => !_enemy.HasPeaceTreaty(foe) && !_enemy.HasDefensePact(foe) && !_enemy.HasAttitudeBonus(foe)
			&& Mind.MilitaryScore(foe) <= 2 * Theirs && !_enemy.HasGrudge(Human)
			&& (Temper != AggressionLevel.Friendly || _enemy.HasDefensePact(Human));

		private void JoinOurWar()
		{
			Player[] foes = Others(p => Human.IsAtWar(p) && !_enemy.IsAtWar(p));
			if (foes.Length == 0)
			{
				SetResponse(FaceState.Neutral, "You have no war for us to join.");
				return;
			}
			SetResponse(FaceState.Neutral, "Against whom?");
			AskAbout(foes, foe =>
			{
				if (!WouldFight(foe))
				{
					SetResponse(FaceState.Neutral, $"The {foe.TribeNamePlural} are no", "enemies of ours.");
					return;
				}
				int price = WarPrice(foe);
				SetResponse(FaceState.Neutral, $"We will fight the {foe.TribeNamePlural}", $"for {price}{IconGlyphs.Gold}.");
				Choose(($"Pay {price}{IconGlyphs.Gold}", () =>
				{
					if (Human.Gold < price)
					{
						SetResponse(FaceState.Angry, "Your treasury cannot pay", "for such promises.");
						return;
					}
					// Paid only for a war that is really declared: in 1991 they took the gold and did nothing.
					_enemy.DeclareWar(foe);
					if (!_enemy.IsAtWar(foe))
					{
						SetResponse(FaceState.Neutral, "We cannot fight them.", "Keep your gold.");
						return;
					}
					Pay(Human, _enemy, price);
					SetResponse(FaceState.Smiling, $"The {foe.TribeNamePlural} will regret", "the day they were born.");
				}), Back);
			});
		}

		private void MediatePeace()
		{
			Player[] foes = Others(p => _enemy.IsAtWar(p) && !Game.IsOutsider(p));
			if (foes.Length == 0)
			{
				SetResponse(FaceState.Neutral, "We are at war with nobody", "who would listen.");
				return;
			}
			SetResponse(FaceState.Neutral, "With whom?");
			AskAbout(foes, foe =>
			{
				if (foe.Civilization.Leader.Aggression == AggressionLevel.Aggressive && Mind.MilitaryScore(foe) * 2 > Theirs * 3)
					SetResponse(FaceState.Neutral, $"The {foe.TribeNamePlural} want no peace.", "We have asked.");
				else if (!AIAccepts(35))
					SetResponse(FaceState.Angry, "Never! They have wronged us.");
				else
				{
					_enemy.MakePeace(foe);
					_enemy.SetPeaceTreaty(foe, 20);
					foe.SetPeaceTreaty(_enemy, 20);
					SetResponse(FaceState.Smiling, "For your sake: 20 turns of", $"peace with the {foe.TribeNamePlural}.");
				}
			});
		}

		private void ProposeTreaty()
		{
			SetResponse(FaceState.Neutral, "For how long shall", "our word bind us?");
			Choose(new[] { (Turns: 20, Chance: 60), (Turns: 50, Chance: 45), (Turns: 100, Chance: 25) }.Select(t => ($"{t.Turns} turns", (Action)(() =>
			{
				if (!AIAccepts(t.Chance - (Human.IsAtWar(_enemy) ? 15 : 0)))
				{
					SetResponse(FaceState.Neutral, "We will not bind", "our hands so long.");
					return;
				}
				Treaty(t.Turns);
				SetResponse(FaceState.Smiling, "It is signed.", $"{t.Turns} turns of peace.");
			}))).Append(Back).ToArray());
		}

		// Their soldiers within two squares of our cities, and not at home themselves.
		private IUnit[] Trespassers()
		{
			byte them = Game.PlayerNumber(_enemy);
			bool Near(IUnit u, City c) => Common.DistanceToTile(u.X, u.Y, c.X, c.Y) <= 2;
			return Game.GetUnits().Where(u => u.Owner == them && u.Class == UnitClass.Land && !u.Tile.IsOcean
				&& Human.Cities.Any(c => Near(u, c)) && !_enemy.Cities.Any(c => Near(u, c))).ToArray();
		}

		private void WithdrawTroops()
		{
			IUnit[] units = Trespassers();
			if (units.Length == 0)
			{
				SetResponse(FaceState.Neutral, "We have no soldiers", "near your cities.");
				return;
			}
			if (_enemy.Cities.Length == 0 || !AIAccepts(50))
			{
				SetResponse(FaceState.Angry, "Our soldiers march", "where they please.");
				return;
			}
			foreach (IUnit unit in units)
			{
				City home = _enemy.Cities.OrderBy(c => Common.DistanceToTile(unit.X, unit.Y, c.X, c.Y)).First();
				unit.Goto = Point.Empty;
				unit.X = home.X;
				unit.Y = home.Y;
			}
			SetResponse(FaceState.Neutral, "Very well. Our soldiers", "are marching home.");
		}

		// ── cities ───────────────────────────────────────────────────────────

		private static int CityPrice(City city) => 150 * city.Size + 40 * city.Buildings.Length + 400 * city.Wonders.Length;

		// The garrison goes with the city; its units elsewhere lose their home.
		private static void HandOver(City city, Player to)
		{
			byte owner = (byte)Game.PlayerNumber(to);
			foreach (IUnit unit in city.Units.ToArray()) unit.SetHome(null);
			foreach (IUnit unit in city.Tile.Units.ToArray())
			{
				unit.Owner = owner;
				unit.SetHome(null);
			}
			city.Owner = owner;
			city.ResetResourceTiles();
		}

		// Theirs that we know of. They keep their capital and never sell the last two.
		private City[] ForSale() => _enemy.Cities.Length <= 2 ? new City[0]
			: GiftableCities(_enemy, Human, int.MaxValue).Where(c => Human.Visible(c.X, c.Y)).Take(MenuRowsAvailable() - 1).ToArray();

		private void PickCity(IEnumerable<City> cities, Func<City, string> label, Action<City> then) =>
			Choose(cities.Select(c => (label(c), (Action)(() => then(c)))).Append(Back).ToArray());

		private void TradeCities()
		{
			SetResponse(FaceState.Neutral, "Cities are not cattle.", "But speak.");
			Choose(("Buy one of yours", BuyCity), ("Sell you one of ours", SellCity), ("Swap one for one", SwapCities), Back);
		}

		private void BuyCity()
		{
			City[] cities = ForSale();
			if (cities.Length == 0) SetResponse(FaceState.Neutral, "We have no city to spare", "that you have seen.");
			else if (!AIAccepts(35)) SetResponse(FaceState.Angry, "Our people are not for sale.");
			else
			{
				SetResponse(FaceState.Neutral, "For the right price.", "Which one?");
				PickCity(cities, c => $"{c.Name} ({c.Size}): {CityPrice(c)}{IconGlyphs.Gold}", c =>
				{
					if (Human.Gold < CityPrice(c))
					{
						SetResponse(FaceState.Neutral, "You cannot pay for it.");
						return;
					}
					Pay(Human, _enemy, CityPrice(c));
					HandOver(c, Human);
					SetResponse(FaceState.Smiling, $"{c.Name} is yours.", "Treat its people well.");
				});
			}
		}

		private void SellCity()
		{
			int Offer(City c) => CityPrice(c) * 3 / 5;
			City[] cities = GiftableCities(Human, _enemy, int.MaxValue).Where(c => Offer(c) <= _enemy.Gold).Take(MenuRowsAvailable() - 1).ToArray();
			if (cities.Length == 0) SetResponse(FaceState.Neutral, "You have none that", "our treasury can pay for.");
			else if (!AIAccepts(60)) SetResponse(FaceState.Neutral, "We have cities enough.");
			else
			{
				SetResponse(FaceState.Smiling, "We are listening.", "Which one?");
				PickCity(cities, c => $"{c.Name} ({c.Size}): {Offer(c)}{IconGlyphs.Gold}", c =>
				{
					int price = Offer(c);
					Pay(_enemy, Human, price);
					HandOver(c, _enemy);
					SetResponse(FaceState.Smiling, $"{c.Name} joins our realm.");
				});
			}
		}

		private void SwapCities()
		{
			City[] theirs = ForSale();
			if (theirs.Length == 0) SetResponse(FaceState.Neutral, "We have no city to spare", "that you have seen.");
			else if (!AIAccepts(45)) SetResponse(FaceState.Neutral, "We are content with our borders.");
			else
			{
				SetResponse(FaceState.Neutral, "Which of ours do you want?");
				PickCity(theirs, c => $"{c.Name} ({c.Size})", wanted =>
				{
					City[] ours = GiftableCities(Human, _enemy, int.MaxValue).Where(c => CityPrice(c) >= CityPrice(wanted)).Take(MenuRowsAvailable() - 1).ToArray();
					if (ours.Length == 0)
					{
						SetResponse(FaceState.Neutral, $"You have nothing", $"the worth of {wanted.Name}.");
						return;
					}
					SetResponse(FaceState.Neutral, $"{wanted.Name}? Then we want", "one of these:");
					PickCity(ours, c => $"{c.Name} ({c.Size})", given =>
					{
						HandOver(wanted, Human);
						HandOver(given, _enemy);
						SetResponse(FaceState.Smiling, $"{wanted.Name} for {given.Name}.", "Agreed.");
					});
				});
			}
		}

		// ── tribute every turn ───────────────────────────────────────────────

		private void DemandTribute()
		{
			int yearly = Math.Max(5, Math.Min(25, _enemy.Gold / 20 + 5));
			if (_enemy.PaysTributeTo(Human)) SetResponse(FaceState.Neutral, $"You have our {_enemy.TributeAmountTo(Human)}{IconGlyphs.Gold} a turn.", "There is no more.");
			else if (!FarWeaker || _enemy.Gold < yearly || !AIAccepts(30)) SetResponse(FaceState.Angry, "We are nobody's vassals.");
			else
			{
				_enemy.EstablishTribute(Human, yearly);
				SetResponse(FaceState.Neutral, $"{yearly}{IconGlyphs.Gold} every turn, then.", "And you leave us in peace.");
			}
		}

		private void PayTribute()
		{
			if (RefusesGifts()) return;
			if (Human.PaysTributeTo(_enemy))
			{
				Human.DissolveTribute(_enemy);
				SetResponse(FaceState.Angry, "Then our protection ends", "when the treaty does.");
				return;
			}
			int yearly = Math.Max(5, 2 * Human.Cities.Length);
			SetResponse(FaceState.Neutral, $"For {yearly}{IconGlyphs.Gold} every turn we", "leave your borders alone.");
			Choose(($"Pay {yearly}{IconGlyphs.Gold} every turn", () =>
			{
				if (Human.Gold < yearly)
				{
					SetResponse(FaceState.Neutral, "You do not have it.");
					return;
				}
				Human.EstablishTribute(_enemy, yearly);
				SetResponse(FaceState.Smiling, "Wise. There is peace", "while the gold flows.");
			}), Back);
		}

		// ── against others ───────────────────────────────────────────────────

		private bool SenateForbids(Player foe)
		{
			if (Human.Government is not Gov.Democracy || Human.IsAtWar(foe)) return false;
			SetResponse(FaceState.Neutral, "Your Senate would never", "allow you that war.");
			return true;
		}

		private void AllyAgainstStrongest()
		{
			Player foe = Game.Players.Where(p => p is not null && Game.PlayerNumber(p) != 0 && !p.IsDestroyed() && !Game.IsOutsider(p))
				.OrderByDescending(p => p.Score).First();
			if (foe == Human) SetResponse(FaceState.Neutral, "The strongest? That is you.");
			else if (foe == _enemy) SetResponse(FaceState.Smiling, "The strongest? That is us.");
			else if (Human.HasPeaceTreaty(foe)) SetResponse(FaceState.Neutral, "You have a treaty with", $"the {foe.TribeNamePlural} yourself.");
			else if (SenateForbids(foe)) return;
			else if (_enemy.HasPeaceTreaty(foe) || _enemy.HasDefensePact(foe) || _enemy.HasAttitudeBonus(foe) || _enemy.HasGrudge(Human)
				|| Mind.MilitaryScore(foe) > 2 * (Ours + Theirs) || !AIAccepts(45))
				SetResponse(FaceState.Neutral, $"We will not provoke", $"the {foe.TribeNamePlural}.");
			else
			{
				SetResponse(FaceState.Neutral, $"The {foe.TribeNamePlural} grow too strong.", "Together, then?");
				Choose(($"Yes: war on the {foe.TribeNamePlural}", () =>
				{
					Human.DeclareWar(foe);
					_enemy.DeclareWar(foe);
					Human.SetDefensePact(_enemy, PactDuration);
					_enemy.SetDefensePact(Human, PactDuration);
					SetResponse(FaceState.Smiling, "Our armies march as one.", $"({PactDuration} turns)");
				}), Back);
			}
		}

		private const int EmbargoTurns = 30;

		private void ProposeEmbargo()
		{
			Player[] others = Others(p => !Game.IsOutsider(p) && !_enemy.TradeSuspended(p));
			if (others.Length == 0)
			{
				SetResponse(FaceState.Neutral, "We trade with nobody else.");
				return;
			}
			SetResponse(FaceState.Neutral, "With whom?");
			AskAbout(others, foe =>
			{
				if (_enemy.HasDefensePact(foe) || _enemy.HasAttitudeBonus(foe) || !AIAccepts(40))
				{
					SetResponse(FaceState.Neutral, $"The {foe.TribeNamePlural} are", "good customers.");
					return;
				}
				_enemy.SetEmbargo(foe, EmbargoTurns);
				foe.AddGrudge(Human, 10);
				SetResponse(FaceState.Smiling, $"No more trade with the {foe.TribeNamePlural}", $"for {EmbargoTurns} turns.");
			});
		}

		// ── give in, or it is war ────────────────────────────────────────────

		private enum Prize { Gold, Advance, City }

		private void Threaten(Prize prize)
		{
			if (SenateForbids(_enemy)) return;
			int gold = Math.Min(_enemy.Gold, 2 * Tribute());
			IAdvance? secret = _enemy.Advances.Where(a => !Human.HasAdvance(a)).OrderByDescending(a => Mind.AdvanceDemandValue(a)).ThenBy(a => a.Name).FirstOrDefault();
			City? city = ForSale().FirstOrDefault();
			if (prize == Prize.Gold && gold < 25 || prize == Prize.Advance && secret is null || prize == Prize.City && city is null)
			{
				SetResponse(FaceState.Neutral, "We have nothing of the kind.");
				return;
			}
			int chance = (FarWeaker ? 60 : Ours > Theirs ? 30 : 0) - (prize == Prize.City ? 25 : 0);
			if (chance <= 0 || !AIAccepts(chance))
			{
				TurnedDown();
				SetResponse(FaceState.Angry, "You would not dare.", "Well? Is it war?");
				Choose(("It is war", () => DeclareWarOnThem(this, EventArgs.Empty)), ("We spoke in haste", () =>
				{
					_enemy.AddGrudge(Human, 10);
					SetResponse(FaceState.Smiling, "We thought as much.");
				}));
				return;
			}
			_enemy.AddGrudge(Human, 20);
			switch (prize)
			{
				case Prize.Gold:
					Pay(_enemy, Human, gold);
					SetResponse(FaceState.Neutral, $"Take your {gold}{IconGlyphs.Gold}.", "We will remember this.");
					break;
				case Prize.Advance:
					GameTask.Enqueue(new GetAdvance(Human, secret!, "Extorted"));
					SetResponse(FaceState.Neutral, $"{secret!.Name}, then.", "We will remember this.");
					break;
				default:
					HandOver(city!, Human);
					SetResponse(FaceState.Neutral, $"{city!.Name} is yours.", "We will remember this.");
					break;
			}
		}
	}
}
