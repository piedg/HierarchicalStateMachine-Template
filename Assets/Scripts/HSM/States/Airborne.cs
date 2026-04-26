namespace HSM.States
{
    public class Airborne : State
    {
        private readonly PlayerContext ctx;

        public Airborne(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx = ctx;   
        }

        protected override State GetTransition() => ctx.grounded ? ((PlayerRoot)Parent).Grounded : null;

        protected override void OnEnter()
        {
            // TODO: Update Animator through ctx.anim
            
            
        }
    }
}