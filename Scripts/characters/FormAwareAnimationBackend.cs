using Godot;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;

namespace Syra_NothingThere.Scripts
{
    public class FormAwareAnimationBackend : IAnimationBackend
    {
        private readonly IAnimationBackend _inner;
        private readonly NothingThereCharacter _character;

        public FormAwareAnimationBackend(IAnimationBackend inner, NothingThereCharacter character)
        {
            _inner = inner;
            _character = character;
        }

        private string Map(string id)
        {
            string form = _character.CurrentForm;

            return id switch
            {
                "Idle" => $"{form}_idle",
                "Attack" => form == "lv3" ? _character.GetRandomLv3AttackAnim() : $"{form}_attack",
                "Hit" => $"{form}_hit",
                "Cast" => $"{form}_cast",
                "Dead" => $"{form}_dead",
                "Relaxed" => $"{form}_relaxed",
                _ => id
            };
        }

        public void Play(string id, bool loop) => _inner.Play(Map(id), loop);
        public void Queue(string id, bool loop) => _inner.Queue(Map(id), loop);
        public bool HasAnimation(string id) => _inner.HasAnimation(Map(id));
        public void Stop() => _inner.Stop();

        public Node? OwnerNode => _inner.OwnerNode;

        public event Action<string>? Started
        {
            add => _inner.Started += value;
            remove => _inner.Started -= value;
        }
        public event Action<string>? Completed
        {
            add => _inner.Completed += value;
            remove => _inner.Completed -= value;
        }
        public event Action<string>? Interrupted
        {
            add => _inner.Interrupted += value;
            remove => _inner.Interrupted -= value;
        }
    }
}