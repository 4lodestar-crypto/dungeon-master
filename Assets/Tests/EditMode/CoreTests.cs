using NUnit.Framework;
using DungeonMaster.Core;

namespace DungeonMaster.Tests
{
    // ──────────────────────────────────────────────────────────────
    // Direction Tests
    // ──────────────────────────────────────────────────────────────

    public class DirectionTests
    {
        [Test]
        public void RotateLeft_FromNorth_ReturnsWest()
        {
            Assert.AreEqual(Direction.West, Direction.North.RotateLeft());
        }

        [Test]
        public void RotateLeft_FromWest_ReturnsSouth()
        {
            Assert.AreEqual(Direction.South, Direction.West.RotateLeft());
        }

        [Test]
        public void RotateRight_FromNorth_ReturnsEast()
        {
            Assert.AreEqual(Direction.East, Direction.North.RotateRight());
        }

        [Test]
        public void RotateRight_FromEast_ReturnsSouth()
        {
            Assert.AreEqual(Direction.South, Direction.East.RotateRight());
        }

        [Test]
        public void RotateLeft_RotateRight_IsIdentity()
        {
            foreach (Direction d in new[] { Direction.North, Direction.East, Direction.South, Direction.West })
            {
                Assert.AreEqual(d, d.RotateLeft().RotateRight());
                Assert.AreEqual(d, d.RotateRight().RotateLeft());
            }
        }

        [Test]
        public void FourLeftRotations_ReturnsToStart()
        {
            var d = Direction.North;
            for (int i = 0; i < 4; i++) d = d.RotateLeft();
            Assert.AreEqual(Direction.North, d);
        }

        [Test]
        public void ToDelta_North_ReturnsPositiveY()
        {
            var (dx, dy) = Direction.North.ToDelta();
            Assert.AreEqual((0, 1), (dx, dy));
        }

        [Test]
        public void ToDelta_South_ReturnsNegativeY()
        {
            var (dx, dy) = Direction.South.ToDelta();
            Assert.AreEqual((0, -1), (dx, dy));
        }

        [Test]
        public void ToDelta_East_ReturnsPositiveX()
        {
            var (dx, dy) = Direction.East.ToDelta();
            Assert.AreEqual((1, 0), (dx, dy));
        }

        [Test]
        public void ToDelta_West_ReturnsNegativeX()
        {
            var (dx, dy) = Direction.West.ToDelta();
            Assert.AreEqual((-1, 0), (dx, dy));
        }
    }

    // ──────────────────────────────────────────────────────────────
    // GridPosition Tests
    // ──────────────────────────────────────────────────────────────

    public class GridPositionTests
    {
        [Test]
        public void Equals_SameCoordinates_AreEqual()
        {
            var a = new GridPosition(3, 5);
            var b = new GridPosition(3, 5);
            Assert.AreEqual(a, b);
            Assert.True(a == b);
            Assert.False(a != b);
        }

        [Test]
        public void Equals_DifferentCoordinates_AreNotEqual()
        {
            var a = new GridPosition(3, 5);
            var b = new GridPosition(5, 3);
            Assert.AreNotEqual(a, b);
            Assert.False(a == b);
            Assert.True(a != b);
        }

        [Test]
        public void Step_North_IncrementsY()
        {
            var pos = new GridPosition(2, 2);
            var stepped = pos.Step(Direction.North);
            Assert.AreEqual(new GridPosition(2, 3), stepped);
        }

        [Test]
        public void Step_South_DecrementsY()
        {
            var pos = new GridPosition(2, 2);
            var stepped = pos.Step(Direction.South);
            Assert.AreEqual(new GridPosition(2, 1), stepped);
        }

        [Test]
        public void Step_East_IncrementsX()
        {
            var pos = new GridPosition(2, 2);
            var stepped = pos.Step(Direction.East);
            Assert.AreEqual(new GridPosition(3, 2), stepped);
        }

        [Test]
        public void Step_West_DecrementsX()
        {
            var pos = new GridPosition(2, 2);
            var stepped = pos.Step(Direction.West);
            Assert.AreEqual(new GridPosition(1, 2), stepped);
        }

        [Test]
        public void ToString_ReturnsFormatted()
        {
            var pos = new GridPosition(7, -3);
            Assert.AreEqual("(7, -3)", pos.ToString());
        }

        [Test]
        public void GetHashCode_SamePosition_Matches()
        {
            var a = new GridPosition(1, 2);
            var b = new GridPosition(1, 2);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }
    }

