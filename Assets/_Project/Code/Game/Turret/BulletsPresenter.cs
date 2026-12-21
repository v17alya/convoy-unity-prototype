using ConvoyPrototype.Shared.Ticking;

namespace ConvoyPrototype.Game.Turret
{
    // Puts a dot at every bullet in flight each frame.
    public sealed class BulletsPresenter : ILateTickable
    {
        private readonly Bullets _bullets;
        private readonly IBulletsView _view;

        public BulletsPresenter(Bullets bullets, IBulletsView view)
        {
            _bullets = bullets;
            _view = view;
        }

        public void LateTick(float deltaTime)
        {
            int count = _bullets.Count;
            _view.Show(count);
            for (int i = 0; i < count; i++)
            {
                _view.Place(i, _bullets.PositionAt(i));
            }
        }
    }
}
