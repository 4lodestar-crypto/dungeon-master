using System;
using System.Collections.Generic;

namespace DungeonMaster.Core
{
    /// <summary>
    /// V0 tick-based game loop (20Hz). Manages the grid, champions,
    /// stamina clock, and input processing for grid-based movement
    /// and 90° turns.
    ///
    /// Pure C# — no MonoBehaviour dependencies.
    /// </summary>
    public class GameManager
    {
        // ── Public constants ────────────────────────────────────────

        /// <summary>Target tick rate in Hz.</summary>
        public const int TickRate = 20;

        /// <summary>Milliseconds per tick.</summary>
        public const int TickIntervalMs = 1000 / TickRate; // 50ms

        // ── Stamina costs ───────────────────────────────────────────

        public const int StaminaCostMove  = 10;
        public const int StaminaCostTurn  = 5;
        public const int StaminaRestRecovery = 15; // per tick while resting

        // ── Events ──────────────────────────────────────────────────

        /// <summary>Fired every tick. Args: tick number, delta time (s).</summary>
        public event Action<long, float> OnTick;

        /// <summary>Fired when the game loop starts or stops.</summary>
        public event Action<bool> OnLoopStateChanged;

        // ── State ───────────────────────────────────────────────────

        public GridManager Grid { get; }
        public IReadOnlyList<Champion> Champions => _champions.AsReadOnly();
        public long CurrentTick { get; private set; }
        public bool IsRunning { get; private set; }

        private readonly List<Champion> _champions = new();
        private int _activeChampionIndex;

        public GameManager(int gridWidth, int gridHeight)
        {
            Grid = new GridManager(gridWidth, gridHeight);
        }

        // ── Champion management ─────────────────────────────────────

        public void AddChampion(Champion champion)
        {
            if (champion == null) throw new ArgumentNullException(nameof(champion));
            _champions.Add(champion);
        }

        public Champion ActiveChampion =>
            _champions.Count > 0 ? _champions[_activeChampionIndex] : null;

        /// <summary>Cycle active champion (e.g. tab).</summary>
        public void NextChampion()
        {
            if (_champions.Count == 0) return;
            _activeChampionIndex = (_activeChampionIndex + 1) % _champions.Count;
        }

        // ── Game loop ───────────────────────────────────────────────

        /// <summary>Start the tick loop.</summary>
        public void Start()
        {
            IsRunning = true;
            OnLoopStateChanged?.Invoke(true);
        }

        /// <summary>Stop the tick loop.</summary>
        public void Stop()
        {
            IsRunning = false;
            OnLoopStateChanged?.Invoke(false);
        }

        /// <summary>
        /// Advance one tick. Called by external timer/loop.
        /// Returns the number of ticks actually processed (always 1 in base impl).
        /// </summary>
        public long Tick()
        {
            if (!IsRunning) return 0;

            CurrentTick++;

            // --- Resting stamina recovery ---
            foreach (var c in _champions)
            {
                if (c.IsResting)
                    c.RecoverStamina(StaminaRestRecovery);
            }

            OnTick?.Invoke(CurrentTick, TickIntervalMs / 1000f);
            return 1;
        }

        // ── Input processing ────────────────────────────────────────

        public enum ActionType { MoveForward, MoveBackward, TurnLeft, TurnRight, Rest, None }

        /// <summary>
        /// Process an action for the active champion.
        /// Returns true if the action was successfully performed.
        /// </summary>
        public bool ProcessAction(ActionType action)
        {
            var champ = ActiveChampion;
            if (champ == null || !champ.CanAct) return false;

            switch (action)
            {
                case ActionType.MoveForward:
                    if (!IsMovePossible(champ, champ.Facing)) return false;
                    if (!champ.ConsumeStamina(StaminaCostMove)) return false;
                    return ApplyMove(champ, champ.Facing);

                case ActionType.MoveBackward:
                    var backDir = champ.Facing.RotateLeft().RotateLeft();
                    if (!IsMovePossible(champ, backDir)) return false;
                    if (!champ.ConsumeStamina(StaminaCostMove)) return false;
                    return ApplyMove(champ, backDir);

                case ActionType.TurnLeft:
                    if (!champ.ConsumeStamina(StaminaCostTurn)) return false;
                    champ.SetFacing(champ.Facing.RotateLeft());
                    return true;

                case ActionType.TurnRight:
                    if (!champ.ConsumeStamina(StaminaCostTurn)) return false;
                    champ.SetFacing(champ.Facing.RotateRight());
                    return true;

                case ActionType.Rest:
                    champ.SetResting(!champ.IsResting);
                    return true;

                case ActionType.None:
                default:
                    return false;
            }
        }

        /// <summary>Convenience: WASD/QE/R input mapping.</summary>
        public static ActionType KeyToAction(char key) => char.ToLowerInvariant(key) switch
        {
            'w' => ActionType.MoveForward,
            's' => ActionType.MoveBackward,
            'q' => ActionType.TurnLeft,
            'e' => ActionType.TurnRight,
            'r' => ActionType.Rest,
            _   => ActionType.None
        };

        // ── Internals ───────────────────────────────────────────────

        private bool IsMovePossible(Champion champ, Direction moveDir)
        {
            var result = Grid.TryMove(champ.Position, moveDir);
            return result != null;
        }

        private bool ApplyMove(Champion champ, Direction moveDir)
        {
            var result = Grid.TryMove(champ.Position, moveDir);
            champ.SetPosition(result.Value);
            return true;
        }
    }
}
