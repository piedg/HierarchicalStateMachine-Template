using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HSM
{
    public class ParallelPhase : ISequence
    {
        private readonly List<PhaseStep> _steps;
        private readonly CancellationToken _ct;
        List<Task> _tasks;
        
        public bool IsDone { get; private set; }

        public ParallelPhase(List<PhaseStep> steps, CancellationToken ct)
        {
            _steps = steps;
            _ct = ct;
        }
        
        public void Start()
        {
            if(_steps == null || _steps.Count == 0) {IsDone = true; return;}
            _tasks = new List<Task>(_steps.Count);
        }

        public bool Update()
        {
            if (IsDone) return true;
            IsDone = _tasks == null || _tasks.TrueForAll(t => t.IsCompleted);
            return IsDone;
        }
    }
}