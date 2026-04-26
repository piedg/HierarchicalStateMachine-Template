namespace HSM.States
{
    public class Grounded : State
    {
        private readonly PlayerContext ctx;
        public readonly Idle Idle;
        public readonly Move Move;
        
        public Grounded(StateMachine machine, State parent, PlayerContext ctx) : base(machine, parent)
        {
            this.ctx = ctx;   
            Idle = new Idle(machine, this, ctx);
            Move = new Move(machine, this, ctx);
            Add(new DelayActivationActivity {seconds = 0.5f});
        }

        protected override State GetInitialState() => Idle;

        protected override State GetTransition()
        {
            if (ctx.jumpPressed)
            {
                ctx.jumpPressed = false;
                var rb = ctx.rb;

                if (rb != null)
                {
                    var v = rb.linearVelocity;
                    v.y = ctx.jumpSpeed;
                    rb.linearVelocity = v;
                    
                }
                return ((PlayerRoot)Parent).Airborne;
            }
            return ctx.grounded ? null : ((PlayerRoot)Parent).Airborne;
        }
    }
}