    // ──────────────────────────────────────────────────────────────
    // GridManager Tests
    // ──────────────────────────────────────────────────────────────

    public class GridManagerTests
    {
        private GridManager _grid;

        [SetUp]
        public void Setup()
        {
            _grid = new GridManager(8, 8);
        }

        [Test]
        public void Constructor_ZeroWidth_Throws() =>
            Assert.That(() => new GridManager(0, 8), Throws.Exception);

        [Test]
        public void Constructor_ZeroHeight_Throws() =>
            Assert.That(() => new GridManager(8, 0), Throws.Exception);

        [Test]
        public void IsWalkable_OpenCell_ReturnsTrue()
        {
            var pos = new GridPosition(4, 4);
            Assert.True(_grid.IsWalkable(pos));
        }

        [Test]
        public void IsWalkable_OutOfBounds_ReturnsFalse()
        {
            Assert.False(_grid.IsWalkable(new GridPosition(-1, 0)));
            Assert.False(_grid.IsWalkable(new GridPosition(0, -1)));
            Assert.False(_grid.IsWalkable(new GridPosition(8, 0)));
            Assert.False(_grid.IsWalkable(new GridPosition(0, 8)));
        }

        [Test]
        public void IsWalkable_BlockedCell_ReturnsFalse()
        {
            var pos = new GridPosition(3, 3);
            _grid.SetBlocked(pos, true);
            Assert.False(_grid.IsWalkable(pos));
        }

        [Test]
        public void IsWalkable_UnblockedCell_ReturnsTrue()
        {
            var pos = new GridPosition(3, 3);
            _grid.SetBlocked(pos, true);
            _grid.SetBlocked(pos, false);
            Assert.True(_grid.IsWalkable(pos));
        }

        [Test]
        public void TryMove_OpenCell_ReturnsNewPosition()
        {
            var from = new GridPosition(1, 1);
            var result = _grid.TryMove(from, Direction.North);
            Assert.NotNull(result);
            Assert.AreEqual(new GridPosition(1, 2), result.Value);
        }

        [Test]
        public void TryMove_BlockedCell_ReturnsNull()
        {
            var from = new GridPosition(1, 1);
            _grid.SetBlocked(new GridPosition(1, 2), true);
            var result = _grid.TryMove(from, Direction.North);
            Assert.Null(result);
        }

        [Test]
        public void TryMove_OutOfBounds_ReturnsNull()
        {
            var from = new GridPosition(0, 7);
            var result = _grid.TryMove(from, Direction.North);
            Assert.Null(result);

            result = _grid.TryMove(new GridPosition(0, 0), Direction.South);
            Assert.Null(result);
        }

        [Test]
        public void SetBlocked_OutOfBounds_DoesNothing()
        {
            // Should not throw
            _grid.SetBlocked(new GridPosition(-1, -1), true);
            _grid.SetBlocked(new GridPosition(100, 100), false);
        }

        [Test]
        public void OnCellChanged_FiresOnBlock()
        {
            GridPosition? firedPos = null;
            bool? firedBlocked = null;
            _grid.OnCellChanged += (pos, blocked) => { firedPos = pos; firedBlocked = blocked; };

            _grid.SetBlocked(new GridPosition(2, 2), true);
            Assert.AreEqual(new GridPosition(2, 2), firedPos);
            Assert.True(firedBlocked);
        }

        [Test]
        public void OnCellChanged_FiresOnUnblock()
        {
            var pos = new GridPosition(2, 2);
            _grid.SetBlocked(pos, true);

            GridPosition? firedPos = null;
            bool? firedBlocked = null;
            _grid.OnCellChanged += (p, blocked) => { firedPos = p; firedBlocked = blocked; };

            _grid.SetBlocked(pos, false);
            Assert.AreEqual(pos, firedPos);
            Assert.False(firedBlocked);
        }

        [Test]
        public void TryMove_WalkableAfterWallRemoved()
        {
            var from = new GridPosition(3, 3);
            var wall = new GridPosition(3, 4);

            _grid.SetBlocked(wall, true);
            Assert.Null(_grid.TryMove(from, Direction.North));

            _grid.SetBlocked(wall, false);
            Assert.NotNull(_grid.TryMove(from, Direction.North));
        }

