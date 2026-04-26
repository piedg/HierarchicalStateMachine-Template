using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HSM
{
    public class SequentialPhase : ISequence
    {
        readonly List<PhaseStep> _phaseSteps;
        readonly CancellationToken _ct;
        private int index = -1;
        private Task _current;
        
        public bool IsDone { get; private set; }

        public SequentialPhase(List<PhaseStep> phaseSteps, CancellationToken ct)
        {
            _phaseSteps = phaseSteps;
            _ct = ct;
        }

        public void Start() => Next();

        public bool Update()
        {
            if(IsDone) return false;
            if(_current == null || _current.IsCompleted) Next();
            return IsDone;
        }

        private void Next()
        {
            index++;
            if(index >= _phaseSteps.Count) {IsDone = true; return;}

            _current = _phaseSteps[index](_ct);
        }
    }

}