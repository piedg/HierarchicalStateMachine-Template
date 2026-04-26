namespace HSM
{
    public class NoopPhase : ISequence
    {
        public bool IsDone {get; private set;}
        public void Start() =>  IsDone = true; // Completes immediately
        public bool Update() => IsDone;
    }
}