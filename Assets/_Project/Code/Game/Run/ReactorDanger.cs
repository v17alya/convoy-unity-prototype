using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using UnityEngine;

namespace ConvoyPrototype.Game.Run
{
    // The time to impact of the convoy's lead, the living module closest to the reactor. A destroyed head leaves its
    // gap, so the next living module is the lead.
    public sealed class ReactorDanger : IReactorDanger
    {
        private readonly ConvoyChain _convoy;
        private readonly IRoute _route;
        private readonly LevelConfig _level;
        private readonly GameSession _session;

        public ReactorDanger(ConvoyChain convoy, IRoute route, LevelConfig level, GameSession session)
        {
            _convoy = convoy;
            _route = route;
            _level = level;
            _session = session;
        }

        public float SecondsToImpact
        {
            get
            {
                if (_session.State != SessionState.Playing)
                {
                    return float.PositiveInfinity;
                }

                ConvoyModule? lead = _convoy.Lead;
                if (lead == null)
                {
                    return float.PositiveInfinity;
                }

                return Mathf.Max(0f, (_route.Length - lead.Distance) / _level.Speed);
            }
        }
    }
}
