using HSM.States;

namespace HSM
{
    public class PlayerRoot : State
    {
        public readonly Grounded Grounded;
        public readonly Airborne Airborne;
        
        readonly PlayerContext ctx;

        public PlayerRoot(StateMachine machine, PlayerContext ctx) : base(machine, null)
        {
            this.ctx = ctx;
            Grounded = new Grounded(machine, this, ctx);
            Airborne = new Airborne(machine, this, ctx);
        }

        protected override State GetInitialState() => Grounded;
        protected override State GetTransition() => ctx.grounded ? null : Airborne;
    }
}