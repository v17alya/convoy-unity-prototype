using ConvoyPrototype.Shared.Randomness;
using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // A fixed pool of short-lived bits: sparks are streaks along their flight, shards are spinning triangles. They
    // slow down with drag, shrink and fade out over their life. A burst past the pool's capacity drops the bits that
    // don't fit; nothing is allocated after construction.
    public sealed class FxParticles
    {
        private readonly Particle[] _particles;
        private readonly IRandom _random;

        public FxParticles(int capacity, IRandom random)
        {
            _particles = new Particle[capacity];
            _random = random;
        }

        public enum Kind
        {
            Spark = 0,
            Shard = 1,
        }

        public int Count { get; private set; }

        // Sends count bits from the centre: directions within spread degrees either side of the heading, speeds
        // between half and all of the speed, lives between 70 % and all of the life.
        public void Burst(Kind kind, Vector2 centre, int count, float heading, float spread, float speed, float life, float size, Color color)
        {
            for (int i = 0; i < count && Count < _particles.Length; i++)
            {
                float angle = (heading + (_random.Value() * 2f - 1f) * spread) * Mathf.Deg2Rad;
                float pace = speed * (0.5f + 0.5f * _random.Value());
                _particles[Count++] = new Particle
                {
                    Kind = kind,
                    Position = centre,
                    Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * pace,
                    Life = life * (0.7f + 0.3f * _random.Value()),
                    Size = size,
                    Rotation = _random.Value() * 360f,
                    Spin = (_random.Value() * 2f - 1f) * 720f,
                    Color = color,
                };
            }
        }

        // drag: the share of speed lost per second, 0..1.
        public void Tick(float deltaTime, float drag)
        {
            float keep = Mathf.Pow(Mathf.Clamp01(1f - drag), deltaTime);
            for (int i = Count - 1; i >= 0; i--)
            {
                ref Particle particle = ref _particles[i];
                particle.Age += deltaTime;
                if (particle.Age >= particle.Life)
                {
                    _particles[i] = _particles[--Count];
                    continue;
                }

                particle.Position += particle.Velocity * deltaTime;
                particle.Velocity *= keep;
                particle.Rotation += particle.Spin * deltaTime;
            }
        }

        public void Clear()
        {
            Count = 0;
        }

        // streak: seconds of flight a spark's streak covers.
        public void Draw(IFxCanvas canvas, float streak, float width)
        {
            for (int i = 0; i < Count; i++)
            {
                Particle particle = _particles[i];
                float left = 1f - particle.Age / particle.Life;
                Color color = particle.Color;
                color.a *= left;
                if (particle.Kind == Kind.Spark)
                {
                    Color tail = color;
                    tail.a = 0f;
                    Vector2 back = particle.Position - particle.Velocity * streak;
                    canvas.Line(back, particle.Position, width * left, tail, color);
                }
                else
                {
                    canvas.Polygon(particle.Position, 3, particle.Size * (0.4f + 0.6f * left), particle.Rotation, color);
                }
            }
        }

        private struct Particle
        {
            public Kind Kind;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Age;
            public float Life;
            public float Size;
            public float Rotation;
            public float Spin;
            public Color Color;
        }
    }
}