        [Test]
        public void ClearAll_RemovesAllBlockedCells()
        {
            _grid.SetBlocked(new GridPosition(0, 0), true);
            _grid.SetBlocked(new GridPosition(7, 7), true);
            _grid.SetBlocked(new GridPosition(3, 4), true);

            _grid.ClearAll();

            Assert.True(_grid.IsWalkable(new GridPosition(0, 0)));
            Assert.True(_grid.IsWalkable(new GridPosition(7, 7)));
            Assert.True(_grid.IsWalkable(new GridPosition(3, 4)));
        }
    }

    // ──────────────────────────────────────────────────────────────
    // Champion Tests
    // ──────────────────────────────────────────────────────────────

    public class ChampionTests
    {
        private Champion _champ;

        [SetUp]
        public void Setup()
        {
            _champ = new Champion("TestHero", new GridPosition(2, 2), Direction.North, maxStamina: 100);
        }

        [Test]
        public void Constructor_SetsInitialState()
        {
            Assert.AreEqual("TestHero", _champ.Name);
            Assert.AreEqual(new GridPosition(2, 2), _champ.Position);
            Assert.AreEqual(Direction.North, _champ.Facing);
            Assert.AreEqual(100, _champ.Stamina);
            Assert.AreEqual(100, _champ.MaxStamina);
            Assert.False(_champ.IsResting);
        }

        [Test]
        public void Constructor_NullName_Throws() =>
            Assert.That(() => new Champion(null, default, Direction.North), Throws.ArgumentNullException);

        [Test]
        public void CanAct_WithStamina_ReturnsTrue()
        {
            Assert.True(_champ.CanAct);
        }

        [Test]
        public void CanAct_WithZeroStamina_ReturnsFalse()
        {
            _champ.ConsumeStamina(100);
            Assert.False(_champ.CanAct);
        }

        [Test]
        public void ConsumeStamina_ReducesStamina()
        {
            _champ.ConsumeStamina(30);
            Assert.AreEqual(70, _champ.Stamina);
        }

        [Test]
        public void ConsumeStamina_NotEnough_ReturnsFalse()
        {
            var result = _champ.ConsumeStamina(200);
            Assert.False(result);
            Assert.AreEqual(100, _champ.Stamina); // unchanged
        }

        [Test]
        public void ConsumeStamina_NegativeCost_Throws() =>
            Assert.That(() => _champ.ConsumeStamina(-5), Throws.TypeOf<System.ArgumentOutOfRangeException>());

        [Test]
        public void RecoverStamina_IncreasesStamina()
        {
            _champ.ConsumeStamina(40);
            _champ.RecoverStamina(20);
            Assert.AreEqual(80, _champ.Stamina);
        }

        [Test]
        public void RecoverStamina_DoesNotExceedMax()
        {
            _champ.RecoverStamina(50);
            Assert.AreEqual(100, _champ.Stamina);
        }

        [Test]
        public void RecoverStamina_NegativeAmount_Throws() =>
            Assert.That(() => _champ.RecoverStamina(-5), Throws.TypeOf<System.ArgumentOutOfRangeException>());

        [Test]
        public void SetResting_TogglesState()
        {
            _champ.SetResting(true);
            Assert.True(_champ.IsResting);
            _champ.SetResting(false);
            Assert.False(_champ.IsResting);
        }

        [Test]
        public void OnStaminaChanged_FiresOnConsume()
        {
            int? lastStamina = null;
            _champ.OnStaminaChanged += (c, s) => lastStamina = s;
            _champ.ConsumeStamina(25);
            Assert.AreEqual(75, lastStamina);
        }

        [Test]
        public void OnStaminaChanged_FiresOnRecover()
        {
            _champ.ConsumeStamina(50);
            int? lastStamina = null;
            _champ.OnStaminaChanged += (c, s) => lastStamina = s;
            _champ.RecoverStamina(20);
            Assert.AreEqual(70, lastStamina);
        }

        [Test]
        public void SetPosition_UpdatesPosition()
        {
            var newPos = new GridPosition(5, 7);
            _champ.SetPosition(newPos);
            Assert.AreEqual(newPos, _champ.Position);
        }

        [Test]
        public void SetFacing_UpdatesFacing()
        {
            _champ.SetFacing(Direction.South);
            Assert.AreEqual(Direction.South, _champ.Facing);
        }
    }

    // ──────────────────────────────────────────────────────────────
    // GameManager Tests — Movement & Tick Loop
    // ──────────────────────────────────────────────────────────────

    public class GameManagerTests
    {
        private GameManager _gm;
        private Champion _champ;

