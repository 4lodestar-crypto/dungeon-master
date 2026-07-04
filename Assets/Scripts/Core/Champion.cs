using System;

namespace DungeonMaster.Core
{
    /// <summary>
    /// Represents a single champion (party member).
    /// Tracks position, facing direction, stamina, and rest state.
    /// </summary>
    public class Champion
    {
        public string Name { get; }
        public GridPosition Position { get; private set; }
        public Direction Facing { get; private set; }

        public int Stamina { get; private set; }
        public int MaxStamina { get; }
        public bool IsResting { get; private set; }

        /// <summary>Fired when stamina changes.</summary>
        public event Action<Champion, int> OnStaminaChanged;

        public Champion(string name, GridPosition startPos, Direction facing,
                        int maxStamina = 100)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Position = startPos;
            Facing = facing;
            MaxStamina = maxStamina;
            Stamina = maxStamina;
            IsResting = false;
        }

        /// <summary>Can the champion perform an action this tick?</summary>
        public bool CanAct => Stamina > 0;

        /// <summary>
        /// Consume stamina for an action. Returns true if there was enough.
        /// </summary>
        public bool ConsumeStamina(int cost)
        {
            if (cost < 0) throw new ArgumentOutOfRangeException(nameof(cost));
            if (Stamina < cost) return false;

            Stamina -= cost;
            OnStaminaChanged?.Invoke(this, Stamina);
            return true;
        }

        /// <summary>Recover stamina (e.g. from resting). Clamped to MaxStamina.</summary>
        public void RecoverStamina(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Stamina = Math.Min(MaxStamina, Stamina + amount);
            OnStaminaChanged?.Invoke(this, Stamina);
        }

        /// <summary>Set resting state. While resting stamina recovers each tick.</summary>
        public void SetResting(bool resting) => IsResting = resting;

        /// <summary>Teleport to a new grid position (no validation).</summary>
        public void SetPosition(GridPosition pos) => Position = pos;

        /// <summary>Set facing direction.</summary>
        public void SetFacing(Direction dir) => Facing = dir;
    }
}
