using ConvoyPrototype.Shared.Ticking;

namespace ConvoyPrototype.Game.Feel
{
    // Shows the effects drawn this frame; it ticks after every presenter that draws them.
    public sealed class FxCanvasFlush : ILateTickable
    {
        private readonly IFxCanvas _canvas;

        public FxCanvasFlush(IFxCanvas canvas)
        {
            _canvas = canvas;
        }

        public void LateTick(float deltaTime)
        {
            _canvas.Flush();
        }
    }
}