        [SetUp]
        public void Setup()
        {
            _gm = new GameManager(8, 8);
            _champ = new Champion("Hero", new GridPosition(4, 4), Direction.North, maxStamina: 100);
            _gm.AddChampion(_champ);
            _gm.Start();
        }

        // ── Tick Loop ────────────────────────────────────────────────

        [Test]
        public void Tick_IncrementsCurrentTick()
        {
            _gm.Tick();
            Assert.AreEqual(1, _gm.CurrentTick);
            _gm.Tick();
            Assert.AreEqual(2, _gm.CurrentTick);
        }

        [Test]
        public void Tick_WhenStopped_DoesNotAdvance()
        {
            _gm.Stop();
            _gm.Tick();
            Assert.AreEqual(0, _gm.CurrentTick);
        }

        [Test]
        public void Tick_FiresOnTickEvent()
        {
            long? tickNum = null;
            float? delta = null;
            _gm.OnTick += (t, d) => { tickNum = t; delta = d; };

            _gm.Tick();
            Assert.AreEqual(1, tickNum);
            Assert.AreEqual(GameManager.TickIntervalMs / 1000f, delta.Value, 0.0001f);
        }

        [Test]
        public void StartStop_FiresLoopStateChanged()
        {
            bool? lastState = null;
            _gm.OnLoopStateChanged += (running) => lastState = running;

            _gm.Stop();
            Assert.False(lastState);

            _gm.Start();
            Assert.True(lastState);
        }

        [Test]
        public void Tick_RecoversStaminaWhenResting()
        {
            _champ.ConsumeStamina(50);
            _champ.SetResting(true);
            _gm.Tick();
            Assert.AreEqual(50 + GameManager.StaminaRestRecovery, _champ.Stamina);
        }

        [Test]
        public void Tick_DoesNotRecoverStaminaWhenNotResting()
        {
            _champ.ConsumeStamina(50);
            _gm.Tick();
            Assert.AreEqual(50, _champ.Stamina);
        }

        // ── Movement ──────────────────────────────────────────────────

        [Test]
        public void ProcessAction_MoveForward_Success()
        {
            var result = _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.True(result);
            Assert.AreEqual(new GridPosition(4, 5), _champ.Position);
            Assert.AreEqual(Direction.North, _champ.Facing);
        }

        [Test]
        public void ProcessAction_MoveForward_IntoWall_Fails()
        {
            // Block the cell ahead
            _gm.Grid.SetBlocked(new GridPosition(4, 5), true);
            var result = _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.False(result);
            Assert.AreEqual(new GridPosition(4, 4), _champ.Position);
            // Stamina should NOT be consumed on failed move
            Assert.AreEqual(100, _champ.Stamina);
        }

        [Test]
        public void ProcessAction_MoveForward_OutOfBounds_Fails()
        {
            // Move champion to north edge
            _champ.SetPosition(new GridPosition(4, 7));
            var result = _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.False(result);
            Assert.AreEqual(new GridPosition(4, 7), _champ.Position);
        }

        [Test]
        public void ProcessAction_MoveForward_NotEnoughStamina_Fails()
        {
            // Drain stamina
            _champ.ConsumeStamina(95); // 5 left, move costs 10
            var result = _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.False(result);
            Assert.AreEqual(new GridPosition(4, 4), _champ.Position);
        }

        [Test]
        public void ProcessAction_MoveBackward_MovesOppositeDirection()
        {
            var result = _gm.ProcessAction(GameManager.ActionType.MoveBackward);
            Assert.True(result);
            // Facing North, backward = South = (4, 3)
            Assert.AreEqual(new GridPosition(4, 3), _champ.Position);
            Assert.AreEqual(Direction.North, _champ.Facing); // facing unchanged
        }

        [Test]
        public void ProcessAction_TurnLeft_RotatesCorrectly()
        {
            var result = _gm.ProcessAction(GameManager.ActionType.TurnLeft);
            Assert.True(result);
            Assert.AreEqual(Direction.West, _champ.Facing);
        }

        [Test]
        public void ProcessAction_TurnRight_RotatesCorrectly()
        {
            var result = _gm.ProcessAction(GameManager.ActionType.TurnRight);
            Assert.True(result);
            Assert.AreEqual(Direction.East, _champ.Facing);
        }

        [Test]
        public void ProcessAction_Turn_ConsumesStamina()
        {
            _gm.ProcessAction(GameManager.ActionType.TurnLeft);
            Assert.AreEqual(100 - GameManager.StaminaCostTurn, _champ.Stamina);
        }

        [Test]
        public void ProcessAction_Move_ConsumesStamina()
        {
            _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.AreEqual(100 - GameManager.StaminaCostMove, _champ.Stamina);
        }

        [Test]
        public void ProcessAction_Turn_NotEnoughStamina_Fails()
        {
            _champ.ConsumeStamina(98); // 2 left, turn costs 5
            var result = _gm.ProcessAction(GameManager.ActionType.TurnLeft);
            Assert.False(result);
            Assert.AreEqual(Direction.North, _champ.Facing);
        }

        [Test]
        public void ProcessAction_Rest_TogglesResting()
        {
            _gm.ProcessAction(GameManager.ActionType.Rest);
            Assert.True(_champ.IsResting);

            _gm.ProcessAction(GameManager.ActionType.Rest);
            Assert.False(_champ.IsResting);
        }

        [Test]
        public void ProcessAction_Rest_DoesNotConsumeStamina()
        {
            _gm.ProcessAction(GameManager.ActionType.Rest);
            Assert.AreEqual(100, _champ.Stamina);
        }

        [Test]
        public void ProcessAction_WithNoActiveChampion_ReturnsFalse()
        {
            var emptyGm = new GameManager(8, 8);
            emptyGm.Start();
            var result = emptyGm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.False(result);
        }

        // ── Full movement sequence ────────────────────────────────────

        [Test]
        public void MoveForwardThenTurnRightThenMoveForward()
        {
            // Start: (4,4) facing North
            _gm.ProcessAction(GameManager.ActionType.MoveForward); // (4,5) N
            _gm.ProcessAction(GameManager.ActionType.TurnRight);   // (4,5) E
            _gm.ProcessAction(GameManager.ActionType.MoveForward); // (5,5) E

            Assert.AreEqual(new GridPosition(5, 5), _champ.Position);
            Assert.AreEqual(Direction.East, _champ.Facing);
            Assert.AreEqual(100 - GameManager.StaminaCostMove * 2 - GameManager.StaminaCostTurn, _champ.Stamina);
        }

        // ── Key mapping ──────────────────────────────────────────────

        [Test]
        [TestCase('w', GameManager.ActionType.MoveForward)]
        [TestCase('W', GameManager.ActionType.MoveForward)]
        [TestCase('s', GameManager.ActionType.MoveBackward)]
        [TestCase('S', GameManager.ActionType.MoveBackward)]
        [TestCase('q', GameManager.ActionType.TurnLeft)]
        [TestCase('Q', GameManager.ActionType.TurnLeft)]
        [TestCase('e', GameManager.ActionType.TurnRight)]
        [TestCase('E', GameManager.ActionType.TurnRight)]
        [TestCase('r', GameManager.ActionType.Rest)]
        [TestCase('R', GameManager.ActionType.Rest)]
        [TestCase('x', GameManager.ActionType.None)]
        public void KeyToAction_MapsCorrectly(char key, GameManager.ActionType expected)
        {
            Assert.AreEqual(expected, GameManager.KeyToAction(key));
        }

        // ── Multi-champion ───────────────────────────────────────────

        [Test]
        public void NextChampion_CyclesThroughChampions()
        {
            var champ2 = new Champion("Hero2", new GridPosition(0, 0), Direction.South);
            _gm.AddChampion(champ2);

            Assert.AreEqual(_champ, _gm.ActiveChampion);

            _gm.NextChampion();
            Assert.AreEqual(champ2, _gm.ActiveChampion);

            _gm.NextChampion();
            Assert.AreEqual(_champ, _gm.ActiveChampion);
        }

        [Test]
        public void ProcessAction_TargetsActiveChampionOnly()
        {
            var champ2 = new Champion("Hero2", new GridPosition(1, 1), Direction.East);
            _gm.AddChampion(champ2);

            _gm.NextChampion();
            var result = _gm.ProcessAction(GameManager.ActionType.MoveForward);
            Assert.True(result);
            Assert.AreEqual(new GridPosition(2, 1), champ2.Position); // East move
            Assert.AreEqual(new GridPosition(4, 4), _champ.Position); // unchanged
        }

        // ── Tick rate constants ──────────────────────────────────────

        [Test]
        public void TickRate_Is20Hz()
        {
            Assert.AreEqual(20, GameManager.TickRate);
            Assert.AreEqual(50, GameManager.TickIntervalMs);
        }
    }
}
